
using UnityEngine;

public class CameraPrincipal : MonoBehaviour
{

    [Header("Configurações da camera")]
    public Transform Personagem;
    public Vector3 Deslocamento;
    public float mover_fundo;

    // Update is called once per frame
    void LateUpdate()
    {
        if (Personagem != null)
        {
            Vector3 pos = new Vector3(Personagem.position.x + Deslocamento.x, Deslocamento.y, Deslocamento.z);
            transform.position = pos;
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Fundo"))
        {
            Vector2 p = collision.transform.position;
            p.x += mover_fundo;
            collision.transform.position = p;
        }

        if (collision.transform.name == "Parede")
        {
            Vector2 p = collision.transform.position;
            p.x += 7.38f;
            collision.transform.position = p;
        }
    }
}
