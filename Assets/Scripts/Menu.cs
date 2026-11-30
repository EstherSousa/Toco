
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;


public class Menu : MonoBehaviour
{
    public GameObject MenuScore;
    //public GameObject MenuTutorial0;

    public void Jogar(int indice)
    {
        if(indice == 1)
        {
            PlayerController.tempoTotalAcumulado = 0f;
        }
        Time.timeScale = 1;
        SceneManager.LoadScene(indice);
    }

    public void AbrirScore()
    {
        MenuScore.SetActive(true);
    }



    public void Fechar() {
        MenuScore.SetActive(false);
    }
   
    public void Sair()
    {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }



}