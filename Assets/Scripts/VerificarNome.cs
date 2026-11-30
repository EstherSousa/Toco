using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class VerificarNome : MonoBehaviour
{
    public TMP_InputField nome_jogador;
    public Button btn_enviar;
    public GameObject MenuFim, MenuScore;
    public TMP_Text Tempo_Final;

    

    public void Verificar()
    {
        if (nome_jogador.text == "")
            btn_enviar.interactable = false;
        else
            btn_enviar.interactable = true;
    }

    public void FormatarTempo()
    {
        int tempo = (int)PlayerController.tempoFinal;

        int horas = Mathf.FloorToInt(tempo / 3600);
        int min = Mathf.FloorToInt((tempo % 3600) / 60);
        int seg = Mathf.FloorToInt(tempo % 60);

        Tempo_Final.text = string.Format("{0:00} : {1:00} : {2:00}", horas, min, seg);
    }

    public void Fim()
    {
        MenuFim.SetActive(false);
        int tempo = (int)PlayerController.tempoFinal;
        Highscores.UploadScore(nome_jogador.text, tempo);
        MenuScore.SetActive(true);
    }

    void Update()
    {

        FormatarTempo();


    }
}
