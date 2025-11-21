using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NormalizeRotationratevalue : MonoBehaviour
{

    public TMP_Text tmpText; // Reference to the TextMeshPro text component

    // Method to normalize a rotation value (0 to 360) to a range (0 to 200)
    public float NormalizeRotation(float rotation)
    {
        // Clamp rotation between 0 and 360
        rotation = Mathf.Repeat(rotation, 360);

        // Map the value to the range 0 to 200
        float normalizedValue = (rotation * 190f) / 360f;

        return normalizedValue;
    }

    void Update()
    {
        // Example: Normalize the y-rotation of this GameObject
        float currentYRotation = transform.eulerAngles.y;
        float normalizedYRotation = NormalizeRotation(currentYRotation);

        // Convert to an integer (rounding down) to remove decimals
        int normalizedValueWithoutDecimals = Mathf.FloorToInt(normalizedYRotation);

        // Update the TMP text component with the integer value
        tmpText.text = "PACER RATE " + normalizedValueWithoutDecimals + " PPM";
    }
}
