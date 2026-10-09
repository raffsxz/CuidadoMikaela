using UnityEngine;

public class Pote : MonoBehaviour
{
    [Header("Configurações Visuais")]
    public SpriteRenderer spriteRenderer;
    public Sprite poteCheioSprite;

    private bool ingredienteDentro = false;

   
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ingrediente"))
        {
            ingredienteDentro = true;
        }
    }

    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ingrediente"))
        {
            ingredienteDentro = false;
        }
    }

    
    public void TentarColocarIngrediente(GameObject ingrediente)
    {
        if (ingredienteDentro)
        {
            MudarVisualDoPote();
            Destroy(ingrediente);
        }
    }

    private void MudarVisualDoPote()
    {
        if (spriteRenderer != null && poteCheioSprite != null)
        {
            spriteRenderer.sprite = poteCheioSprite;
        }
    }
}