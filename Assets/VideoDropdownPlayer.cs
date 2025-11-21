using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.Collections.Generic;
using TMPro;

public class VideoDropdownPlayer : MonoBehaviour
{
    public TMP_Dropdown videoDropdown; // Assign in Inspector
    public VideoPlayer videoPlayer; // Assign in Inspector

    // List of video files to populate dropdown (set file names without extension if using StreamingAssets)
    public List<string> videoFiles = new List<string>
    {
        "SampleVideo1",
        "SampleVideo2",
        "SampleVideo3"
    };

    private void Start()
    {
        PopulateDropdown();
        videoDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
        PlayVideo(videoFiles[0]); // Play first video by default
    }

    private void PopulateDropdown()
    {
        videoDropdown.ClearOptions();
        videoDropdown.AddOptions(videoFiles);
    }

    private void OnDropdownValueChanged(int index)
    {
        string selectedVideo = videoFiles[index];
        PlayVideo(selectedVideo);
    }

    private void PlayVideo(string videoName)
    {
        string videoPath = System.IO.Path.Combine(Application.streamingAssetsPath, "Rythms/"+ videoName + ".mp4");
        videoPlayer.url = videoPath;
        videoPlayer.Play();
    }
}
