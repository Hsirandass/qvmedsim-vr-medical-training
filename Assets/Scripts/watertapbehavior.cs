using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class watertapbehavior : MonoBehaviour
{
    public ParticleSystem watersystem;
    bool watertapON;
    public AudioSource watersound;
    // Star\t is called before the first frame update
    void Start()
    {
        watertapON = false;
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    private void OnTriggerEnter(Collider other)
    {
        if (watertapON) {
            watertapON = false;
        }
        else
        {
            watertapON = true;
        }
        if (watertapON)
        {
            {
                watersystem.Play();
                watersound.Play();
            }
        }
        else
        {
            watersystem.Stop();
            watersound.Stop();
        }
    }
}
