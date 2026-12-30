using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Starborn.InputSystem;

namespace Starborn.FlashPose
{
    public class FlashPose : Minigame
    {
        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }

    public class WhistleShot : RhythmEvent
    {
        public WhistleShot()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{/*Sound Input*/}, 1f),
                new CallForAction(()=>{/*Sound Input*/}, 2f),
                new CallForAction(()=>{}, 3f, RhythmInputs.A, 0.5f, 0.5f),
                new CallForAction(()=>{}, 4f, RhythmInputs.A, 0.5f, 0.5f),
                new CallForAction(()=>{}, 5f, RhythmInputs.A, 0.5f, 0.5f),
                new CallForAction(()=>{}, 6f, RhythmInputs.A, 0.5f, 0.5f),
                new CallForAction(()=>{}, 6.5f),
            };
        }
    }

    public class SpecialShot : RhythmEvent
    {
        public SpecialShot()
        {
            actions = new List<CallForAction>()
            {
                new CallForAction(()=>{/*Sound Input*/}, 1f),
                new CallForAction(()=>{/*Sound Input*/}, 1.5f),
                new CallForAction(()=>{/*Sound Input*/}, 2f),
                new CallForAction(()=>{}, 3.5f, RhythmInputs.A, 0.5f, 0.5f),
                new CallForAction(()=>{}, 4f, RhythmInputs.A, 0.5f, 0.5f),
                new CallForAction(()=>{}, 5f, RhythmInputs.A, 0.5f, 0.5f),
                new CallForAction(()=>{}, 5.75f, RhythmInputs.A, 0.5f, 0.5f),
            };
        }
    }
}
