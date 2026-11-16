using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// A ordem do enum DEVE ser a mesma ordem do array "sprites" no Inspector.
public enum Comida
{
    Abogui,
    Brigadeiro,
    Croissant,
    Cupcake,
    FatiaDeTorta,
    Macarons,
    Pizza,
    Refri,
    Rosquinha
}

public class CozinhaManager : MonoBehaviour
{
    [System.Serializable]
    public struct Pedido
    {
        public Comida[] itens;
    }

    [Header("Painel")]
    [SerializeField] private SlotComida[] slots;      // arraste os 4 slots
    [SerializeField] private Sprite[] sprites;        // 9 sprites, na ordem do enum Comida

    [Header("Telas")]
    [SerializeField] private GameObject telaDerrota;
    [SerializeField] private GameObject telaVitoria;  // opcional

    [Header("Clientes")]
    [SerializeField]
    private Pedido[] clientes =
    {
        new Pedido { itens = new[] { Comida.Cupcake } },
        new Pedido { itens = new[] { Comida.Pizza, Comida.Refri } },
        new Pedido { itens = new[] { Comida.Brigadeiro, Comida.Macarons, Comida.Rosquinha } },
        new Pedido { itens = new[] { Comida.Abogui } },
        new Pedido { itens = new[] { Comida.Croissant, Comida.FatiaDeTorta } }
    };

    private const int TotalComidas = 9;

    private readonly List<Comida> restantes = new List<Comida>(4);
    private readonly int[] ultimaVez = new int[TotalComidas];
    private Comida[] escolhidas;
    private int clienteAtual;
    private int rodada;
    private bool finalizado;

    private void Start()
    {
        escolhidas = new Comida[slots.Length];

        for (int i = 0; i < slots.Length; i++)
            slots[i].Iniciar(this);

        if (telaDerrota) telaDerrota.SetActive(false);
        if (telaVitoria) telaVitoria.SetActive(false);

        IniciarCliente(0);
    }

    private void IniciarCliente(int indice)
    {
        clienteAtual = indice;

        Comida[] itens = clientes[indice].itens;
        restantes.Clear();
        for (int i = 0; i < itens.Length; i++)
            restantes.Add(itens[i]);

        AtualizarSlots(itens);
    }

    // Garante que o pedido esteja no painel e completa o resto com as comidas
    // que apareceram há mais tempo, assim todas rodam entre os clientes.
    private void AtualizarSlots(Comida[] pedido)
    {
        rodada++;
        int total = slots.Length;
        int usados = 0;

        for (int i = 0; i < pedido.Length && usados < total; i++)
            escolhidas[usados++] = pedido[i];

        while (usados < total)
        {
            int melhor = -1;
            int menor = int.MaxValue;

            for (int c = 0; c < TotalComidas; c++)
            {
                if (JaEscolhida((Comida)c, usados)) continue;

                int v = ultimaVez[c];
                if (v < menor || (v == menor && Random.value < 0.5f))
                {
                    menor = v;
                    melhor = c;
                }
            }

            escolhidas[usados++] = (Comida)melhor;
        }

        // embaralha para o pedido não ficar sempre nas primeiras posições
        for (int i = total - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Comida tmp = escolhidas[i];
            escolhidas[i] = escolhidas[j];
            escolhidas[j] = tmp;
        }

        for (int i = 0; i < total; i++)
        {
            Comida c = escolhidas[i];
            ultimaVez[(int)c] = rodada;
            slots[i].Definir(c, sprites[(int)c]);
        }
    }

    private bool JaEscolhida(Comida c, int ate)
    {
        for (int i = 0; i < ate; i++)
            if (escolhidas[i] == c) return true;
        return false;
    }

    // Chamado pelo SlotComida ao clicar.
    public void Selecionar(Comida comida)
    {
        if (finalizado) return;

        int idx = restantes.IndexOf(comida);
        if (idx < 0)
        {
            Derrota();
            return;
        }

        restantes.RemoveAt(idx);
        if (restantes.Count > 0) return;

        if (clienteAtual + 1 < clientes.Length)
            IniciarCliente(clienteAtual + 1);
        else
            Vitoria();
    }

    private void Derrota()
    {
        finalizado = true;
        if (telaDerrota) telaDerrota.SetActive(true);
    }

    private void Vitoria()
    {
        finalizado = true;
        if (telaVitoria) telaVitoria.SetActive(true);
    }

    // Ligue no botão "Tentar novamente" da tela de derrota.
    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}