using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingIconActive : MonoBehaviour
{
    [SerializeField] GameObject loadingICon;

    public void ActiveIcon()
    {
        loadingICon.SetActive(true);
    }
}
