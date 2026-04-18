using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DizionarioFor3PlusCharacter : MonoBehaviour
{
    [System.Serializable]
    public class PersonaggioInfo
    {
        public Color backgroundColor;  // Colore della textbox (sfondo)
        public Color textColor;        // Colore del testo
        public Animator animator;      // Animatore del personaggio
    }

    [Header("Personaggi e i loro attributi")]
    [SerializeField] private string barmanNome = "Barman";  // Nome del barman, un'entità unica
    [SerializeField] private List<string> clientiNomi = new List<string> { "Cliente1", "Cliente2", "Cliente3" }; // Nomi dei clienti

    [Header("Colori per il Barman")]
    [SerializeField] private Color barmanBackgroundColor = new Color(1.0f, 0.75f, 0.8f, 1.0f); // Colore del Barman (rosa)
    [SerializeField] private Color barmanTextColor = Color.white;  // Colore del testo per il Barman

    [Header("Colori per i Clienti")]
    [SerializeField] private List<Color> clientiBackgroundColors = new List<Color> { Color.cyan, Color.green, Color.yellow };  // Colori per i clienti
    [SerializeField] private List<Color> clientiTextColors = new List<Color> { Color.black, Color.red, Color.blue };  // Colori del testo per i clienti

    [Header("Animatori per i personaggi")]
    [SerializeField] private Animator barmanAnimator;  // Animatore del Barman
    [SerializeField] private List<Animator> clientiAnimators;  // Animatori per i clienti

    private Dictionary<string, PersonaggioInfo> personaggioInfoDictionary = new Dictionary<string, PersonaggioInfo>();

    private void Awake()
    {
        InitializePersonaggioInfo();
    }

    // Inizializzazione delle informazioni per ogni personaggio
    private void InitializePersonaggioInfo()
    {
        // Configura il Barman
        PersonaggioInfo barmanInfo = new PersonaggioInfo
        {
            backgroundColor = barmanBackgroundColor,
            textColor = barmanTextColor,
            animator = barmanAnimator
        };
        personaggioInfoDictionary.Add(barmanNome, barmanInfo);

        // Configura i clienti
        for (int i = 0; i < clientiNomi.Count; i++)
        {
            if (i < clientiBackgroundColors.Count && i < clientiTextColors.Count && i < clientiAnimators.Count)
            {
                PersonaggioInfo clienteInfo = new PersonaggioInfo
                {
                    backgroundColor = clientiBackgroundColors[i],  // Colore specifico per ogni cliente
                    textColor = clientiTextColors[i],  // Colore del testo specifico per ogni cliente
                    animator = clientiAnimators[i]  // Animatore specifico per ogni cliente
                };

                personaggioInfoDictionary.Add(clientiNomi[i], clienteInfo);
            }
        }
    }

    // Estrae il nome del personaggio dalla linea di dialogo
    private string GetPersonaggio(string linea)
    {
        return linea.Substring(0, linea.IndexOf(":"));  // Assumendo che il formato della linea sia "NomePersonaggio: Dialogo"
    }

    // Restituisce il colore di background della textbox per un determinato personaggio
    public Color GetColorBackgroundPanel(string linea)
    {
        string personaggio = GetPersonaggio(linea);
        if (personaggioInfoDictionary.ContainsKey(personaggio))
        {
            return personaggioInfoDictionary[personaggio].backgroundColor;
        }

        // Ritorna un colore di default nel caso il personaggio non sia trovato
        return Color.black;
    }

    // Restituisce il colore del testo per un determinato personaggio
    public Color GetColorText(string linea)
    {
        string personaggio = GetPersonaggio(linea);
        if (personaggioInfoDictionary.ContainsKey(personaggio))
        {
            return personaggioInfoDictionary[personaggio].textColor;
        }

        // Ritorna un colore di default nel caso il personaggio non sia trovato
        return Color.white;
    }

    // Restituisce l'animatore associato al personaggio e gestisce l'attivazione delle animazioni
    public Animator GetAnimator(string linea)
    {
        string personaggio = GetPersonaggio(linea);

        if (personaggioInfoDictionary.ContainsKey(personaggio))
        {
            // Disattiva tutti gli altri animatori per evitare conflitti
            foreach (var entry in personaggioInfoDictionary)
            {
                entry.Value.animator.SetBool("IsTalking", false);
            }

            // Attiva l'animazione per il personaggio corrente
            Animator currentAnimator = personaggioInfoDictionary[personaggio].animator;
            currentAnimator.SetBool("IsTalking", true);
            return currentAnimator;
        }

        return null;
    }
}
