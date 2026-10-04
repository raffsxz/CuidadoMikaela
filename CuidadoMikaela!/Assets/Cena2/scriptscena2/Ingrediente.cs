using UnityEngine;

public class Ingrediente : MonoBehaviour
{
    public Sprite spriteCortado; // Aqui você vai arrastar a imagem da farinha aberta/cortada
    private bool jaFoiCortado = false;

    public void Cortar()
    {
        // Se já foi cortado, não faz nada
        if (jaFoiCortado) return;

        jaFoiCortado = true;

        // Pega o componente visual para trocar a imagem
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

        // Desativa o colisor para o jogador não cortar o mesmo objeto duas vezes no ar
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
    }
}