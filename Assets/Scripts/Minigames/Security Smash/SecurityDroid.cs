using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Starborn.SecuritySmash
{
    public abstract class SecurityDroid : MonoBehaviour
    {
        public Animator animator;
        [Header("Call Effects")]
        public AudioClip call;
        protected AudioSource callSource;
        public AnimationClip callout;
        // [Header("Damaged Effects")]
        // public AnimationClip damaged;
        protected PixieBatter pixie;

        protected Rigidbody2D[] rigidbody2Ds;

        [Header("Damaged Effects")]
        public int successfulHits = 1;
        protected int hits;
        public int Hits => hits;
        protected int halfHits;
        protected bool dead;
        protected bool hasPassed;
        public AnimationClip deadAnimation;
        public GameObject explosionPrefab;
        protected List<ParticleSystem> explosions = new List<ParticleSystem>();
        Color _explosionColor;
        public Color color
        {
            get
            {
                return _explosionColor;
            }
            set
            {
                _explosionColor = value;
                if(explosions.Count > 0)
                    foreach(ParticleSystem system in explosions)
                    {
                        var ps = system.main;
                        ps.startColor = value;
                    }
            }
            
        }
        public AudioClip damaged;
        protected AudioSource damagedSource;

        [Header("Half Hits")]
        public AudioClip halfHitted;
        protected AudioSource halfSource;
        public Rigidbody2D container;
        [Header("Physics")]
        public float speed = 5;
        public Vector2 force = Vector2.one;
        public Transform center;

        [Header("Rotation Settings")]
        public float torqueStrength = 200f;
        public float angularDrag = 2f;
        public float maxAngularSpeed = 360f; // Degrees per second

        protected bool move;
        public void SetinMotion(bool value) => move = value;
        public abstract void HasDied();

        public SpriteRenderer[] eyes;

        public void HasPassedThrough() => hasPassed = true;

        //Checks if something requires multiple hits
        public virtual void Damaged(int count, int halfHits = 0)
        {
            
        }

        public virtual void Half()
        {
            halfHits++;
        }

        public void SetSpeed(float bpm = 120)
        {
            animator.speed = bpm / 120;
        }

        protected virtual void Awake()
        {
            rigidbody2Ds = GetComponentsInChildren<Rigidbody2D>();
            if (explosionPrefab != null)
                foreach (Transform child in transform.GetComponentsInChildren<Transform>(true))
                {
                    if (child.GetComponent<ParticleSystem>() != null)
                    {
                        explosions.Add(child.GetComponent<ParticleSystem>());
                    }
                }
            pixie = FindObjectOfType<PixieBatter>();
        }

        // Start is called before the first frame update
        protected virtual void Start()
        {
            if(call != null) callSource = SoundUtils.CreateSFXAudioSource(call, "Call", transform);
            if(damaged != null) damagedSource = SoundUtils.CreateSFXAudioSource(damaged, "Damaged", transform);
            if(halfHitted != null) halfSource = SoundUtils.CreateSFXAudioSource(halfHitted, "Half", transform);
        }
        private Vector3 angularVelocity;
        // Update is called once per frame
        protected virtual void Update()
        {
            // 1. Apply rotational velocity to the Transform
            transform.Rotate(angularVelocity * Time.deltaTime);

            // 2. Apply angular drag to gradually slow down rotation
            angularVelocity = Vector3.Lerp(angularVelocity, Vector3.zero, angularDrag * Time.deltaTime);

        }

        public void AddTorque(Vector3 torqueAxis)
        {
            angularVelocity += torqueAxis * torqueStrength * Time.deltaTime;
            angularVelocity = Vector3.ClampMagnitude(angularVelocity, maxAngularSpeed);
        }

        public void AddImpulseTorque(Vector3 impulse)
        {
            angularVelocity += impulse;
            angularVelocity = Vector3.ClampMagnitude(angularVelocity, maxAngularSpeed);
        }

        public void CallOut()
        {
            if(callout != null) animator.Play(callout.name, 0, 0f);
            if(callSource != null) callSource.Play();
        }

        public void SuccessfulHit()
        {
            hits++;

            if(hits >= successfulHits)
            {
                dead = true;
                if(deadAnimation != null) animator.Play(deadAnimation.name, 0, 0f);
                if(damagedSource != null) damagedSource.Play();
                HasDied();
            }
            else
            {
                Damaged(hits, halfHits);
            }
        }

        public void EyeColorChange(Color red, Color green, Color blue)
        {
            foreach (SpriteRenderer eye in eyes)
            {
                eye.material.SetColor("_Red_Replacement", red);
                eye.material.SetColor("_Green_Replacement", green);
                eye.material.SetColor("_Blue_Replacement", blue);
            }
        }


    }
}
