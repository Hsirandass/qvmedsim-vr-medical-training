using UnityEngine;

public class SwitchButton : MonoBehaviour
{
    [SerializeField] GameObject VideoPlayer;
    public void switchButton()
    {
        if (VideoPlayer.activeSelf)
        {
            VideoPlayer.SetActive(false);
        }
        else
        {
            VideoPlayer.SetActive(true);
        }
    }
}
