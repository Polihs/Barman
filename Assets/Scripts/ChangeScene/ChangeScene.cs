using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    [SerializeField] private string sceneName;
    
    //si richiama all'interno del livello 9
    public void SetSceneName(string nomeScena)
    {
        sceneName = nomeScena;
    }
    // Metodo per avviare il caricamento asincrono
    public void CambiaScena()
    {
        StartCoroutine(LoadAsynchronously(sceneName));
    }

    IEnumerator LoadAsynchronously(string sceneName)
    {
        // Inizia il caricamento asincrono della scena
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        // Assicura che la scena non venga attivata immediatamente
        operation.allowSceneActivation = false;
        while (!operation.isDone)
        {
            // Calcola il progresso: si ferma a 0.9 perché Unity considera la scena caricata al 90%
            float progress = Mathf.Clamp01(operation.progress / 0.9f);

            // Se il caricamento è quasi completato, attiva la scena
            if (operation.progress >= 0.9f)
            {
               operation.allowSceneActivation = true;
            }
            yield return null;
        }
    }
}
