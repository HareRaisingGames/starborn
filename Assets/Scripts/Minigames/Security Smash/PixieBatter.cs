using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Starborn.SecuritySmash
{
    public class PixieBatter : MonoBehaviour
    {
        public RuntimeAnimatorController controller;
        Animator animator;
        public Transform audioParent;
        public Collider2D bodyCollider;
        public Transform target;
        [Header("Animations")]
        [SerializeField]
        protected AnimationClip staticIdle;
        [SerializeField]
        protected AnimationClip idle;
        public AnimationClip swing;
        public AnimationClip down;
        public AnimationClip damaged;

        bool _canSwing = true;
        public bool canSwing
        {
            set
            {
                _canSwing = value;
            }
        }

        protected string idleName;
        [Header("Audio")]
        public AudioClip swingClip;
        AudioSource swingSource;
        public AudioClip downClip;
        AudioSource downSource;
        public AudioClip attacked;
        AudioSource attackedSource;
        protected bool isSpecialAnimation = false;
        [HideInInspector]
        public float bpmSpeed = 120;
        [HideInInspector]
        bool _thalBots;
        public bool thalBots
        {
            set
            {
                _thalBots = value;
            }
        }
        [Header("SpriteWork")]
        public SpriteRenderer mainBody;
        public int order = 3;
        bool _isStatic;
        public bool isStatic
        {
            get
            {
                return _isStatic;
            }
            set
            {
                _isStatic = value;
                if(idle != null && staticIdle != null)
                    idleName = value ? staticIdle.name : idle.name;
                else if(idle != null)
                    idleName = idle.name;
                else if(staticIdle != null)
                    idleName = staticIdle.name;

                if(animator != null)
                    animator.SetBool("IsStatic", value);
            }
        }

        // Start is called before the first frame update
        void Start()
        {
            isStatic = true;
            if(GetComponent<Animator>() == null)
                gameObject.AddComponent<Animator>();
            
            animator = GetComponent<Animator>();

            if(controller != null) animator.runtimeAnimatorController = controller;
            ///Sound Effects
            if(swingClip != null) swingSource = SoundUtils.CreateSFXAudioSource(swingClip, "Swing", audioParent);
            if(downClip != null) downSource = SoundUtils.CreateSFXAudioSource(downClip, "Down", audioParent);
            if(attacked != null) attackedSource = SoundUtils.CreateSFXAudioSource(attacked, "Attacked", audioParent);
        }

        public void IdleBounce(int i)
        {
            if(!isSpecialAnimation)
            {
                if(i % 4 == 0)
                {
                    // AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
                    // if(stateInfo.IsName(idleName)) Debug.Log(stateInfo.normalizedTime);
                    Idle();
                }
                    
            }
        }

        // Update is called once per frame
        void Update()
        {
            animator.speed = bpmSpeed / 120;
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if(!stateInfo.IsName(idleName))
            {
                // animator.speed = 1;
                if(swing != null && stateInfo.IsName(swing.name) && !_thalBots)
                {
                    if(stateInfo.normalizedTime >= 0.45f)
                    {
                        Idle();
                    }
                }

                if(damaged != null && stateInfo.IsName(damaged.name))
                {
                    if(stateInfo.normalizedTime >= 0.3f)
                    {
                        _canSwing = true;
                        isSpecialAnimation = false;
                    }
                }

                if(down != null && stateInfo.IsName(down.name))
                {
                    if(stateInfo.normalizedTime >= 0.75f)
                    {
                        _thalBots = false;
                    }
                }
            }
            else
            {
                if(isSpecialAnimation)
                {
                    if(stateInfo.normalizedTime >= 2.25f)
                    {
                        isSpecialAnimation = false;
                    }
                }
            }

            if(mainBody != null)
                mainBody.sortingOrder = order;
        }

        public void Idle()
        {
            animator.Play(idleName, 0, 0f);
        }

        public void Swing()
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            // Debug.Log(stateInfo.normalizedTime);
            if(swing == null) return;
            if(!_canSwing) return;
            isSpecialAnimation = true;
            if(stateInfo.IsName(swing.name))
            {
                animator.Play(down.name, 0, 0f);
                if(downSource != null) downSource.Play();
                else if(swingSource != null) swingSource.Play();               
            }
            else
            {
                animator.Play(swing.name, 0, 0f);
                if(!stateInfo.IsName(damaged.name))
                    if(swingSource != null) swingSource.Play();
            }

        }

        public void Hurt()
        {
            animator.Play(damaged.name, 0, 0f);
            _canSwing = false;
            _thalBots = false;
            isSpecialAnimation = true;
            if(attackedSource != null) attackedSource.Play();
        }
    }
}
