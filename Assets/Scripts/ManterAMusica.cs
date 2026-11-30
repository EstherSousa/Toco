using UnityEngine.SceneManagement;
using UnityEngine;

public class ManterAMusica : MonoBehaviour
{
    private static ManterAMusica instancia;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += AoCarregarCena;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= AoCarregarCena;
    }

    void AoCarregarCena(Scene cenaCarregada, LoadSceneMode modo)
    {
        if (cenaCarregada.name == "Fim" || cenaCarregada.name == "Menu")
        {
            instancia = null;
            Destroy(gameObject);
        }
    }
}


