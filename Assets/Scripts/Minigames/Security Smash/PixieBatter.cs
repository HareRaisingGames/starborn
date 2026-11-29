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
        [Header("Animations")]
        [SerializeField]
        protected AnimationClip idle;
        public AnimationClip swing;
        public AnimationClip down;
        [Header("Audio")]
        public AudioClip swingClip;
        AudioSource swingSource;
        public AudioClip downClip;
        AudioSource downSource;

        // Start is called before the first frame update
        void Start()
        {
            if(GetComponent<Animator>() == null)
                gameObject.AddComponent<Animator>();
            
            animator = GetComponent<Animator>();

            if(controller != null) animator.runtimeAnimatorController = controller;
            ///Sound Effects
            if(swingClip != null) swingSource = SoundUtils.CreateSFXAudioSource(swingClip, "Swing", audioParent);
            if(downClip != null) downSource = SoundUtils.CreateSFXAudioSource(downClip, "Down", audioParent);
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void Swing()
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if(swing == null) return;
            if(stateInfo.IsName(swing.name))
            {
                animator.Play(down.name, 0, 0f);
                if(downSource != null) downSource.Play();
                else if(swingSource != null) swingSource.Play();               
            }
            else
            {
                animator.Play(swing.name, 0, 0f);
                if(swingSource != null) swingSource.Play();
            }

        }
    }
}
