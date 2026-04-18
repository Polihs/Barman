using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkipVideoPrologue : MonoBehaviour
{
    public GameObject VidePlayer;

    public void HideVideoPlayer()
    {
        VidePlayer.SetActive(false);
    }
}
