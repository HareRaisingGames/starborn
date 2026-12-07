using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Starborn.SecuritySmash
{
    public class THAL : SecurityDroid
    {
        [Header("THAL Specific")]
        public GameObject body;
        public override void HasDied()
        {

        }

        protected override void Update()
        {
            base.Update();
            if(move)
            {
                // Handle movement logic
                if(body != null)
                {
                    // Movement logic here
                    body.transform.Rotate(Vector3.forward * torqueStrength * speed * Time.deltaTime);
                }
            }
        }
    }
}
