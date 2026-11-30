using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerTutorial : MonoBehaviour
{
    public TutorialManager tutorialManager;

    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sp;
    Vector2 mover;



    [Header("Configurações do personagem")]
    public float velocidade = 3f;
    public float pulo = 4f;

    [Header("Pulo")]

    public Transform posicaoPe;
    public float raioPe = 0.2f;
    bool EstanoChao = false;

    int indice;

    [Header("Menu")]

    public GameObject MenuPausa;
    public GameObject MenuToca;


    public bool podeMover = false;
    public GameObject MenuControles;

    /*[Header("Tutoriais")]
    public GameObject MenuTutorial1;
    public GameObject MenuTutorial2;
    public GameObject MenuTutorial3;
    public GameObject MenuTutorial4;

    public int quantidadeDeMenus;*/



    private bool facingRight = true;
    int menusIndice = 0;

    //public GameObject MenuAtual;

    private GameObject TelasMenuTutoriais;

    bool tutorialbloco = false;
    bool ativouTutorialBloco = false;

    bool passouMenu4 = false;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sp = GetComponent<SpriteRenderer>();
        indice = SceneManager.GetActiveScene().buildIndex;
        TelasMenuTutoriais = tutorialManager.menusTutorial[0];

    }

    void Mover()
    {
        mover.x = Input.GetAxisRaw("Horizontal");
        if (mover.x < 0 && facingRight)
        {
            Flip();
        }
        else if (mover.x > 0 && !facingRight)
        {
            Flip();
        }

        float m = Mathf.Abs(mover.x);
        anim.SetFloat("andar", m);
    }

    void Flip()
    {
        facingRight = !facingRight;


        Vector2 escalaAtual = transform.localScale;
        escalaAtual.x *= -1;
        transform.localScale = escalaAtual;
    }


    void VerificarChao()
    {
        EstanoChao = false;

        Collider2D[] colisores = Physics2D.OverlapCircleAll(posicaoPe.position, raioPe);

        foreach (Collider2D col in colisores)
        {

            if ((col.CompareTag("Chao") || col.CompareTag("Bloco") || col.CompareTag("Toca")) && col.gameObject != gameObject)
            {
                EstanoChao = true;
                break;
            }
        }
    }
    void Pular()
    {
        if (Input.GetKeyDown(KeyCode.C) && EstanoChao)
        {
            rb.linearVelocity = Vector2.up * pulo;
            anim.SetTrigger("pulo");
        }
    }


    void Pausar()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            MenuPausa.SetActive(true);
            Time.timeScale = 0;
        }

    }

    public void Continuar()
    {
        Time.timeScale = 1;
        MenuPausa.SetActive(false);
        MenuControles.SetActive(false);
    }

    public void ContinuarTutorial()
    {
        TelasMenuTutoriais.SetActive(false);

        if (passouMenu4)
        {
            podeMover = false;
        }
        else
        {
            podeMover = true;
        }
    }

    public void Reiniciar()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(indice);
    }

    public void Proximo()
    {

        TelasMenuTutoriais.SetActive(false);
        menusIndice += 1;

        if (menusIndice >= tutorialManager.menusTutorial.Length)
        {
            ContinuarTutorial();
        }
        else
        {
            TelasMenuTutoriais = tutorialManager.menusTutorial[menusIndice];
            TelasMenuTutoriais.SetActive(true);
        }
    }

    public void PularTexto()
    {
        menusIndice = tutorialManager.menusTutorial.Length;
        tutorialbloco = true;
        Proximo();
    }

        /*menusIndice += 1;

        if (menusIndice == 1 && quantidadeDeMenus >= 2)
        {
            MenuTutorial1.SetActive(false);
            MenuTutorial2.SetActive(true);
            Time.timeScale = 0;
        }

        if (menusIndice == 2 && quantidadeDeMenus >= 3)
        {
            MenuTutorial2.SetActive(false);
            MenuTutorial3.SetActive(true);
            Time.timeScale = 0;
        }

        if (menusIndice == 3 && quantidadeDeMenus >= 4)
        {
            MenuTutorial3.SetActive(false);
            MenuTutorial4.SetActive(true);
            Time.timeScale = 0;
        }

        if (menusIndice == 4)
        {
            MenuTutorial4.SetActive(false);
            Time.timeScale = 1;

        }

    }

    public void PularTextos(int numeroMenu)
    {
        if (numeroMenu == 1)
        {
            MenuTutorial1.SetActive(false);
            Continuar();
        }
        if (numeroMenu == 2)
        {
            MenuTutorial2.SetActive(false);
            Continuar();
        }
        if (numeroMenu == 3)
        {
            MenuTutorial3.SetActive(false);
            Continuar();
        }
        if (numeroMenu == 4)
        {
            MenuTutorial4.SetActive(false);
            Continuar();
        }
    }*/

    public void PularTutorial() 
    {
        Time.timeScale = 1;
        //indice += 1;
        SceneManager.LoadScene(3);
    }

    public void PassarFase(int indice)
    {
        MenuToca.SetActive(false);
        Time.timeScale = 1;
        indice += 1;
        SceneManager.LoadScene(indice);
    }

    public void Controles()
    {
        MenuControles.SetActive(true);
    }


    void Update()
    {
        if (ativouTutorialBloco && Input.GetKeyDown(KeyCode.V))
        {
            Proximo();
            passouMenu4 = true;
        }

        if (passouMenu4 && (Input.GetKeyDown(KeyCode.Z) || Input.GetKeyDown(KeyCode.X))) 
        {
            Proximo();
        }

        if (podeMover)
        {
            Mover();
            Pular();
        }
        else
        {
            mover.x = 0;
            anim.SetFloat("andar", 0);
        }

        VerificarChao();

        Pausar();

    }

    private void FixedUpdate()
    {
        if (podeMover)
        {
            rb.linearVelocity = new Vector2(mover.x * velocidade, rb.linearVelocity.y);
        }

    }


    private void OnTriggerEnter2D(UnityEngine.Collider2D other)
    {
        if (other.gameObject.CompareTag("Bloco") && tutorialbloco == false)
        {
            AtivarBlocoTutorial();
        }

        if (other.gameObject.CompareTag("Toca"))
        {
            AtivarToca();
        }

    }


    private void AtivarToca()
    {
        MenuToca.SetActive(true);
        Time.timeScale = 0;
        //menusIndice = 0;
        //podeMover = false;

    }

    private void AtivarBlocoTutorial()
    {
        if (menusIndice < tutorialManager.menusTutorial.Length)
        {
            ativouTutorialBloco = true;
            podeMover = false;
            menusIndice += 1;
            TelasMenuTutoriais = tutorialManager.menusTutorial[menusIndice];
            TelasMenuTutoriais.SetActive(true);
            tutorialbloco = true;
        }

    }


}
