using UnityEngine;

public class Tigela : MonoBehaviour
{
    [Header("Sprites da Tigela")]
    public Sprite spriteTigelaVazia;
    public Sprite spriteComAcucar;
    public Sprite spriteComOvo;
    public Sprite spriteComFarinha;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Deteta quando um objeto entra na área da tigela
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verifica se o objeto tem a Tag "Comida"
        if (collision.CompareTag("Comida"))
        {
            string nomeObjeto = collision.gameObject.name;

            // Muda o sprite da tigela de acordo com o nome do objeto
            if (nomeObjeto.Contains("Acucar"))
            {
                spriteRenderer.sprite = spriteComAcucar;
            }
            else if (nomeObjeto.Contains("Ovo"))
            {
                spriteRenderer.sprite = spriteComOvo;
            }
            else if (nomeObjeto.Contains("Farinha"))
            {
                spriteRenderer.sprite = spriteComFarinha;
            }

            // Destrói o ingrediente arrastado para parecer que caiu dentro da tigela
            Destroy(collision.gameObject);
        }
    }
}
    }
}
