using System;
using TMPro;
using UnityEngine;

public class BlocosTutorial : MonoBehaviour
{
    public BlocosCodManager blocosCodMan;
    public BasesCod basesCod;

    public float velocidade = 3f;
    private Rigidbody2D rb;
    private Vector2 posicaoDestino;
    bool ativarMovimento = false;

    private SpriteRenderer resultadoBloco;

    public GameObject MenuBloco;
    public TMP_Text Valores_Bloco, Condicao_Bloco;

    public GameObject MenuErro;
    public TMP_Text Texto_Erro;
    bool horizontal = false;
    bool vertical = false;

    bool movendoHorizontal = false;
    bool responder = false;

    bool escolhendoDirecao = false;

    bool playerNoBloco = false;

    int[] valoresBloco;


    private PlayerTutorial playerControl;

    void Start()
    {
        resultadoBloco = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    public void BotaoAtivado()
    {
        if (playerControl != null)
        {
            playerControl.podeMover = false;
        }

        MenuBloco.SetActive(true);

        responder = true;

        escolhendoDirecao = false;

        valoresBloco = GerandoNumeros();
        Condicao_Bloco.text = string.Format("Condição: >{0}", valoresBloco[0]);
        Valores_Bloco.text = string.Format("[{0} _ ({1})]", valoresBloco[1], valoresBloco[2]);


    }


    private int[] GerandoNumeros()
    {
        int condicao = 0;
        int numero2 = 0;

        while (condicao == 0 || numero2 == 0)
        {
            condicao = UnityEngine.Random.Range(-20, 21);
            numero2 = UnityEngine.Random.Range(-8, 9);
        }

        int margem = Mathf.Abs(numero2) - 1;
        int minA = Mathf.Max(-20, condicao - margem);
        int maxA = Mathf.Min(20, condicao + margem);

        int numero1 = 0;
        while (numero1 == 0)
        {
            numero1 = UnityEngine.Random.Range(minA, maxA + 1);
        }

        return new int[] { condicao, numero1, numero2 };
    }

    public void ContinuarErro()
    {
        Time.timeScale = 1;
        MenuErro.SetActive(false);
    }

    public void MovendoBloco(bool movendoHorizontal)
    {


        if (movendoHorizontal)
        {

            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {

                if (basesCod != null && basesCod.baseEsq)
                {
                    posicaoDestino = basesCod.destinoEsq.position;
                    ativarMovimento = true;


                    escolhendoDirecao = false;
                    MenuBloco.SetActive(false);
                }
                else
                {
                    MenuErro.SetActive(true);
                    Texto_Erro.text = "Não há como se mover para esquerda, tente novamente.";


                    Time.timeScale = 0;
                }
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                if (basesCod != null && basesCod.baseDir)
                {
                    posicaoDestino = basesCod.destinoDir.position;
                    ativarMovimento = true;
                    escolhendoDirecao = false;
                    MenuBloco.SetActive(false);
                }
                else
                {
                    MenuErro.SetActive(true);
                    Texto_Erro.text = "Não há como se mover para direita, tente novamente.";
                    Time.timeScale = 0;
                }
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (basesCod != null && basesCod.baseCima)
                {
                    posicaoDestino = basesCod.destinoCima.position;
                    ativarMovimento = true;
                    escolhendoDirecao = false;
                    MenuBloco.SetActive(false);
                }
                else
                {
                    MenuErro.SetActive(true);
                    Texto_Erro.text = "Não há como se mover para cima, tente novamente.";
                    Time.timeScale = 0;
                }
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if (basesCod != null && basesCod.baseBaixo)
                {
                    posicaoDestino = basesCod.destinoBaixo.position;
                    ativarMovimento = true;
                    escolhendoDirecao = false;
                    MenuBloco.SetActive(false);
                }
                else
                {
                    MenuErro.SetActive(true);
                    Texto_Erro.text = "Não há como se mover para baixo, tente novamente.";
                    Time.timeScale = 0;
                }
            }
        }
    }

    public void RespostaAoBloco()
    {
        resultadoBloco.sprite = blocosCodMan.spritesResultadoBloco[3];

        if (Input.GetKeyDown(KeyCode.Z))
        {
            Condicao_Bloco.text = string.Format("Condição: >{0}", valoresBloco[0]);
            Valores_Bloco.text = string.Format("[{0} + ({1})]", valoresBloco[1], valoresBloco[2]);

            if ((valoresBloco[1] + valoresBloco[2]) > valoresBloco[0])
            {
                if (horizontal)
                {
                    resultadoBloco.sprite = blocosCodMan.spritesResultadoBloco[0];
                    movendoHorizontal = true;


                    escolhendoDirecao = true;
                }
                else
                {
                    resultadoBloco.sprite = blocosCodMan.spritesResultadoBloco[2];
                    MenuErro.SetActive(true);
                    Texto_Erro.text = "Não há como se mover para os lados, tente novamente.";
                    Time.timeScale = 0;
                    return;
                }
            }
            else
            {
                if (vertical)
                {
                    resultadoBloco.sprite = blocosCodMan.spritesResultadoBloco[1];


                    movendoHorizontal = false;
                    escolhendoDirecao = true;
                }
                else
                {
                    resultadoBloco.sprite = blocosCodMan.spritesResultadoBloco[2];
                    MenuErro.SetActive(true);
                    Texto_Erro.text = "Não há como se mover na vertical, tente novamente.";
                    Time.timeScale = 0;
                    return;
                }
            }

            responder = false;
        }
        else if (Input.GetKeyDown(KeyCode.X))
        {
            Condicao_Bloco.text = string.Format("Condição: >{0}", valoresBloco[0]);
            Valores_Bloco.text = string.Format("[{0} - ({1})]", valoresBloco[1], valoresBloco[2]);

            if ((valoresBloco[1] + (-1 * (valoresBloco[2]))) > valoresBloco[0])
            {
                if (horizontal)
                {
                    resultadoBloco.sprite = blocosCodMan.spritesResultadoBloco[0];
                    movendoHorizontal = true;
                    escolhendoDirecao = true;
                }
                else
                {
                    resultadoBloco.sprite = blocosCodMan.spritesResultadoBloco[2];
                    MenuErro.SetActive(true);
                    Texto_Erro.text = "Não há como se mover para os lados, tente novamente.";
                    Time.timeScale = 0;
                    return;
                }
            }
            else
            {
                if (vertical)
                {
                    resultadoBloco.sprite = blocosCodMan.spritesResultadoBloco[1];
                    movendoHorizontal = false;
                    escolhendoDirecao = true;
                }
                else
                {
                    resultadoBloco.sprite = blocosCodMan.spritesResultadoBloco[2];
                    MenuErro.SetActive(true);
                    Texto_Erro.text = "Não há como se mover na vertical, tente novamente.";
                    Time.timeScale = 0;
                    return;
                }
            }

            responder = false;
        }
        else if (Input.GetKeyDown(KeyCode.V))
        {
            MenuBloco.SetActive(false);
            if (playerControl != null)
            {
                playerControl.podeMover = true;
            }
            responder = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

            playerControl = other.GetComponent<PlayerTutorial>();
            playerNoBloco = true;
            other.transform.SetParent(transform);
        }

        if (other.gameObject.CompareTag("Base"))
        {

            BasesCod novaBase = other.GetComponent<BasesCod>();
            if (novaBase != null)
            {
                basesCod = novaBase;
                horizontal = (basesCod.baseEsq || basesCod.baseDir);
                vertical = (basesCod.baseBaixo || basesCod.baseCima);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            MenuBloco.SetActive(false);
            playerNoBloco = false;

            if (other.transform.parent == transform && gameObject.activeInHierarchy)
            {
                other.transform.SetParent(null);
            }
        }
    }

    void Update()
    {

        if (Time.timeScale == 0) return;

        if (responder)
        {
            RespostaAoBloco();

        }
        else if (escolhendoDirecao)
        {
            MovendoBloco(movendoHorizontal);
        }
        else if ((playerNoBloco && Input.GetKeyDown(KeyCode.V)) && ativarMovimento == false)
        {
            BotaoAtivado();
        }


    }

    void FixedUpdate()
    {
        if (ativarMovimento)
        {
            Vector2 novaPosicao = Vector2.MoveTowards(rb.position, posicaoDestino, velocidade * Time.fixedDeltaTime);
            rb.MovePosition(novaPosicao);


            if (Vector2.Distance(rb.position, posicaoDestino) < 0.01f)
            {
                rb.MovePosition(posicaoDestino);
                ativarMovimento = false;

                if (playerControl != null)
                {
                    playerControl.podeMover = true;
                }
            }
        }
    }
}
