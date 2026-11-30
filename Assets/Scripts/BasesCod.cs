using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class BasesCod : MonoBehaviour
{
    //public BlocosControl blocosControl;
    //public int basesHorizontais = 0;
    //public int basesVerticais = 0;

   public bool baseEsq = false;
    public bool baseDir = false;
    public bool baseCima = false;
    public bool baseBaixo = false;

    [Header("Configurações de Movimento")]
    //Transform destino;
    public Transform destinoEsq;
    public Transform destinoDir;
    public Transform destinoCima;
    public Transform destinoBaixo;

    //public Position posicao;

    //public bool ativo = false;


    void Start()
    {
        
    }

    /*private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Bloco"))
        {
            
        }
    }*/


    void Update()
    {
        
    }
}
