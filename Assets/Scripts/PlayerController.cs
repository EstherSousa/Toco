using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{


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

    float tempo = 0f;
    public static float tempoTotalAcumulado = 0f;
    public static float tempoFinal = 0f;

    int indice;

    [Header("Menu")]
    public TMP_Text Texto_Tempo, Tempo_Pausa, Tempo_Final, Tempo_Score, Tempo_Toca;
    public GameObject MenuPausa;
    public GameObject MenuMorte;
    public GameObject MenuToca;


    [HideInInspector] public bool podeMover = true;


    private bool facingRight = true;
    public GameObject MenuControles;



    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sp = GetComponent<SpriteRenderer>();
        indice = SceneManager.GetActiveScene().buildIndex;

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

    void AtualizarTempo()
    {
        int horas = Mathf.FloorToInt(tempo / 3600);
        int min = Mathf.FloorToInt((tempo % 3600) / 60);
        int seg = Mathf.FloorToInt(tempo % 60);

        Tempo_Toca.text = Tempo_Final.text = Tempo_Pausa.text = Texto_Tempo.text = string.Format("{0:00} : {1:00} : {2:00}", horas, min, seg);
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

    public void Reiniciar()
    {
        MenuMorte.SetActive(false);
        Time.timeScale = 1;
        SceneManager.LoadScene(indice);
    }

    public void Controles()
    {
        MenuControles.SetActive(true);
        Time.timeScale = 0;
    }

    public void PassarFase(int indice)
    {
        MenuToca.SetActive(false);
        Time.timeScale = 1;
        indice += 1;
        if (indice == 6)
        {
            tempoFinal = tempoTotalAcumulado;
            SceneManager.LoadScene(indice);
        }
        else
        {
            SceneManager.LoadScene(indice);
        }
    }


    void Update()
    {
        tempo += Time.deltaTime;
        AtualizarTempo();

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


        if (other.gameObject.CompareTag("Toca"))
        {
            AtivarToca();
        }

        if (other.gameObject.CompareTag("Inimigo"))
        {
            AtivarInimigo();
        }


    }


    private void AtivarToca()
    {
        MenuToca.SetActive(true);
        Time.timeScale = 0;

        tempoTotalAcumulado += tempo;

        int horas = Mathf.FloorToInt(tempoTotalAcumulado / 3600);
        int min = Mathf.FloorToInt((tempoTotalAcumulado % 3600) / 60);
        int seg = Mathf.FloorToInt(tempoTotalAcumulado % 60);

        Tempo_Score.text = string.Format("{0:00} : {1:00} : {2:00}", horas, min, seg);
    }

    private void AtivarInimigo()
    {

        MenuMorte.SetActive(true);
        Time.timeScale = 0;
    }

}
