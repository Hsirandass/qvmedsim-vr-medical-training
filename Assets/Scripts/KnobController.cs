using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class KnobController : MonoBehaviour
{
    public Transform knobTransform;  // Reference to the knob's transform
    public float minAngle = 0f;      // Minimum rotation angle (Off position)
    public float maxAngle = 90f;     // Maximum rotation angle (On position)
    public GameObject zollMachine;   // Reference to the Zoll monitor
    private bool isOn = false;       // Tracks the machine state

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    void Start()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        // Hook into grab events if needed
        grabInteractable.selectExited.AddListener(OnReleased);
    }

    void Update()
    {
        // Clamp the rotation between minAngle and maxAngle
        float currentAngle = knobTransform.localEulerAngles.z;
        if (currentAngle > 180) currentAngle -= 360;  // Normalize angle to [-180, 180]

        float clampedAngle = Mathf.Clamp(currentAngle, minAngle, maxAngle);
        knobTransform.localEulerAngles = new Vector3(knobTransform.localEulerAngles.x, knobTransform.localEulerAngles.y, clampedAngle);

        // Toggle machine state based on angle
        if (clampedAngle == maxAngle && !isOn)
        {
            ToggleMachine(true);
        }
        else if (clampedAngle == minAngle && isOn)
        {
            ToggleMachine(false);
        }
    }

    void ToggleMachine(bool state)
    {
        isOn = state;
        Debug.Log("Machine is now " + (isOn ? "On" : "Off"));
        zollMachine.SetActive(isOn);
    }

    void OnReleased(SelectExitEventArgs args)
    {
        Debug.Log("Knob released.");
        // Optionally, snap to the nearest angle (minAngle or maxAngle)
    }
}
