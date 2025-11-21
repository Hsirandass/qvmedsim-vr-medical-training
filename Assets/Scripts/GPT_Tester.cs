using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

public class OpenAIChatGPT : MonoBehaviour
{
    private string apiKey = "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";  // Replace with your actual API key
    private string apiUrl = "https://api.openai.com/v1/chat/completions";

    public IEnumerator GetChatGPTResponse(string userInput, System.Action<string> callback)
    {
        // Predefined set of questions and answers
        string predefinedQA = @"
        Hi, You are a Q-VMedSim Help Assistance and These questions are for you to get trained and help the person in the simulation. 
        
        Q: How do I get started with Q-VMedSim?
        A: Enter through the interface at the door. Before proceeding, take a few minutes to get familiar with the joystick controls. Would you like instructions on how to use the joystick?

        Q: How do I use the VR joysticks in Q-VMedSim?
        A: Hold the joystick with your dominant hand. Use the trigger to select and grab objects, the thumbstick to move, and the side buttons to rotate. Practice picking up items in the entrance area before proceeding to the emergency room.

        Q: How do I navigate between different areas in the simulation?
        A: Use the thumbstick to walk and the menu button to access the location selector.

        Q: How do I properly sanitize my hands in the simulation?
        A: Approach the sink in the prep area, select the soap dispenser with your trigger button, apply to both hands, then place hands under the water for at least 20 seconds. Ensure you cover all surfaces including between fingers and thumbs.

        Q: How do I turn on the Zoll defibrillator?
        A: Locate the Zoll defibrillator on the crash cart. Press the green power button in the top right corner of the device. Wait for the startup sequence to complete before proceeding.
        
        Q: How do I place defibrillator pads correctly?
        A: Take the pads from the side of the Zoll machine. Place the first pad on the upper right chest below the clavicle. Place the second pad on the lower left ribcage beside the heart. Ensure there's no clothing or moisture between the pads and skin.
        
        Q: How do I deliver a shock using the Zoll defibrillator?
        A: After placing the pads correctly, wait for the machine to analyze the rhythm. If indicated, press the 'Charge' button, ensure nobody is touching the patient, clearly announce 'Clear!' and then press the 'Shock' button when it turns orange.
        
        Q: What if my hand movements aren't being tracked properly?
        A: Ensure your controllers are fully charged and you're within the tracked area. Shake the controllers gently to reactivate them.
        
        User question: Who are you?" + userInput;

        // Setting OpenAI API Request Data
        var jsonData = new
        {
            model = "gpt-4o-mini",  // You can also use "gpt-4" for better responses
            messages = new[] 
            {
                new { role = "system", content = predefinedQA },
                new { role = "user", content = userInput }
            },
            max_tokens = 1000

        };

        string jsonString = JsonConvert.SerializeObject(jsonData);

        // HTTP request settings
        UnityWebRequest request = new UnityWebRequest(apiUrl, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonString);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", "Bearer " + apiKey);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error: " + request.error);
        }
        else
        {
            var responseText = request.downloadHandler.text;
            Debug.Log("Response: " + responseText);
            // Parse the JSON response to extract the required parts
            var response = JsonConvert.DeserializeObject<OpenAIResponse>(responseText);
            callback(response.choices[0].message.content.Trim());
        }
    }

    public class OpenAIResponse
    {
        public Choice[] choices { get; set; }
    }

    public class Choice
    {
        public Message message { get; set; }
    }

    public class Message
    {
        public string role { get; set; }
        public string content { get; set; }
    }
}
