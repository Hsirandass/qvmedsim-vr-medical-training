using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net.Http.Headers;
using System.Net.Http;
using UnityEngine;
using TMPro;
using Newtonsoft.Json.Bson;

public class GPTAudioGen : MonoBehaviour
{
  //  [SerializeField] private TMP_Text output;
    private const string ApiKey = "sk-svcacct-j_0YNp_C-OWtfRO9WrCtNNQbuvbAfT5e0xaqlrpKx7Rfx6z2WSvgkIn8tL1X34yNtabgNiT3BlbkFJvGAOSWdUK8awkzTmTTABtslyic2dpzCOOy-48Snr8ykwg_gHfQTZob6MpCykBPgNqvL8IA";
    private const string Model = "tts-1";
    private const string Voice = "alloy";
    private const string Inputtext = "I am talking with the respectable Professor Mike";
    private const string SpeechFilePath = "/speech.mp3";
    

    private void Start()
    {
        StartCoroutine(GenerateAudioFile());
    }

    private IEnumerator GenerateAudioFile()
    {
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", ApiKey);

        var requestBody = new
        {
            model = Model,
            voice = Voice,
            input = Inputtext
        };

        var json = JsonConvert.SerializeObject(requestBody);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var response = httpClient.PostAsync("https://api.openai.com/v1/audio/speech", content);
        yield return response;

        if (response.Result.IsSuccessStatusCode)
        {
            using var audioFile = response.Result.Content.ReadAsStreamAsync();
            yield return audioFile;

            using var fileStream = new FileStream(SpeechFilePath, FileMode.Create);
            var copyTask = audioFile.Result.CopyToAsync(fileStream);
            while (!copyTask.IsCompleted)
            {
                yield return null;
            }
            Debug.Log("Audio file generated successfully.");
            Debug.Log(Application.persistentDataPath);
        }
        else
        {
            Debug.Log("Error generating audio: " + response.Result.StatusCode);
        }
    }
    public void Buttonaction()
    {
        StartCoroutine(GenerateAudioFile());
    }
}

