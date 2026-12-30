using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Starborn.SecuritySmash
{
    public class POTS : SecurityDroid
    {
        public Vector2 position => transform.position;
        [Header("Antenna")]
        public SpriteRenderer antennaSprite;
        public Sprite damagedAntenna;
        public Vector3 antennaPosition;

        protected float motionSpeed;
        protected float finalSpeed;

        protected System.Random random;
        protected override void Awake()
        {
            base.Awake();
            int seed = (int)System.DateTime.UtcNow.Ticks;
            random = new System.Random(seed);
        }
        protected override void Start()
        {
            base.Start();
            motionSpeed = speed;
            finalSpeed = speed;
        }

        public void SetMotionSpeed(float speed)
        {
            motionSpeed = speed;
        }

        public void SetFinalSpeed(float speed)
        {
            finalSpeed = speed;
        }

        protected override void Update()
        {
            base.Update();
            motionSpeed = Mathf.Lerp(motionSpeed, finalSpeed, Time.deltaTime);
            if (move && !dead)
                transform.Translate(direction * totalSpeed * Time.deltaTime);
        }

        public override void SetPosition(float xPos, float yPos = 0)
        {
            float cameraHeight = Camera.main.orthographicSize * 2f;
            float cameraWidth = cameraHeight * Camera.main.aspect;

            Bounds bounds = new Bounds(
                Camera.main.transform.position,
                new Vector3(cameraWidth, cameraHeight, 0f)
            );

            float y = (float)(random.NextDouble() * (bounds.max.y - (bounds.max.y + bounds.min.y) / 2) + (bounds.max.y + bounds.min.y) / 2);
            transform.position = new Vector3(xPos, y, transform.position.z);

            base.SetPosition(xPos, y);
        }
        [HideInInspector]
        public bool setPosOnce;

        public override void Half()
        {
            base.Half();
            dead = true;
            if (halfSource != null) halfSource.Play();
            animator.enabled = false;
            if (antennaSprite != null)
            {
                if (damagedAntenna != null) antennaSprite.sprite = damagedAntenna;
                if (antennaPosition != Vector3.zero) antennaSprite.transform.localPosition = antennaPosition;
            }
            if (container != null)
            {
                for(int i = rigidbody2Ds.Length - 1; i >= 0; i--)
                {
                    if(rigidbody2Ds[i] == container) continue;
                    Destroy(rigidbody2Ds[i]);
                }
                container.bodyType = RigidbodyType2D.Dynamic;
                // container.angularDrag = angularDrag;
                container.AddForce(new Vector2(1f,3f) * force, ForceMode2D.Impulse);
                container.AddTorque(torqueStrength/50f * -1f, ForceMode2D.Impulse);
            }
            else
            {
                foreach (Rigidbody2D rigidbody in rigidbody2Ds)
                {
                    rigidbody.bodyType = RigidbodyType2D.Dynamic;
                    rigidbody.AddForce(new Vector2(1f, 3f) * force, ForceMode2D.Impulse);
                }

                // AddImpulseTorque(Vector3.forward * torqueStrength);
                AddTorque(Vector3.back  * torqueStrength);
            }
            if(container != null)
            {
                container.transform.parent = transform.parent;
            }

            // TweenManager.AngleTween(gameObject, 0f, -360f, 0.5f, Eases.EaseInOutQuad);
            // AddTorque(Vector3.back  * torqueStrength);

            // AddImpulseTorque(Vector3.forward * torqueStrength);
        }

        public override void Reassemble()
        {
            if(container != null)
            {
                container.transform.parent = transform;
            }
            base.Reassemble();
        }

        public override void HasDied()
        {
            animator.enabled = false;
            if (antennaSprite != null)
            {
                if (damagedAntenna != null) antennaSprite.sprite = damagedAntenna;
                if (antennaPosition != Vector3.zero) antennaSprite.transform.localPosition = antennaPosition;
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
                var main = system.main;
                main.stopAction = ParticleSystemStopAction.Callback;
                if(system.GetComponent<ParticleCallback>())
                {
                    system.GetComponent<ParticleCallback>().callback = () =>
                    {
                        activated = false;
                    };
                }
                system.Play();
            }

            foreach (Transform child in transform.GetComponentsInChildren<Transform>(true))
            {
                if (child.GetComponent<Light2D>() != null)
                {
                    child.gameObject.SetActive(false);
                }
            }

            if(container != null)
            {
                container.transform.parent = transform.parent;
            }

            // void OnParticleSystemStopped()
            // {
            //     Debug.Log("Particle system finished!");
            // }
        }
    }
}
