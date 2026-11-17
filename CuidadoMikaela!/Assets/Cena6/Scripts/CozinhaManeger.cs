using System.Collections.Generic;
using System.Text;
using TMPro;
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

    [Header("Lista de clientes (livro)")]
    [SerializeField] private TMP_Text textoClientes;  // texto do livro onde a lista aparece
    [SerializeField] private string corRiscado = "#777777";
    [SerializeField] private float duracaoRisco = 0.5f;  // tempo do risco "desenhando" na linha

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
    private readonly StringBuilder sb = new StringBuilder(256);
    private readonly string[] nomes = new string[TotalComidas];
    private readonly int[] ultimaVez = new int[TotalComidas];
    private Comida[] escolhidas;
    private int clienteAtual;
    private int rodada;
    private bool finalizado;

    private string[] linhas;
    private int[] riscados;     // caracteres já riscados em cada linha
    private float[] progresso;  // 0..1
    private bool[] riscando;

    private void Start()
    {
        escolhidas = new Comida[slots.Length];
        MontarNomes();
        MontarLinhas();
        Reconstruir();
        enabled = false;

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

    // "FatiaDeTorta" -> "Fatia de Torta"
    private void MontarNomes()
    {
        for (int c = 0; c < TotalComidas; c++)
        {
            string n = ((Comida)c).ToString();
            sb.Clear();
            for (int i = 0; i < n.Length; i++)
            {
                if (i > 0 && char.IsUpper(n[i])) sb.Append(' ');
                sb.Append(n[i]);
            }
            nomes[c] = sb.ToString().Replace(" De ", " de ");
        }
    }

    private void MontarLinhas()
    {
        int n = clientes.Length;
        linhas = new string[n];
        riscados = new int[n];
        progresso = new float[n];
        riscando = new bool[n];

        for (int i = 0; i < n; i++)
        {
            sb.Clear();
            sb.Append("Cliente ").Append(i + 1).Append(": ");
            Comida[] itens = clientes[i].itens;
            for (int j = 0; j < itens.Length; j++)
            {
                if (j > 0) sb.Append(j == itens.Length - 1 ? " e " : ", ");
                sb.Append(nomes[(int)itens[j]]);
            }
            linhas[i] = sb.ToString();
        }
    }

    // Escreve a lista no livro; a parte já riscada de cada linha fica com <s>.
    private void Reconstruir()
    {
        if (textoClientes == null) return;

        sb.Clear();
        for (int i = 0; i < linhas.Length; i++)
        {
            string l = linhas[i];
            int k = riscados[i];

            if (k > 0)
            {
                sb.Append("<s><color=").Append(corRiscado).Append('>');
                sb.Append(l, 0, k);
                sb.Append("</color></s>");
            }
            sb.Append(l, k, l.Length - k);

            if (i < linhas.Length - 1) sb.Append('\n');
        }
        textoClientes.text = sb.ToString();
    }

    private void IniciarRisco(int i)
    {
        riscando[i] = true;
        progresso[i] = 0f;
        enabled = true;
    }

    // Só roda enquanto algum risco está sendo desenhado.
    private void Update()
    {
        bool alguem = false;
        bool mudou = false;
        float passo = Time.unscaledDeltaTime / Mathf.Max(duracaoRisco, 0.01f);

        for (int i = 0; i < riscando.Length; i++)
        {
            if (!riscando[i]) continue;

            progresso[i] += passo;
            int len = linhas[i].Length;
            int k = progresso[i] >= 1f ? len : Mathf.CeilToInt(progresso[i] * len);

            if (k != riscados[i])
            {
                riscados[i] = k;
                mudou = true;
            }

            if (progresso[i] >= 1f) riscando[i] = false;
            else alguem = true;
        }

        if (mudou) Reconstruir();
        if (!alguem) enabled = false;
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

        IniciarRisco(clienteAtual);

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