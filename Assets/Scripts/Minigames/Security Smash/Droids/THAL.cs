using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Starborn.SecuritySmash
{
    public class THAL : SecurityDroid
    {
        [Header("THAL Specific")]
        public GameObject robot;
        public GameObject shadow;
        public AudioClip hitSFX;
        protected AudioSource hitSource;
        public AudioClip brakeSFX;
        protected AudioSource brakeSource;

        [Header("Rotation")]
        public GameObject body;
        public float rotationSpeed = 100f;

        [Header("Animations")]
        public AnimationClip bounce;
        public AnimationClip fallAfterHit;
        public AnimationClip fallBeforeHit;
        public AnimationClip doubleFail;
        public AnimationClip miss;
        public ParticleSystem innards;
        bool canBounce = true;
        protected System.Random random;
        protected override void Awake()
        {
            base.Awake();
            int seed = (int)System.DateTime.UtcNow.Ticks;
            random = new System.Random(seed);
        }

        protected float motionSpeed;
        protected float finalSpeed;
        protected override void Start()
        {
            base.Start();
            motionSpeed = speed;
            finalSpeed = speed;
            if (hitSFX != null) hitSource = SoundUtils.CreateSFXAudioSource(hitSFX, "Hit", transform);
            if (brakeSFX != null) brakeSource = SoundUtils.CreateSFXAudioSource(brakeSFX, "Brake", transform);
        }

        public void SetMotionSpeed(float speed)
        {
            motionSpeed = speed;
        }

        public void SetFinalSpeed(float speed)
        {
            finalSpeed = speed;
        }


        public override void HasDied()
        {
            if (xTween != null) xTween.FullKill();
            if (angleTween != null) angleTween.FullKill();

            animator.enabled = false;

            if (shadow != null)
            {
                shadow.SetActive(false);
            }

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
                if(system == innards) continue;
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

        public override void Damaged(int count, int halfHits = 0)
        {
            base.Damaged(count, halfHits);
            if (count == 1)
            {
                move = false;
                if (halfHits == 1)
                {
                    // Handle half hit logic
                    if (xTween != null) xTween.FullKill();
                    if (angleTween != null) angleTween.FullKill();
                    if (yTween != null) yTween.FullKill();
                    if (fallBeforeHit != null)animator.Play(fallBeforeHit.name);
                    // if (halfSource != null) halfSource.Play();
                }
                else
                {
                    // Handle single damage logic
                    if (deadAnimation != null) animator.Play(deadAnimation.name, 0, 0f);
                    foreach (ParticleSystem system in explosions)
                    {
                        system.Play();
                    }
                    if (innards != null)
                    {
                        innards.Play();
                    }
                    if (hitSource != null) hitSource.Play();
                }
            }
        }

        public override void Half()
        {
            base.Half();
            move = false;
            if (halfHits == 2)
            {
                //Half hit first time then second time
                if (xTween != null) xTween.FullKill();
                if (angleTween != null) angleTween.FullKill();
                if (yTween != null) yTween.FullKill();
                if (fallBeforeHit != null)animator.Play(fallBeforeHit.name);
                if (halfSource != null) halfSource.Play();
            }
            else
            {
                // Handle the case when first halfHits
                if (hits == 1)
                {
                    // DamagedFall();
                    if (xTween != null) xTween.FullKill();
                    if (angleTween != null) angleTween.FullKill();
                    if (yTween != null) yTween.FullKill();
                    if (doubleFail != null)animator.Play(doubleFail.name);
                    if (halfSource != null) halfSource.Play();
                }
                else //Dodge the firstTime
                {
                    if (miss != null)animator.Play(miss.name);
                    if (brakeSource != null) brakeSource.Play();
                }
            }
        }

        public void IdleBounce(int i)
        {
            if (canBounce)
            {
                if (i % 4 == 0)
                {
                    if (bounce != null)
                    {
                        animator.Play(bounce.name, 0, 0f);
                    }
                }

            }
        }

        public override void CallOut()
        {
            canBounce = false;
            base.CallOut();
        }

        protected override void Update()
        {
            base.Update();
            if (move)
            {
                // motionSpeed = Mathf.Lerp(motionSpeed, finalSpeed, Time.deltaTime);
                // Handle movement logic
                if (body != null)
                {
                    // Movement logic here
                    body.transform.Rotate(Vector3.forward * rotationSpeed * totalSpeed * Time.deltaTime);
                }
                transform.Translate(direction * totalSpeed * Time.deltaTime);
            }

            if (animator.enabled)
            {
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                if (HasFailedDamaged(stateInfo))
                {
                    // Handle failed damage logic
                    if (stateInfo.normalizedTime >= 1f)
                    {
                        animator.enabled = false;
                        gameObject.SetActive(false);
                    }
                }
            }


        }

        bool HasFailedDamaged(AnimatorStateInfo stateInfo)
        {
            return stateInfo.IsName(fallAfterHit.name) || stateInfo.IsName(fallBeforeHit.name) || stateInfo.IsName(doubleFail.name);
        }

        Tween<float> xTween;
        Tween<float> angleTween;
        Tween<float> yTween;
        public void Attack(float timeA = 1, float timeB = 1, bool bounce = false, float timeC = 0.1f)
        {
            // float endPoint = -2.5f -2.5f + 5;
            float angle = body.transform.rotation.eulerAngles.z;
            float xPos = body.transform.position.x;
            float yPos = body.transform.position.y;
            angleTween = TweenManager.AngleTween(body, angle, angle - 90f, timeA, Eases.EaseOutSine, delegate ()
            {
                angleTween = TweenManager.AngleTween(body, body.transform.rotation.eulerAngles.z, body.transform.rotation.eulerAngles.z + 720f, timeB, Eases.EaseInSine);
            });
            xTween = TweenManager.XTween(robot, xPos, xPos + (totalSpeed * timeA / 3f), timeA, Eases.EaseOutSine, delegate ()
            {
                xTween = TweenManager.XTween(robot, body.transform.position.x, body.transform.position.x - (totalSpeed * timeB * 4), timeB, Eases.EaseInSine);
            });
            if (bounce)
            {
                yTween = TweenManager.YTween(robot, yPos, body.transform.position.y + 1, timeC, Eases.Linear, delegate ()
                {
                    yTween = TweenManager.YTween(robot, body.transform.position.y, yPos, timeC, Eases.EaseInOutBounce);
                });
            }
        }

        public override void SetPosition(float xPos, float yPos = 0)
        {
            float cameraHeight = Camera.main.orthographicSize * 2f;
            float cameraWidth = cameraHeight * Camera.main.aspect;

            Bounds bounds = new Bounds(
                Camera.main.transform.position,
                new Vector3(cameraWidth, cameraHeight, 0f)
            );

            transform.position = new Vector3(xPos, yPos, transform.position.z);

            base.SetPosition(xPos, yPos);
        }
    }
}
