using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class KnobTurn : MonoBehaviour
{
    public GameObject Screen1;
    public GameObject Screen2;
    public GameObject Time;
    public SimpleClock clockScript;
    public CountdownTimer CPRtimerScript;
    public GameObject Knobs_Manualmode;

    [SerializeField] ManualModeButton ManualModeButton;
    bool isOn;
    // Start is called before the first frame update
    void Start()
    {
        isOn = false;
        Screen1.SetActive(false);
        Time.SetActive(false);
        Screen2.SetActive(false);
        Knobs_Manualmode.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    { 

        if (transform.rotation.x < -0.2)
        {
            isOn=true;
            Screen1.SetActive(true);
            Time.SetActive(true);
            Screen2.SetActive(false);
        }
        else if (transform.rotation.x > 0.2 && isOn)
        {
            Debug.Log("Knobs Button should display now");
            Knobs_Manualmode.SetActive(true);
 //           Screen2.SetActive(true);
    //        Screen1.SetActive(false);
     //       Time.SetActive(true);
        }
        else if (transform.rotation.x < 0.2 && transform.rotation.x > -0.2 && !ManualModeButton.isOn)
        {
                Screen1.SetActive(false);
                Screen2.SetActive(false);
                Time.SetActive(false);
                clockScript.timeInSeconds = 0;
        }
        
    }
}
