using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ParticleCallback : MonoBehaviour
{
    public Action callback;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnParticleSystemStopped()
    {
        callback?.Invoke();
    }
}
