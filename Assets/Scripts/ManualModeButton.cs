using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManualModeButton : MonoBehaviour
{
    [Header("Buttons")]
    public GameObject UIButtons;
    public GameObject TextDisplays;

    [Header("AED Light")]
    public GameObject AED_Light;

    public bool isOn;

    private void Start()
    {
        isOn = false;
    }

    private void Update()
    {
        if (isOn)
        {
            UIButtons.SetActive(true);
            TextDisplays.SetActive(true);
            AED_Light.SetActive(false);
        }
        else
        {
            UIButtons.SetActive(false);
            TextDisplays.SetActive(false);
            AED_Light.SetActive(true);
            TextDisplays.SetActive(false);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        
        if (!isOn)
        {
            Debug.Log("Manual Mode is ON");
            isOn=true;
        }
        else
        {
            Debug.Log("Manual Mode is OFF");
            isOn =false;
        }

    }
}
