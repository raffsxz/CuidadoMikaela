using UnityEngine;

public class FoodButton : MonoBehaviour
{
    public GameManager.FoodType tipoDaComida;
    private GameManager gameManager;

    void Start()
    {
        // Usando o método atualizado recomendado pelo Unity para evitar avisos
        gameManager = Object.FindFirstObjectByType<GameManager>();
    }

    public void ClicarNaComida()
    {
        if (gameManager != null)
        {
            gameManager.TentarEntregarComida(tipoDaComida);
        }
    }
}