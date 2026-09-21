using UnityEngine;
using UnityEngine.SceneManagement;

public class BotaoPlay : MonoBehaviour
{
    [Tooltip("Nome exato da cena do jogo (precisa estar no Build Settings)")]
    public string Cena1 = "Jogo";

    // Chame essa função no evento OnClick() do botão Play
    public void Jogar()
    {
        SceneManager.LoadScene(Cena1);
    }
}