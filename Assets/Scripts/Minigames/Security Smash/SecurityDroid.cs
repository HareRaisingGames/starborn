using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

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
        protected Vector3 initialPosition;
        protected Dictionary<GameObject, Vector3> initialPositions = new Dictionary<GameObject, Vector3>();
        protected Dictionary<GameObject, Quaternion> initialRotations = new Dictionary<GameObject, Quaternion>();

        [Header("Damaged Effects")]
        public int successfulHits = 1;
        protected int hits;
        public int Hits => hits;
        protected int halfHits;
        protected bool dead;
        protected bool hasPassed;
        protected bool activated;
        public bool activate
        {
            get { return activated; }
            set { activated = value; }
        }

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

                if (explosions.Count > 0)
                    foreach (ParticleSystem system in explosions)
                    {
                        ParticleSystem.Particle[] particles = new ParticleSystem.Particle[system.main.maxParticles];

                        int aliveCount = system.GetParticles(particles);

                        for (int i = 0; i < aliveCount; i++)
                        {
                            particles[i].startColor = value;
                        }

                        system.SetParticles(particles, aliveCount);
                        var ps = system.main;
                        ps.startColor = value;
                    }
            }

        }
        public AudioClip damaged;
        protected int id = -1;
        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        protected AudioSource damagedSource;

        [Header("Half Hits")]
        public AudioClip halfHitted;
        protected AudioSource halfSource;
        public Rigidbody2D container;
        [Header("Physics")]
        public float speed = 5;
        public Vector2 force = Vector2.one;
        public Transform center;

        [HideInInspector]
        public Vector2 direction = Vector3.left;

        [Header("Rotation Settings")]
        public float torqueStrength = 200f;
        public float angularDrag = 2f;
        public float maxAngularSpeed = 360f; // Degrees per second

        // protected float _start;
        // protected float _end;
        protected float _crochet;
        protected float _distance;
        public float totalSpeed => _distance / (_crochet * speed);
        [HideInInspector]
        public bool tutorialActivate = false;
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

        public void SetParameters(float distance, float crochet)
        {
            _distance = distance;
            _crochet = crochet;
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
            if (call != null) callSource = SoundUtils.CreateSFXAudioSource(call, "Call", transform);
            if (damaged != null) damagedSource = SoundUtils.CreateSFXAudioSource(damaged, "Damaged", transform);
            if (halfHitted != null) halfSource = SoundUtils.CreateSFXAudioSource(halfHitted, "Half", transform);

            foreach (Transform child in transform.GetComponentsInChildren<Transform>(true))
            {
                initialPositions.Add(child.gameObject, child.localPosition);
                initialRotations.Add(child.gameObject, child.localRotation);
            }
        }

        public virtual void Reassemble()
        {
            foreach (Transform child in transform.GetComponentsInChildren<Transform>(true))
            {
                if(initialRotations.ContainsKey(child.gameObject)) child.localRotation = initialRotations[child.gameObject];
                if(initialPositions.ContainsKey(child.gameObject)) child.localPosition = initialPositions[child.gameObject];

                if(child.GetComponent<Rigidbody2D>() && child.GetComponent<Rigidbody2D>().bodyType == RigidbodyType2D.Dynamic)
                    child.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            }
            transform.position = recordedPath;
            dead = false;
            SetinMotion(true);
            animator.enabled = true;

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

        public virtual void CallOut()
        {
            if (callout != null) animator.Play(callout.name, 0, 0f);
            if (callSource != null) callSource.Play();
        }
        public Action OnDiedSpecial;
        public void SuccessfulHit()
        {
            hits++;

            if (hits >= successfulHits)
            {
                dead = true;
                if (deadAnimation != null) animator.Play(deadAnimation.name, 0, 0f);
                if (damagedSource != null) damagedSource.Play();
                OnDiedSpecial?.Invoke();
                HasDied();
            }
            else
            {
                Damaged(hits, halfHits);
            }
        }

        public virtual void SetPosition(float xPos, float yPos = 0)
        {
            initialPosition = new Vector3(xPos, yPos, initialPosition.z);
        }

        [HideInInspector]
        public Vector3 recordedPath;
        [HideInInspector]
        public bool pathHasBeenRecorded;
        public void RecordPath()
        {
            recordedPath = transform.position;
            pathHasBeenRecorded = true;
        }

        public void EyeColorChange(Color red, Color green, Color blue, Color? singleColor = null)
        {
            foreach (SpriteRenderer eye in eyes)
            {
                eye.material.SetColor("_Red_Replacement", red);
                eye.material.SetColor("_Green_Replacement", green);
                eye.material.SetColor("_Blue_Replacement", blue);

                Color activeColor = singleColor ?? eye.material.GetColor("_Color");
                eye.material.SetColor("_Color", activeColor);
            }
        }


    }
}
