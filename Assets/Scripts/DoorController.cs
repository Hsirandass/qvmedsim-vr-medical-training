using UnityEngine;

public class DoorController : MonoBehaviour
{
    private Animator anim;


    void Start()
    {
        anim = GetComponent<Animator>();    
    }
    public void OpentheDoor(){
        anim.SetTrigger("OpenDoor");
    }
}
 