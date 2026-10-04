using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.Events;

public class GerenciadorMissoes : MonoBehaviour
{
    public static GerenciadorMissoes instancia;

    // Estrutura completa de cada missão configurável no Inspector
    [System.Serializable]
    public class MissaoIngrediente
    {
        public string nomeDaMissao = "Nova Missão";

        [Header("Configurações do Alvo")]
        public GameObject prefabDoIngrediente; // Arraste o seu prefab azul (Farinha, Ovo, Açúcar) direto aqui!
        public int metaQuantidade = 5;

        [Header("Interface e Áudio")]
        public TextMeshProUGUI componenteTexto; // O texto correspondente no caderno
        public string formatoTextoOriginal = "- 0/5 farinhas"; // Como reescrever o texto (mantenha o número '0')
        public AudioClip somAoCompletar;       // O som que vai tocar quando ESTA missão for concluída!

        [HideInInspector] public int atualQuantidade = 0;
        [HideInInspector] public bool concluida = false;
    }

    [Header("Configurações do Timer")]
    public float tempoInicial = 60f;
    public TextMeshProUGUI textoTimer;
    private float tempoAtual;
    private bool jogoAtivo = true;

    [Header("Lista Dinâmica de Missões")]
    [Tooltip("Clique no '+' para criar missões totalmente independentes!")]
    public List<MissaoIngrediente> listaDeMissoes = new List<MissaoIngrediente>();

    [Header("Eventos Gerais (Unity Events)")]
    public UnityEvent aoVencerJogo;   // Ativa quando TODAS as missões da lista forem riscadas
    public UnityEvent aoPerderJogo;   // Ativa quando o tempo acabar

    private AudioSource fonteDeAudio; // Componente interno para tocar os sons das missões

    void Awake()
    {
        if (instancia == null) instancia = this;
        else Destroy(gameObject);

        // Garante ou cria um AudioSource no objeto para podermos tocar os efeitos sonoros
        fonteDeAudio = GetComponent<AudioSource>();
        if (fonteDeAudio == null)
        {
            fonteDeAudio = gameObject.AddComponent<AudioSource>();
        }
    }

    void Start()
    {
        tempoAtual = tempoInicial;
    }

    void Update()
    {
        if (!jogoAtivo) return;

        tempoAtual -= Time.deltaTime;

        if (textoTimer != null)
        {
            textoTimer.text = Mathf.Max(0, Mathf.CeilToInt(tempoAtual)).ToString();
        }

        if (tempoAtual <= 0)
        {
            GameOverPorTempo();
        }
    }

    public void RegistrarCorte(string nomeDoIngrediente)
    {
        if (!jogoAtivo) return;

        foreach (MissaoIngrediente missao in listaDeMissoes)
        {
            // Valida se o prefab foi colocado na missão antes de checar o nome
            if (missao.prefabDoIngrediente == null) continue;

            // Pega o nome limpo do prefab associado à missão
            string nomeDoPrefab = missao.prefabDoIngrediente.name;

            // Verifica se o ingrediente cortado bate com o desta missão
            if (nomeDoIngrediente.Contains(nomeDoPrefab))
            {
                // PUNIÇÃO: Se já completou esta receita e continuou fatiando por engano
                if (missao.concluida)
                {
                    PunirJogadorPorExcesso();
                    return;
                }

                missao.atualQuantidade++;

                // Atualiza o contador na tela ao vivo (caça o caractere '0' e troca pelo número atual)
                if (missao.componenteTexto != null)
                {
                    string textoModificado = missao.formatoTextoOriginal.Replace("0", missao.atualQuantidade.ToString());
                    missao.componenteTexto.text = textoModificado;
                }

                // Se bateu a meta exata desta missão
                if (missao.atualQuantidade >= missao.metaQuantidade)
                {
                    missao.concluida = true;

                    string textoFinalPronto = missao.formatoTextoOriginal.Replace("0", missao.metaQuantidade.ToString());
                    RiscarTexto(missao.componenteTexto, textoFinalPronto);

                    // Toca o som exclusivo configurado para ESTA missão!
                    if (missao.somAoCompletar != null && fonteDeAudio != null)
                    {
                        fonteDeAudio.PlayOneShot(missao.somAoCompletar);
                    }
                }

                return; // Encontrou o ingrediente correspondente, para o loop
            }
        }
    }

    void PunirJogadorPorExcesso()
    {
        tempoAtual -= 10f;
        Debug.Log("PUNIÇÃO! -10s por excesso de ingrediente.");

        if (textoTimer != null)
        {
            StartCoroutine(EfeitoPiscarVermelho());
        }
    }

    System.Collections.IEnumerator EfeitoPiscarVermelho()
    {
        Color corOriginal = textoTimer.color;
        textoTimer.color = Color.red;
        yield return new WaitForSeconds(0.3f);
        textoTimer.color = corOriginal;
    }

    void RiscarTexto(TextMeshProUGUI componenteTexto, string textoOriginal)
    {
        if (componenteTexto != null)
        {
            componenteTexto.text = $"<s>{textoOriginal}</s>";
            componenteTexto.color = new Color(0.4f, 0.4f, 0.4f);
        }

        ChecarVitoriaGeral();
    }

    void ChecarVitoriaGeral()
    {
        foreach (MissaoIngrediente missao in listaDeMissoes)
        {
            if (!missao.concluida) return;
        }

        jogoAtivo = false;
        Time.timeScale = 0f;

        if (aoVencerJogo != null) aoVencerJogo.Invoke();
    }

    void GameOverPorTempo()
    {
        jogoAtivo = false;
        if (textoTimer != null) textoTimer.text = "0";
        Time.timeScale = 0f;

        if (aoPerderJogo != null) aoPerderJogo.Invoke();
    }
}