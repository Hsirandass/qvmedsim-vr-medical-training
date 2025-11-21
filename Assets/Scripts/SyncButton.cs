using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SyncButton : MonoBehaviour
{
    public TMP_Text ttext;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnPressed()
    {
        ttext.text = "SYNC 50J READY";
    }
    private void OnTriggerExit(Collider other)
    {
        OnPressed();
        Debug.Log("Button is working now");
    }
}
