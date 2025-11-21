using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using TMPro;
using UnityEngine;


public class ZollManager : MonoBehaviour
{
    public TMP_Text actionNote;
    public AudioSource audioAttachPads;
    public AudioClip StandsClearSfx;
    public UnityEngine.XR.Interaction.Toolkit.Interactors.XRSocketInteractor Chest1Socket, Chest2Socket;

    public void AnalyzeButton()
    {
        if (!Chest1Socket.hasSelection || !Chest2Socket.hasSelection)
        {
            Invoke("AttachPads", 3);
        }
        actionNote.text = "Stands Clear";
        audioAttachPads.PlayOneShot(StandsClearSfx);
        
    }

    void AttachPads()
    {
        actionNote.text = "Attach Pads";
        audioAttachPads.Play();
    }
}
