using UnityEngine;

public class Ingrediente : MonoBehaviour
{
    public Sprite spriteCortado; 
    [Header("Configurações de Áudio")]
    public AudioClip somDeCorte; 

    private bool jaFoiCortado = false;

    public void Cortar()
    {
      
        if (jaFoiCortado) return;

        jaFoiCortado = true;

     
        if (somDeCorte != null)
        {
            AudioSource.PlayClipAtPoint(somDeCorte, transform.position);
        }

        
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null && spriteCortado != null)
        {
            spriteRenderer.sprite = spriteCortado;
        }

        if (GerenciadorMissoes.instancia != null)
        {
            GerenciadorMissoes.instancia.RegistrarCorte(gameObject.name);
        }

        Debug.Log(gameObject.name + " foi cortado com sucesso!");

       
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }
}