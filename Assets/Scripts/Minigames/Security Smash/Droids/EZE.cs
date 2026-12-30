using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Starborn.SecuritySmash
{
    public class EZE : SecurityDroid
    {
        public AnimationClip launch;
        public float landY;
        public AudioClip landSFX;
        protected AudioSource landSource;
        public AudioClip hitSFX;
        protected AudioSource hitSource;

        protected AudioSource dodgeSource;

        public ParticleSystem innards;

        [Header("Dodge Settings")]
        public AnimationClip dodge;
        public AnimationClip secondFall;

        protected float finalX;
        protected override void Start()
        {
            base.Start();
            if (hitSFX != null) hitSource = SoundUtils.CreateSFXAudioSource(hitSFX, "Hit", transform);
            if (landSFX != null) landSource = SoundUtils.CreateSFXAudioSource(landSFX, "Land", transform);

            AudioClip dodgeFX = MusicUtils.GetRandomClip("Audio/Security Smash/Robots/Dodge", "dodge");
            if (dodgeFX != null) dodgeSource = SoundUtils.CreateSFXAudioSource(dodgeFX, "Dodge", transform);
        }

        public void FallFromTheSky(float time)
        {
            if (landSource != null) landSource.Play();
            TweenManager.YTween(gameObject, transform.position.y, landY, time, Eases.Linear, delegate ()
            {
                transform.position = new Vector3(transform.position.x, landY, transform.position.z);
                if (launch != null) animator.Play(launch.name);
            });
        }
        public Tween<float> xTween;
        public Tween<float> yTween;
        public Tween<float> rotationTween;
        public void Launch(float time, float y = 0)
        {
            activated = true;
            CallOut();
            float startY = transform.position.y;
            xTween = TweenManager.XTween(gameObject, transform.position.x, finalX, time, Eases.EaseOutInQuad, delegate ()
            {

                gameObject.SetActive(false);
            });

            yTween = TweenManager.YTween(gameObject, startY, y, time / 3, Eases.EaseOutSine, delegate ()
            {
                yTween = TweenManager.YTween(gameObject, y, startY, 5*time / 9, Eases.EaseInSine, delegate ()
                {

                });
            });
        }

        public void MapOutXDestination(float middleGround)
        {
            // Debug.Log(middleGround);
            float factor = middleGround - transform.position.x;
            finalX = middleGround + factor;
        }

        public float SetX(float min, float max)
        {
            int seed = (int)System.DateTime.UtcNow.Ticks;
            var random = new System.Random(seed);
            float x = (float)(random.NextDouble() * (max - min) + min);
            return x;
        }
        void DamagedFall(bool firstHit = true)
        {
            dead = true;
            if (halfSource != null && firstHit) halfSource.Play();
            animator.enabled = false;

            if (container != null)
            {
                // foreach (Rigidbody2D rigidbody in rigidbody2Ds)
                // {
                //     if(rigidbody == container) continue;
                //     rigidbody.Destroy(GetComponent<Collider2D>());
                // }
                for (int i = rigidbody2Ds.Length - 1; i >= 0; i--)
                {
                    if (rigidbody2Ds[i] == container) continue;
                    Destroy(rigidbody2Ds[i]);
                    // rigidbody2Ds[i].Destroy(GetComponent<Collider2D>());
                }
                container.bodyType = RigidbodyType2D.Dynamic;
                // container.angularDrag = angularDrag;
                container.AddForce(new Vector2(0.5f, 2f) * force, ForceMode2D.Impulse);
                container.AddTorque(torqueStrength / 100f, ForceMode2D.Impulse);
                // Debug.Log("Done!");
            }
            else
            {
                foreach (Rigidbody2D rigidbody in rigidbody2Ds)
                {
                    rigidbody.bodyType = RigidbodyType2D.Dynamic;
                    rigidbody.AddForce(new Vector2(0.5f, 2f) * force, ForceMode2D.Impulse);
                }

                // AddImpulseTorque(Vector3.forward * torqueStrength);
                AddTorque(Vector3.forward * torqueStrength);
            }
        }
        public override void Half()
        {
            base.Half();
            if (halfHits == 2)
            {
                //Half hit first time then second time
                StartCoroutine(DamagedAfterHalfHit());
            }
            else
            {
                // Handle the case when first halfHits
                if (hits == 1)
                {
                    DamagedFall();
                }
                else //Dodge the firstTime
                {
                    if (dodge != null) animator.Play(dodge.name, 0, 0f);
                    // if (hitSource != null) hitSource.Play();
                    if (xTween != null) xTween.FullKill();
                    if (yTween != null) yTween.FullKill();
                    if (rotationTween != null) rotationTween.FullKill();

                    if(dodgeSource != null) dodgeSource.Play();

                    transform.position = new Vector3(transform.position.x + 1f, transform.position.y + 1f, transform.position.z);
                    secondAttackAngle = Vector2.SignedAngle(pixie.target.position, transform.position);
                    transform.rotation = Quaternion.Euler(0, 0, secondAttackAngle);
                    direction = (pixie.target.position - transform.position).normalized;
                }
            }
        }

        public void AttackSprite(float time)
        {
            attackTween = TweenManager.PositionTween(gameObject, transform.position, new Vector3(transform.position.x - direction.x * 0.5f,
            transform.position.y - direction.y * 0.5f, transform.position.z), time, Eases.EaseOutCubic, delegate ()
            {
                attackTween = TweenManager.PositionTween(gameObject, transform.position, new Vector3(transform.position.x + direction.x * 50f,
                    transform.position.y + direction.y * 50f, transform.position.z), 0.5f, Eases.EaseInCubic);
            });

        }

        Tween<Vector3> attackTween;
        protected float secondAttackAngle;

        IEnumerator DamagedAfterMiss()
        {
            if (attackTween != null) attackTween.FullKill();
            if (deadAnimation != null) animator.Play(deadAnimation.name, 0, 0f);
            yield return null;

            while (animator.IsInTransition(0) ||
      (animator.GetCurrentAnimatorStateInfo(0).IsName(deadAnimation.name) &&
       animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f))
            {
                yield return null;
            }

            DamagedFall(false);
        }

        IEnumerator DamagedAfterHalfHit()
        {
            if (attackTween != null) attackTween.FullKill();
            if (secondFall != null) animator.Play(secondFall.name, 0, 0f);
            yield return null;

            while (animator.IsInTransition(0) ||
      (animator.GetCurrentAnimatorStateInfo(0).IsName(secondFall.name) &&
       animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f))
            {
                yield return null;
            }

            DamagedFall();
        }

        public override void Damaged(int count, int halfHits = 0)
        {
            base.Damaged(count, halfHits);
            if (count == 1)
            {
                //Second hit, failed the first one
                if (halfHits == 1)
                {
                    // foreach (ParticleSystem system in explosions)
                    // {
                    //     system.Play();
                    // }
                    StartCoroutine(DamagedAfterMiss());

                }
                else
                {
                    if (deadAnimation != null) animator.Play(deadAnimation.name, 0, 0f);
                    if (hitSource != null) hitSource.Play();
                    if (xTween != null) xTween.FullKill();
                    if (yTween != null) yTween.FullKill();
                    if (rotationTween != null) rotationTween.FullKill();

                    transform.rotation = Quaternion.identity;
                    transform.position = new Vector3(transform.position.x + 0.5f, transform.position.y, transform.position.z);

                    foreach (ParticleSystem system in explosions)
                    {
                        if(system == innards) continue;
                        system.Play();
                    }

                    if (innards != null)
                    {
                        innards.Play();
                    }
                    innards.transform.parent = null;
                    direction = (pixie.target.position - transform.position).normalized;
                    // AttackSprite(Conductor.instance.crochet * 0.25f);
                }
            }
        }

        public override void HasDied()
        {
            if (attackTween != null) attackTween.FullKill();
            
            animator.enabled = false;

            foreach (Rigidbody2D rigidbody in rigidbody2Ds)
            {
                rigidbody.bodyType = RigidbodyType2D.Dynamic;

                Vector2 forceDirection = center != null ? ((Vector2)rigidbody.transform.localPosition - (Vector2)center.transform.localPosition).normalized :
                    ((Vector2)rigidbody.transform.localPosition - Vector2.zero).normalized;

                rigidbody.AddForce(forceDirection * force, ForceMode2D.Impulse);
                rigidbody.AddForce(Vector2.right * force * Random.Range(-1f, 1f), ForceMode2D.Impulse);
                rigidbody.AddForce(Vector2.up * force * 2, ForceMode2D.Impulse);
                // rigidbody.AddForce(new Vector2(Random.Range(-1f, 1f), 2f) * force, ForceMode2D.Impulse);
                rigidbody.AddTorque(Random.Range(-1f, 1f) * torqueStrength / 5f, ForceMode2D.Impulse);
            }

            foreach (ParticleSystem system in explosions)
            {
                system.Play();
                var main = system.main;
                main.stopAction = ParticleSystemStopAction.Callback;
                if(system.GetComponent<ParticleCallback>())
                {
                    system.GetComponent<ParticleCallback>().callback = () =>
                    {
                        activated = false;
                    };
                }
            }

            foreach (Transform child in transform.GetComponentsInChildren<Transform>(true))
            {
                if (child.GetComponent<Light2D>() != null)
                {
                    child.gameObject.SetActive(false);
                }
            }
        }
    }
}
