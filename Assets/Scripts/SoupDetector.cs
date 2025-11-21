using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoupDetector : MonoBehaviour
{
    public ParticleSystem soupsystem;
    AudioSource dispenserAudio;

    // Star\t is called before the first frame update
    void Start()
    {
        dispenserAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand"))
        {
            soupsystem.Play();
            dispenserAudio.Play();
        }

    }
}
