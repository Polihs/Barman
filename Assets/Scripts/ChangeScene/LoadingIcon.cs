using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingIcon : MonoBehaviour
{
    [SerializeField] private GameObject loadingIcon;

    public void TurnONLoadingIcon()
    {
        loadingIcon.SetActive(true);
    }
    public void TurnOFFLoadingIcon()
    {
        loadingIcon.SetActive(false);
    }
}
