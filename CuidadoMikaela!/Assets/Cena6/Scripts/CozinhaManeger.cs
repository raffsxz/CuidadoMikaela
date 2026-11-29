using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// A ordem do enum DEVE ser a mesma ordem do array "sprites" no Inspector.
public enum Comida
{
    Hamburguer,
    Brigadeiro,
    Croissant,
    Cupcake,
    Torta,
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
    [SerializeField] private float duracaoRisco = 0.4f;  // tempo do risco "desenhando" em cada comida

    [Header("Telas")]
    [SerializeField] private GameObject telaDerrota;
    [SerializeField] private GameObject telaVitoria;  // opcional

    [Header("Fade das telas")]
    [SerializeField] private float duracaoFade = 0.6f;

    [Header("Som")]
    [SerializeField] private AudioClip somAcerto;      // som ao clicar na comida certa
    [SerializeField, Range(0f, 1f)] private float volumeAcerto = 0.8f;
    [SerializeField] private AudioSource audioFonte;   // opcional; se vazio, é criado sozinho

    [Header("Clientes")]
    [SerializeField]
    private Pedido[] clientes =
    {
        new Pedido { itens = new[] { Comida.Cupcake } },
        new Pedido { itens = new[] { Comida.Pizza, Comida.Refri } },
        new Pedido { itens = new[] { Comida.Brigadeiro, Comida.Macarons, Comida.Rosquinha } },
        new Pedido { itens = new[] { Comida.Hamburguer } },
        new Pedido { itens = new[] { Comida.Croissant, Comida.Torta } }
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
    private int[][] inicio;      // posição de cada comida dentro da linha
    private int[][] tamanho;     // tamanho do nome de cada comida
    private int[][] spanIni;     // onde começa o risco de cada comida (inclui o " e " / ", " ligado a ela)
    private int[][] spanLen;     // tamanho total do risco
    private int[][] riscados;    // caracteres já riscados de cada comida
    private bool[][] marcado;    // comida já clicada
    private float[][] progresso; // 0..1
    private bool[][] riscando;

    private void Start()
    {
        escolhidas = new Comida[slots.Length];

        if (audioFonte == null)
        {
            audioFonte = gameObject.AddComponent<AudioSource>();
            audioFonte.playOnAwake = false;
        }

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
        inicio = new int[n][];
        tamanho = new int[n][];
        spanIni = new int[n][];
        spanLen = new int[n][];
        riscados = new int[n][];
        marcado = new bool[n][];
        progresso = new float[n][];
        riscando = new bool[n][];

        for (int i = 0; i < n; i++)
        {
            Comida[] itens = clientes[i].itens;
            int m = itens.Length;
            inicio[i] = new int[m];
            tamanho[i] = new int[m];
            spanIni[i] = new int[m];
            spanLen[i] = new int[m];
            riscados[i] = new int[m];
            marcado[i] = new bool[m];
            progresso[i] = new float[m];
            riscando[i] = new bool[m];

            sb.Clear();
            sb.Append("Cliente ").Append(i + 1).Append(": ");
            for (int j = 0; j < m; j++)
            {
                if (j > 0) sb.Append(j == m - 1 ? " e " : ", ");
                string nome = nomes[(int)itens[j]];
                inicio[i][j] = sb.Length;
                tamanho[i][j] = nome.Length;
                sb.Append(nome);
            }
            linhas[i] = sb.ToString();
        }
    }

    // Escreve a lista no livro; a parte já riscada de cada comida fica com <s>.
    private void Reconstruir()
    {
        if (textoClientes == null) return;

        sb.Clear();
        for (int i = 0; i < linhas.Length; i++)
        {
            string l = linhas[i];
            int pos = 0;

            for (int j = 0; j < inicio[i].Length; j++)
            {
                int k = riscados[i][j];
                if (k <= 0) continue;

                int ini = spanIni[i][j];
                sb.Append(l, pos, ini - pos);
                sb.Append("<s><color=").Append(corRiscado).Append('>');
                sb.Append(l, ini, k);
                sb.Append("</color></s>");
                pos = ini + k;
            }

            sb.Append(l, pos, l.Length - pos);
            if (i < linhas.Length - 1) sb.Append('\n');
        }
        textoClientes.text = sb.ToString();
    }

    // O " e " / ", " entre duas comidas é riscado junto com a que for clicada depois,
    // assim a linha fica contínua quando as duas estão riscadas.
    private void IniciarRisco(int c, Comida comida)
    {
        Comida[] itens = clientes[c].itens;
        for (int j = 0; j < itens.Length; j++)
        {
            if (itens[j] != comida || marcado[c][j]) continue;

            marcado[c][j] = true;
            int ini = inicio[c][j];
            int len = tamanho[c][j];

            if (j > 0 && marcado[c][j - 1])
            {
                int sep = ini - (inicio[c][j - 1] + tamanho[c][j - 1]);
                ini -= sep;
                len += sep;
            }
            if (j < itens.Length - 1 && marcado[c][j + 1])
                len += inicio[c][j + 1] - (inicio[c][j] + tamanho[c][j]);

            spanIni[c][j] = ini;
            spanLen[c][j] = len;
            progresso[c][j] = 0f;
            riscando[c][j] = true;
            enabled = true;
            return;
        }
    }

    // Só roda enquanto algum risco está sendo desenhado.
    private void Update()
    {
        bool alguem = false;
        bool mudou = false;
        float passo = Time.unscaledDeltaTime / Mathf.Max(duracaoRisco, 0.01f);

        for (int i = 0; i < riscando.Length; i++)
        {
            for (int j = 0; j < riscando[i].Length; j++)
            {
                if (!riscando[i][j]) continue;

                progresso[i][j] += passo;
                int len = spanLen[i][j];
                int k = progresso[i][j] >= 1f ? len : Mathf.CeilToInt(progresso[i][j] * len);

                if (k != riscados[i][j])
                {
                    riscados[i][j] = k;
                    mudou = true;
                }

                if (progresso[i][j] >= 1f) riscando[i][j] = false;
                else alguem = true;
            }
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
        if (somAcerto) audioFonte.PlayOneShot(somAcerto, volumeAcerto);
        IniciarRisco(clienteAtual, comida);
        if (restantes.Count > 0) return;

        if (clienteAtual + 1 < clientes.Length)
            IniciarCliente(clienteAtual + 1);
        else
            Vitoria();
    }

    private void Derrota()
    {
        finalizado = true;
        if (telaDerrota) StartCoroutine(FadeIn(telaDerrota));
    }

    private void Vitoria()
    {
        finalizado = true;
        if (telaVitoria) StartCoroutine(FadeIn(telaVitoria));
    }

    // Liga a tela com alpha 0 e sobe até 1. Usa CanvasGroup (criado se não existir).
    private IEnumerator FadeIn(GameObject tela)
    {
        CanvasGroup grupo = tela.GetComponent<CanvasGroup>();
        if (grupo == null) grupo = tela.AddComponent<CanvasGroup>();

        grupo.alpha = 0f;
        tela.SetActive(true);

        float t = 0f;
        float dur = Mathf.Max(duracaoFade, 0.01f);
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.Clamp01(t / dur);
            yield return null;
        }
        grupo.alpha = 1f;
    }

    // Ligue no botão "Tentar novamente" da tela de derrota.
    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}