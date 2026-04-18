using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveMenu : MonoBehaviour
{
    [SerializeField] private GameObject Menu;
    [SerializeField] private AudioSource srcBackGroudMusic;

    private void Start()
    {
        srcBackGroudMusic.Stop();
    }
    public void ActivateMenu()
    {
        Menu.SetActive(true);
        srcBackGroudMusic.Play();
    }

    public void DeactiveMenu()
    {
        Menu.SetActive(false);
    }
}
