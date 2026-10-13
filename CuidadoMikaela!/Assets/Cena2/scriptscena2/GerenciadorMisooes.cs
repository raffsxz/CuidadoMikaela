using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.Events;

public class GerenciadorMissoes : MonoBehaviour
{
    public static GerenciadorMissoes instancia;

   
    [System.Serializable]
    public class MissaoIngrediente
    {
        public string nomeDaMissao = "Nova Missão";

        [Header("Configurações do Alvo")]
        public GameObject prefabDoIngrediente;
        public int metaQuantidade = 5;

        [Header("Interface e Áudio")]
        public TextMeshProUGUI componenteTexto;
        public string formatoTextoOriginal = "- 0/5 farinhas";
        public AudioClip somAoCompletar;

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
    public UnityEvent aoVencerJogo;
    public UnityEvent aoPerderJogo;

    private AudioSource fonteDeAudio; 

    void Awake()
    {
        if (instancia == null) instancia = this;
        else Destroy(gameObject);

        fonteDeAudio = GetComponent<AudioSource>();
        if (fonteDeAudio == null)
        {
            fonteDeAudio = gameObject.AddComponent<AudioSource>();
        }
    }

    void Start()
    {
    Time.timeScale = 1f;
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
            
            if (missao.prefabDoIngrediente == null) continue;

            
            string nomeDoPrefab = missao.prefabDoIngrediente.name;

            
            if (nomeDoIngrediente.Contains(nomeDoPrefab))
            {
             
                if (missao.concluida)
                {
                    PunirJogadorPorExcesso();
                    return;
                }

                missao.atualQuantidade++;

                
                if (missao.componenteTexto != null)
                {
                    string textoModificado = missao.formatoTextoOriginal.Replace("0", missao.atualQuantidade.ToString());
                    missao.componenteTexto.text = textoModificado;
                }

                
                if (missao.atualQuantidade >= missao.metaQuantidade)
                {
                    missao.concluida = true;

                    string textoFinalPronto = missao.formatoTextoOriginal.Replace("0", missao.metaQuantidade.ToString());
                    RiscarTexto(missao.componenteTexto, textoFinalPronto);

                   
                    if (missao.somAoCompletar != null && fonteDeAudio != null)
                    {
                        fonteDeAudio.PlayOneShot(missao.somAoCompletar);
                    }
                }

                return;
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