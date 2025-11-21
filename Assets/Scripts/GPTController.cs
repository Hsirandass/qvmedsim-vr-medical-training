using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatGPTExample : MonoBehaviour
{
    [SerializeField, TextArea(3, 5)] private string prompt1;
    [SerializeField] TMP_Text prompt;
    [SerializeField] private TMP_Text output;
    public void Start()
    {
        OpenAIChatGPT chatGPT = gameObject.AddComponent<OpenAIChatGPT>();
    //  StartCoroutine(chatGPT.GetChatGPTResponse(prompt.text, OnResponseReceived));
    }
    public void Query()
    {
        OpenAIChatGPT chatGPT = gameObject.AddComponent<OpenAIChatGPT>();
        StartCoroutine(chatGPT.GetChatGPTResponse(prompt.text, OnResponseReceived));
    }

    public void OnResponseReceived(string response)
    {
        output.text = response;
        Debug.Log("ChatGPT Response: " + response);
    }
}