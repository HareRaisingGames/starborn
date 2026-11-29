using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Starborn.InputSystem;
using UnityEngine.InputSystem;

namespace Starborn.SecuritySmash
{
    public class SecuritySmash : Minigame
    {
        [Header("Security Smash")]
        public PixieBatter pixie;
        public GameObject postProcessingController;
        [Header("Materials")]
        public Material pixieMaterialLit;
        public Material pixieMaterialUnlit;
        public Material pixieEyeMaterialLit;
        public Material pixieEyeMaterialUnlit;
        public Material robotMaterialLit;
        public Material robotMaterialUnlit;
        public Material robotEyeMaterialLit;
        public Material robotEyeMaterialUnlit;
        public Material bgMaterialLit;
        public Material bgMaterialUnlit;
        public override void onA(InputAction.CallbackContext context)
        {
            base.onA(context);
            pixie.Swing();
        }
    }

    public class SmallDrone : RhythmEvent
    {
        public SmallDrone()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{ /*Sound cue*/ }, 1f),
                new CallForAction(()=>{ /*Input cue*/ }, 2f, RhythmInputs.A, 1f, 1f),
            };
        }
    }

    public class QuickDrone : RhythmEvent
    {
        public QuickDrone()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{ /*Enter cue*/ }, 0f),
                new CallForAction(()=>{ /*Sound cue*/ }, 1f),
                new CallForAction(()=>{ /*Input cue*/ }, 1.5f, RhythmInputs.A, 0.5f, 0.5f),
                new CallForAction(()=>{ /*Input cue*/ }, 2f, RhythmInputs.A, 0.5f, 0.5f),
            };
        }
    }

    public class BigDrone : RhythmEvent
    {
        public BigDrone()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{ /*Sound cue*/ }, 1f),
                new CallForAction(()=>{ /*Input cue*/ }, 2f, RhythmInputs.A, 1f, 1f),
                new CallForAction(()=>{ /*Input cue*/ }, 3f, RhythmInputs.A, 1f, 1f),
            };
        }
    }
}
