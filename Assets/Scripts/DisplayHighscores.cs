using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisplayHighscores : MonoBehaviour
{
    public TMPro.TextMeshProUGUI[] rNames;
    Highscores myScores;

    float tempoEmSegundos;

    void Start() //Fetches the Data at the beginning
    {
        for (int i = 0; i < rNames.Length; i++)
        {
            rNames[i].text = i + 1 + ". Fetching...";
        }
        myScores = GetComponent<Highscores>();
        StartCoroutine("RefreshHighscores");
    }
    public void SetScoresToMenu(PlayerScore[] highscoreList) //Assigns proper name and score for each text value
    {
        for (int i = 0; i < rNames.Length; i++)
        {
            rNames[i].text = "------------";
            if (highscoreList.Length > i)
            {
                tempoEmSegundos = highscoreList[i].score;
                rNames[i].text = highscoreList[i].username + " - " + FormatarTempo(tempoEmSegundos);
            }
        }
    }

    private string FormatarTempo(float tempoEmSegundos)
    {
        int horas = Mathf.FloorToInt(tempoEmSegundos / 3600);
        int min = Mathf.FloorToInt((tempoEmSegundos % 3600) / 60);
        int seg = Mathf.FloorToInt(tempoEmSegundos % 60);

        return string.Format("{0:00} : {1:00} : {2:00}", horas, min, seg);
    }

    IEnumerator RefreshHighscores() //Refreshes the scores every 30 seconds
    {
        while (true)
        {
            myScores.DownloadScores();
            yield return new WaitForSeconds(30);
        }
    }
}
