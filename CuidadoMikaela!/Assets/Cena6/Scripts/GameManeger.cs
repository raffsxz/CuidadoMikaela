using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public enum FoodType { Abogui, Brigadeiro, Croissant, Cupcake, FatiaDeTorta, Macarons, Pizza, Refri, Rosquinha }

    [System.Serializable]
    public struct PedidoCliente
    {
        public string nomeCliente;
        public FoodType comidaDesejada;
        public List<FoodType> opcoesDisponiveisNoPainel;
    }

    [Header("Lista de Clientes e Pedidos")]
    public List<PedidoCliente> listaDePedidos = new List<PedidoCliente>();
    private int indiceClienteAtual = 0;

    [Header("Interface (UI)")]
    public TMP_Text textoBlocoNotas;
    public PainelComidasManager painelComidasManager;

    void Start()
    {
        AtualizarEstadoDoJogo();
    }

    public void TentarEntregarComida(FoodType comidaSelecionada)
    {
        if (indiceClienteAtual >= listaDePedidos.Count) return;

        if (comidaSelecionada == listaDePedidos[indiceClienteAtual].comidaDesejada)
        {
            indiceClienteAtual++;

            if (indiceClienteAtual >= listaDePedidos.Count)
            {
                Debug.Log("Você venceu o dia!");
            }
            else
            {
                AtualizarEstadoDoJogo();
            }
        }
        else
        {
            ERRO_ReiniciarJogo();
        }
    }

    void AtualizarEstadoDoJogo()
    {
        AtualizarBlocoDeNotas();

        if (painelComidasManager != null && listaDePedidos.Count > 0)
        {
            var opcoesAtuais = listaDePedidos[indiceClienteAtual].opcoesDisponiveisNoPainel;
            // Nome corrigido para coincidir com o PainelComidasManager
            painelComidasManager.AtualizarPainelPorCliente(opcoesAtuais);
        }
    }

    void AtualizarBlocoDeNotas()
    {
        string textoFormatado = "";

        for (int i = 0; i < listaDePedidos.Count; i++)
        {
            string nomeCliente = listaDePedidos[i].nomeCliente;
            string pedidoStr = listaDePedidos[i].comidaDesejada.ToString();

            if (i < indiceClienteAtual)
            {
                textoFormatado += $"<s>- {nomeCliente}: {pedidoStr} (Atendido)</s>\n";
            }
            else if (i == indiceClienteAtual)
            {
                textoFormatado += $"> <b>{nomeCliente} quer: {pedidoStr}</b> <-\n";
            }
            else
            {
                textoFormatado += $"- {nomeCliente}: {pedidoStr}\n";
            }
        }

        if (textoBlocoNotas != null)
        {
            textoBlocoNotas.text = textoFormatado;
        }
    }

    void ERRO_ReiniciarJogo()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}