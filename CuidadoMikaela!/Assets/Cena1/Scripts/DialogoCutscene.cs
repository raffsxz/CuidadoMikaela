using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DialogoCutscene : MonoBehaviour
{
    [Serializable] public class Fala
    {
        public string pessoa;
        [TextArea(3, 7)] public string texto;
        public Sprite fundo, retrato;
        public bool preto, lembranca, cliente, pretoEBranco, pausaDramatica;
    }
    public Fala[] falas;
    public Image fundo, mikaela, memoria, cliente;
    public Material materialMemoria;
    public TMP_Text nome, texto, dica, contador, capitulo;
    public CanvasGroup painelDialogo, cortina, convite, cartaAberta;
    public Button avancar, abrirCarta, aceitar;
    public RectTransform papel;
    public ReceitaFade fade;
    public AudioSource efeitos, musica;
    public AudioClip somLetra, somPagina, somPapel, somAceitar;
    public bool terminarComCarta;
    public string proximaCena;
    public string tituloCapitulo;
    [Range(15, 70)] public float letrasPorSegundo = 38;
    public int Indice { get; private set; }
    public bool Digitando { get; private set; }
    public bool Ocupada { get; private set; } = true;
    public bool ConviteVisivel => convite.alpha > .99f;
    public bool CartaAberta => cartaAberta.alpha > .99f;
    public bool PodeAvancar => !Ocupada && !fade.EmTransicao && !ConviteVisivel && Time.unscaledTime >= liberarEntrada;
    private Coroutine digitacao;
    private float liberarEntrada, proximoSom;
    private Vector2 origemMikaela, origemMemoria;
#if ENABLE_INPUT_SYSTEM
    private InputAction teclaAvancar;
#endif
    private void Awake()
    {
        origemMikaela = mikaela.rectTransform.anchoredPosition;
        origemMemoria = memoria.rectTransform.anchoredPosition;
        Grupo(convite, 0, false); Grupo(cartaAberta, 0, false); Grupo(cortina, 0, false);
        aceitar.interactable = false;
        avancar.onClick.AddListener(Avancar);
        abrirCarta.onClick.AddListener(AbrirCarta);
        aceitar.onClick.AddListener(AceitarConvite);
        texto.maxVisibleCharacters = 0;
    }
    private void OnEnable()
    {
#if ENABLE_INPUT_SYSTEM
        teclaAvancar = new InputAction("Avançar diálogo", InputActionType.Button);
        teclaAvancar.AddBinding("<Keyboard>/space"); teclaAvancar.AddBinding("<Keyboard>/enter");
        teclaAvancar.performed += _ => Avancar(); teclaAvancar.Enable();
#endif
    }
    private void OnDisable()
    {
#if ENABLE_INPUT_SYSTEM
        teclaAvancar?.Disable(); teclaAvancar?.Dispose(); teclaAvancar = null;
#endif
    }
    private IEnumerator Start()
    {
        Aplicar(0);
        while (fade.EmTransicao) yield return null;
        Ocupada = false; ComecarTexto();
    }
    private void Update()
    {
        float tempo = Time.unscaledTime;
        // Respiração discreta, sem deslocar a caixa de texto ou o alvo do clique.
        mikaela.rectTransform.anchoredPosition = origemMikaela + Vector2.up * (Mathf.Sin(tempo * 1.4f) * 3);
        memoria.rectTransform.anchoredPosition = origemMemoria + Vector2.up * (Mathf.Sin(tempo * .9f) * 2);
        if (musica != null)
            musica.volume = Mathf.MoveTowards(musica.volume, falas[Indice].preto ? .025f : .12f, Time.unscaledDeltaTime * .12f);
#if !ENABLE_INPUT_SYSTEM
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) Avancar();
#endif
    }
    public void Avancar()
    {
        if (!PodeAvancar) return;
        liberarEntrada = Time.unscaledTime + .16f;
        if (Digitando) { CompletarTexto(); return; }
        if (Indice + 1 < falas.Length) { Ocupada = true; StartCoroutine(TrocarPagina(Indice + 1)); }
        else if (terminarComCarta) { Ocupada = true; StartCoroutine(MostrarConvite()); }
        else { Ocupada = true; avancar.interactable = false; Som(somAceitar); fade.IrParaCena(proximaCena); }
    }
    private void Aplicar(int indice)
    {
        Indice = indice; var fala = falas[indice];
        fundo.enabled = !fala.preto; fundo.sprite = fala.fundo;
        fundo.material = fala.pretoEBranco ? materialMemoria : null;
        mikaela.enabled = !fala.preto && fala.retrato != null; mikaela.sprite = fala.retrato;
        memoria.enabled = fala.lembranca; cliente.enabled = fala.cliente;
        mikaela.color = fala.cliente ? new Color(.75f, .70f, .73f) : Color.white;
        cliente.color = fala.cliente ? new Color(.075f, .06f, .07f) : new Color(.19f, .15f, .18f);
        nome.text = fala.pessoa; texto.text = fala.texto; texto.maxVisibleCharacters = 0;
        contador.text = (indice + 1).ToString("00") + " / " + falas.Length.ToString("00");
        capitulo.text = !string.IsNullOrEmpty(tituloCapitulo) ? tituloCapitulo : terminarComCarta ? (fala.preto ? "Algumas lembranças doem..." : "Um pouquinho da minha história") : "O primeiro pedido • Padaria reaberta";
    }
    private void ComecarTexto()
    {
        nome.SetAllDirty(); nome.ForceMeshUpdate();
        capitulo.SetAllDirty(); capitulo.ForceMeshUpdate();
        if (digitacao != null) StopCoroutine(digitacao);
        digitacao = StartCoroutine(Digitar());
    }
    private IEnumerator Digitar()
    {
        Digitando = true; dica.text = "Clique para mostrar a fala inteira";
        texto.ForceMeshUpdate(); int total = texto.textInfo.characterCount; float visiveis = 0;
        while (texto.maxVisibleCharacters < total)
        {
            int anterior = texto.maxVisibleCharacters;
            visiveis += Time.unscaledDeltaTime * letrasPorSegundo;
            texto.maxVisibleCharacters = Mathf.Min(total, (int)visiveis);
            if (texto.maxVisibleCharacters > anterior && Time.unscaledTime >= proximoSom)
            {
                var caractere = texto.textInfo.characterInfo[texto.maxVisibleCharacters - 1].character;
                if (!char.IsWhiteSpace(caractere) && !char.IsPunctuation(caractere))
                {
                    efeitos.pitch = falas[Indice].cliente ? .84f : (falas[Indice].preto ? .93f : 1.12f);
                    efeitos.PlayOneShot(somLetra, .30f); proximoSom = Time.unscaledTime + .075f;
                }
            }
            yield return null;
        }
        Digitando = false; digitacao = null; AtualizarDica();
    }
    private void CompletarTexto()
    {
        if (digitacao != null) StopCoroutine(digitacao);
        digitacao = null; Digitando = false; texto.maxVisibleCharacters = int.MaxValue; AtualizarDica();
    }
    private void AtualizarDica()
    {
        dica.text = Indice + 1 < falas.Length ? "Clique para continuar  ›" : terminarComCarta ? "Clique para ver a carta  ›" : "Clique para começar a receita  ›";
    }
    private IEnumerator TrocarPagina(int destino)
    {
        Som(somPagina);
        yield return Animar(cortina, 1, .3f);
        if (falas[destino].pausaDramatica)
        {
            Grupo(painelDialogo, 0, false);
            yield return new WaitForSecondsRealtime(1.15f);
        }
        Aplicar(destino); Grupo(painelDialogo, 1, false);
        yield return Animar(cortina, 0, .4f);
        Ocupada = false; liberarEntrada = Time.unscaledTime + .16f; ComecarTexto();
    }
    private IEnumerator MostrarConvite()
    {
        yield return Animar(cortina, 1, .35f);
        Grupo(painelDialogo, 0, false); fundo.enabled = mikaela.enabled = memoria.enabled = cliente.enabled = false;
        capitulo.text = "Uma carta. Um novo começo.";
        Grupo(convite, 1, true); abrirCarta.interactable = true;
        yield return Animar(cortina, 0, .45f);
        Ocupada = false;
    }
    public void AbrirCarta()
    {
        if (Ocupada || fade.EmTransicao || !ConviteVisivel || CartaAberta) return;
        Ocupada = true; abrirCarta.interactable = false; Som(somPapel); StartCoroutine(RevelarCarta());
    }
    private IEnumerator RevelarCarta()
    {
        papel.localScale = Vector3.one * .90f;
        for (float t = 0; t < .45f; t += Time.unscaledDeltaTime)
        {
            float p = Mathf.SmoothStep(0, 1, t / .45f);
            papel.localScale = Vector3.one * Mathf.Lerp(.90f, 1, p); cartaAberta.alpha = p;
            yield return null;
        }
        papel.localScale = Vector3.one; Grupo(cartaAberta, 1, true); aceitar.interactable = true;
        Ocupada = false;
    }
    public void AceitarConvite()
    {
        if (Ocupada || fade.EmTransicao || !CartaAberta || !aceitar.interactable) return;
        Ocupada = true; aceitar.interactable = false; abrirCarta.interactable = false; Som(somAceitar);
        fade.IrParaCena(proximaCena);
    }
    private void Som(AudioClip clip) { efeitos.pitch = 1; if (clip != null) efeitos.PlayOneShot(clip); }
    private static void Grupo(CanvasGroup grupo, float alpha, bool interativo)
    {
        grupo.alpha = alpha; grupo.interactable = interativo; grupo.blocksRaycasts = interativo;
    }
    private static IEnumerator Animar(CanvasGroup grupo, float destino, float duracao)
    {
        float origem = grupo.alpha;
        for (float t = 0; t < duracao; t += Time.unscaledDeltaTime)
        { grupo.alpha = Mathf.Lerp(origem, destino, Mathf.SmoothStep(0, 1, t / duracao)); yield return null; }
        grupo.alpha = destino;
    }
}
