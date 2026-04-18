using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DizionarioBakcroundColorDIalogue : MonoBehaviour
{
    /*dizionario backgoundColor per panel*/
    [Header("backgoundColor per panel")]
    [SerializeField] private Color barmanColor = new Color(1.0f, 0.75f, 0.8f, 1.0f); //barman colore rosa
    [SerializeField] private Color clientColor = Color.cyan; //dio colore cyano
    [SerializeField] private readonly Dictionary<string, Color> personaggioBackground = new Dictionary<string, Color>();//mappa vuota; //mappa per il colore del background durante il dialogo
    /*dizionario textbox color*/
    [Header("color per il textbox")]
    [SerializeField] private Color barmanTextColor = Color.white;
    [SerializeField] private Color clientTextColor = Color.white;
    [SerializeField] private readonly Dictionary<string, Color> personaggioText = new Dictionary<string, Color>();//mappa vuota; //mappa per il colore del text durante il dialogo
    /*dizionario Animator*/
    [Header("animator")]
    [SerializeField] private Animator animCliente;
    [SerializeField] private Animator animBarman;
    [SerializeField] private readonly Dictionary<string, Animator> personaggioAnimazione = new Dictionary<string, Animator>();//mappa vuota;

    private void Awake()
    {
        AddToDictionary();
    }
    public void AddToDictionary()
    {
        //panel
        personaggioBackground.Add("Dio", clientColor);
        personaggioBackground.Add("Barman", barmanColor);
        personaggioBackground.Add("Miriam", clientColor);
        personaggioBackground.Add("Ronny", clientColor);
        personaggioBackground.Add("Al", clientColor);
        personaggioBackground.Add("Aldo", clientColor);
        personaggioBackground.Add("Fish", clientColor);
        personaggioBackground.Add("Alcool", clientColor);
        personaggioBackground.Add("Gino", clientColor);
        personaggioBackground.Add("Bonny", clientColor);
        //text
        personaggioText.Add("Dio", clientTextColor);
        personaggioText.Add("Barman", barmanTextColor);
        personaggioText.Add("Miriam", clientTextColor);
        personaggioText.Add("Ronny", clientTextColor);
        personaggioText.Add("Al", clientTextColor);
        personaggioText.Add("Aldo", clientTextColor);
        personaggioText.Add("Fish", clientTextColor);
        personaggioText.Add("Alcool", clientTextColor);
        personaggioText.Add("Gino", clientTextColor);
        personaggioText.Add("Bonny", clientTextColor);
        //animator
        personaggioAnimazione.Add("Dio", animCliente);
        personaggioAnimazione.Add("Barman", animBarman);
        personaggioAnimazione.Add("Miriam", animCliente);
        personaggioAnimazione.Add("Ronny", animCliente);
        personaggioAnimazione.Add("Al", animCliente);
        personaggioAnimazione.Add("Aldo", animCliente);
        personaggioAnimazione.Add("Fish", animCliente);
        personaggioAnimazione.Add("Alcool", animCliente);
        personaggioAnimazione.Add("Gino", animCliente);
        personaggioAnimazione.Add("Bonny", animCliente);
    }
    private string GetPersonaggio(string linea)
    {
        return linea.Substring(0, linea.IndexOf(":"));//prendo la stringa fino ai :
    }

    public Color GetColorBackgroundPanel(string linea)
    {
        return personaggioBackground[GetPersonaggio(linea)];
    }
    public Color GetColorText(string linea)
    {
        return personaggioText[GetPersonaggio(linea)];
    }
    public Animator GetAnimator(string linea)
    {
        if (GetPersonaggio(linea) == "Barman")
            animCliente.SetBool("IsTalking", false);
        else
            animBarman.SetBool("IsTalking", false);
            return personaggioAnimazione[GetPersonaggio(linea)];
    }
}
