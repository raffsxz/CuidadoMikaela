// AtendimentoUI.cs
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AtendimentoUI : MonoBehaviour
{
    public static AtendimentoUI Instancia;
    public static bool Aberta;

    public GameObject painel;
    public TMP_Text textoPedido;
    public Button botaoAnotar;

    Cliente clienteAtual;

    void Awake()
    {
        Instancia = this;
        Aberta = false;
        painel.SetActive(false);
        botaoAnotar.onClick.AddListener(Anotar);
    }

    public void Abrir(Cliente cliente)
    {
        clienteAtual = cliente;

        var sb = new StringBuilder();
        foreach (var c in cliente.pedido) sb.AppendLine(c.ToString());
        textoPedido.text = sb.ToString();

        painel.SetActive(true);
        Aberta = true;
    }

    void Anotar()
    {
        if (clienteAtual != null) clienteAtual.estado = Cliente.Estado.Anotado;
        clienteAtual = null;
        painel.SetActive(false);
        Aberta = false;
    }
}