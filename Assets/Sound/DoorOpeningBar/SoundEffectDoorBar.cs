using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEffectDoorBar : MonoBehaviour
{
    public AudioSource srcDoor;
    public AudioClip doorOpening;
    [SerializeField] private Animator ExtLoadiginAnim;


    public void DoorOpen()
    {
        srcDoor.clip = doorOpening;
        srcDoor.Play();
    }

    public void StartLoadingExit()
    {
        ExtLoadiginAnim.SetBool("IsLoading", true);
    }
}
