using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class PainelComidasManager : MonoBehaviour
{
    [System.Serializable]
    public struct SlotQuadrado
    {
        public GameObject objetoQuadrado; // Arraste o "Quadrado1", "Quadrado2", etc. aqui
        public Image imagemComidaNoQuadrado; // O componente Image que mostra o desenho da comida dentro desse quadrado
    }

    [Header("Os 4 Quadrados do Painel")]
    public List<SlotQuadrado> quadradosDoPainel;

    [Header("Banco de Sprites das Comidas")]
    // Aqui você cadastra a imagem correspondente a cada tipo de comida
    public Sprite spriteAbogui;
    public Sprite spriteBrigadeiro;
    public Sprite spriteCroissant;
    public Sprite spriteCupcake;
    public Sprite spriteFatiaDeTorta;
    public Sprite spriteMacarons;
    public Sprite spritePizza;
    public Sprite spriteRefri;
    public Sprite spriteRosquinha;

    // Método chamado pelo GameManager para atualizar o painel a cada cliente
    public void AtualizarPainelPorCliente(List<GameManager.FoodType> comidasDesteCliente)
    {
        // Primeiro, desativa todos os quadrados por segurança
        for (int i = 0; i < quadradosDoPainel.Count; i++)
        {
            if (quadradosDoPainel[i].objetoQuadrado != null)
            {
                quadradosDoPainel[i].objetoQuadrado.SetActive(false);
            }
        }

        // Ativa apenas os quadrados necessários para os itens do cliente atual e define os sprites
        for (int i = 0; i < comidasDesteCliente.Count && i < quadradosDoPainel.Count; i++)
        {
            var slot = quadradosDoPainel[i];
            var tipoComida = comidasDesteCliente[i];

            if (slot.objetoQuadrado != null)
            {
                slot.objetoQuadrado.SetActive(true); // Mostra o quadrado

                // Muda a imagem da comida dentro do quadrado correspondente
                if (slot.imagemComidaNoQuadrado != null)
                {
                    slot.imagemComidaNoQuadrado.sprite = ObterSpriteDaComida(tipoComida);
                }
            }
        }
    }

    // Relaciona o Enum com o Sprite correspondente
    private Sprite ObterSpriteDaComida(GameManager.FoodType comida)
    {
        switch (comida)
        {
            case GameManager.FoodType.Abogui: return spriteAbogui;
            case GameManager.FoodType.Brigadeiro: return spriteBrigadeiro;
            case GameManager.FoodType.Croissant: return spriteCroissant;
            case GameManager.FoodType.Cupcake: return spriteCupcake;
            case GameManager.FoodType.FatiaDeTorta: return spriteFatiaDeTorta;
            case GameManager.FoodType.Macarons: return spriteMacarons;
            case GameManager.FoodType.Pizza: return spritePizza;
            case GameManager.FoodType.Refri: return spriteRefri;
            case GameManager.FoodType.Rosquinha: return spriteRosquinha;
            default: return null;
        }
    }
}