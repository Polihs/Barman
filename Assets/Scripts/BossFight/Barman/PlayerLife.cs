using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerLife : MonoBehaviour
{
    public int life = 3;
    public SpriteRenderer barman;
    public GameObject panelMorte;
    public GameObject panelVittoria;
    public GameObject scritteUI;
    public Life l;
    [SerializeField] TextMeshProUGUI vitaCount_Text;

    private bool canTakeDamage = true;
    private bool doppioWarn = true;

    private bool damageAfterDeath = true;
    private void Start()
    {
        vitaCount_Text.text = life.ToString();
        StartCoroutine(ShowText());
    }
    // Update is called once per frame
    void Update()
    {
        vitaCount_Text.text = life.ToString();
        //se protagonista == morto
        if(life <= 0 && damageAfterDeath)
        {
            damageAfterDeath = false;//non può più morire finchè non ricarica scena
            panelMorte.SetActive(true);
            StartCoroutine(LoadAsynchronously("Barman - Boss Fight"));
            l.vitaAggiornata = 10000f;
            Debug.Log("morto");
        }
        //se la vita di Ronny == morto
        if(l.vitaAggiornata <= 0)
        {
            if(panelVittoria!=null)
                StartCoroutine(Vittoria());
        }
    }
    IEnumerator Vittoria()
    {
        panelVittoria.SetActive(true);
        yield return new WaitForSeconds(1.8f);
        panelVittoria.SetActive(false);
        Destroy(panelVittoria);
    }

    IEnumerator LoadAsynchronously(string sceneName)
    {
        yield return new WaitForSeconds(5f);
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
    IEnumerator ShowText()
    {
        yield return new WaitForSeconds(5f);
        scritteUI.SetActive(true);
        life = 3;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "PozioneCattiva" || collision.gameObject.tag == "muroBarra") //muroBarra sta anche nei proiettili della fase 3
        {
            if (canTakeDamage)
            {
                life--;
                canTakeDamage= false;
                Trasparente();
                Debug.Log("Colpito");
            }
            
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "PozioneCattiva" )
        {
            if (canTakeDamage)
            {
                life--;
                canTakeDamage = false;
                Trasparente();
                Debug.Log("Colpito");
            }
        }   
    }

    void Trasparente()
    {
        // Ottieni il colore corrente del SpriteRenderer
        Color color = barman.color;

        // Modifica il valore alpha del colore
        color.a = Mathf.Clamp(.1f, 0f, 1f); // Assicurati che il valore sia compreso tra 0 (completamente trasparente) e 1 (completamente opaco)

        // Imposta il colore modificato
        barman.color = color;
        Invoke("nonTrasparente", .15f);
    }
    void nonTrasparente()
    {
        // Ottieni il colore corrente del SpriteRenderer
        Color color = barman.color;

        // Modifica il valore alpha del colore
        color.a = Mathf.Clamp(1f, 0f, 1f); // Assicurati che il valore sia compreso tra 0 (completamente trasparente) e 1 (completamente opaco)

        // Imposta il colore modificato
        barman.color = color;

        if (doppioWarn)
        {
            doppioWarn= false;
            Invoke("Trasparente", .15f);
        }
        else
        {
            canTakeDamage = true;
            doppioWarn= true;
        }

    }
}
