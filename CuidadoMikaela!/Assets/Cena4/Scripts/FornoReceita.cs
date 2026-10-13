using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class FornoReceita : MonoBehaviour
{
    public enum Etapa { EncherForma, LevarAoForno, Assar, Pronto }
    public ArrastavelForno bowl, forma;
    public Collider2D entradaForno;
    public SpriteRenderer massaBowl, brilhoForno, resultado;
    public SpriteRenderer[] porcoes;
    public Sprite bowlVazio;
    public LineRenderer fioDeMassa;
    public TMP_Text ordem, instrucao, progresso, retorno, tituloQte, legendaBotao;
    public CanvasGroup painelQte, janelaFinal;
    public RectTransform trilho, alvo, bola, botaoTempo;
    public Image[] marcas;
    public Button confirmarTempo, entregar;
    public ReceitaFade fade;
    public AudioSource efeitos;
    public AudioClip somAcerto, somErro, somPronto, somForma;
    public string proximaCena = "Cena5";
    public Etapa EtapaAtual { get; private set; }
    public int Acertos { get; private set; }
    public float PosicaoBola { get; private set; }
    public float CentroAlvo { get; private set; }
    public float LarguraAlvo { get; private set; }
    public float Velocidade { get; private set; }
    public bool Ocupada { get; private set; }
    public bool PodeAcertarTempo => EtapaAtual == Etapa.Assar && !Ocupada && !fade.EmTransicao && Time.unscaledTime >= liberarClique;
    private float trajeto, liberarClique, pulso;
    private Vector3 escalaResultado;
    private readonly float[] centros = { .32f, .72f, .43f, .81f, .24f, .62f, .49f };
    private readonly float[] velocidades = { .43f, .57f, .49f, .69f, .54f, .76f, .64f };
    private readonly string[] etapas = { "1. Massa na forma", "2. Forma no forno", "3. Acertar o tempo", "4. Macarons prontos" };
    private static readonly Color rosaEscuro = new Color(.74f, .31f, .5f);
#if ENABLE_INPUT_SYSTEM
    private InputAction teclaTempo;
#endif
    private void Awake()
    {
        painelQte.alpha = 0; painelQte.interactable = painelQte.blocksRaycasts = false;
        janelaFinal.alpha = 0; janelaFinal.interactable = janelaFinal.blocksRaycasts = false;
        resultado.gameObject.SetActive(false);
        escalaResultado = resultado.transform.localScale;
        brilhoForno.color = new Color(1, .69f, .37f, 0);
        fioDeMassa.enabled = false;
        foreach (var porcao in porcoes) porcao.color = new Color(1, 1, 1, 0);
        confirmarTempo.onClick.AddListener(TentarAcertar);
        entregar.onClick.AddListener(Entregar);
    }
    private void OnEnable()
    {
#if ENABLE_INPUT_SYSTEM
        teclaTempo = new InputAction("Acertar tempo", InputActionType.Button, "<Keyboard>/space");
        teclaTempo.performed += _ => TentarAcertar();
        teclaTempo.Enable();
#endif
    }
    private void Start() { AtualizarCaderno(); }
    public bool PodeArrastar(ArrastavelForno.Utensilio tipo)
    {
        if (Ocupada || fade.EmTransicao) return false;
        return (EtapaAtual == Etapa.EncherForma && tipo == ArrastavelForno.Utensilio.Bowl)
            || (EtapaAtual == Etapa.LevarAoForno && tipo == ArrastavelForno.Utensilio.Forma);
    }
    public bool TentarSoltar(ArrastavelForno item, Vector2 ponto)
    {
        if (item == null || item.Entregue || !PodeArrastar(item.utensilio)) return false;
        if (EtapaAtual == Etapa.EncherForma)
        {
            if (item != bowl || !forma.GetComponent<Collider2D>().OverlapPoint(ponto)) return false;
            Ocupada = true; item.Aceitar(); StartCoroutine(Despejar()); return true;
        }
        if (item != forma || !entradaForno.OverlapPoint(ponto)) return false;
        Ocupada = true; item.Aceitar(); StartCoroutine(ColocarNoForno()); return true;
    }
    private IEnumerator Despejar()
    {
        Tocar(somForma);
        var inicio = bowl.transform.position;
        var dimensoes = bowl.GetComponent<SpriteRenderer>().bounds.size;
        var destino = forma.transform.position + new Vector3(0, 1.45f, 0);
        var rotacao = bowl.transform.rotation;
        for (float t = 0; t < .75f; t += Time.unscaledDeltaTime)
        {
            float p = Mathf.SmoothStep(0, 1, t / .75f);
            bowl.transform.position = Vector3.Lerp(inicio, destino, p);
            bowl.transform.rotation = rotacao * Quaternion.Euler(0, 0, -28 * Mathf.Sin(p * Mathf.PI * .7f));
            massaBowl.color = new Color(1, 1, 1, 1 - p);
            fioDeMassa.enabled = p > .22f && p < .94f;
            fioDeMassa.SetPosition(0, bowl.transform.position + new Vector3(.7f, .5f, 0));
            fioDeMassa.SetPosition(1, forma.transform.position + Vector3.up * .2f);
            for (int i = 0; i < porcoes.Length; i++)
                porcoes[i].color = new Color(1, 1, 1, Mathf.Clamp01(p * 2 - i * .12f));
            yield return null;
        }
        foreach (var porcao in porcoes) porcao.color = Color.white;
        fioDeMassa.enabled = false;
        var arteBowl = bowl.GetComponent<SpriteRenderer>();
        arteBowl.sprite = bowlVazio;
        bowl.transform.rotation = rotacao;
        bowl.transform.localScale = new Vector3(dimensoes.x / bowlVazio.bounds.size.x, dimensoes.y / bowlVazio.bounds.size.y, 1);
        inicio = bowl.transform.position;
        destino = new Vector3(-6.6f, 2, 0);
        for (float t = 0; t < .3f; t += Time.unscaledDeltaTime)
        {
            bowl.transform.position = Vector3.Lerp(inicio, destino, Mathf.SmoothStep(0, 1, t / .3f));
            yield return null;
        }
        bowl.transform.position = destino;
        arteBowl.sortingOrder = 3;
        EtapaAtual = Etapa.LevarAoForno; Ocupada = false;
        AtualizarCaderno();
    }
    private IEnumerator ColocarNoForno()
    {
        Tocar(somForma);
        var inicio = forma.transform.position;
        var escala = forma.transform.localScale;
        var destino = entradaForno.bounds.center;
        var arte = forma.GetComponent<SpriteRenderer>();
        for (float t = 0; t < .65f; t += Time.unscaledDeltaTime)
        {
            float p = Mathf.SmoothStep(0, 1, t / .65f);
            forma.transform.position = Vector3.Lerp(inicio, destino, p);
            forma.transform.localScale = escala * Mathf.Lerp(1, .58f, p);
            arte.color = new Color(1, 1, 1, 1 - p * .7f);
            foreach (var porcao in porcoes) porcao.color = new Color(1, 1, 1, 1 - p);
            brilhoForno.color = new Color(1, .69f, .37f, p * .22f);
            yield return null;
        }
        arte.color = new Color(1, 1, 1, .3f);
        EtapaAtual = Etapa.Assar; Ocupada = false;
        painelQte.alpha = 1; painelQte.interactable = painelQte.blocksRaycasts = true;
        PrepararRodada(); AtualizarCaderno();
    }
    private void PrepararRodada()
    {
        CentroAlvo = centros[Acertos]; Velocidade = velocidades[Acertos];
        LarguraAlvo = Mathf.Lerp(.21f, .14f, Acertos / 6f);
        trajeto = Acertos % 2 == 0 ? 0 : 1;
        PosicaoBola = Mathf.PingPong(trajeto, 1);
        liberarClique = Time.unscaledTime + .4f;
        confirmarTempo.interactable = false;
        alvo.sizeDelta = new Vector2(trilho.rect.width * LarguraAlvo, 48);
        alvo.anchoredPosition = new Vector2((CentroAlvo - .5f) * trilho.rect.width, 0);
        botaoTempo.anchoredPosition = new Vector2(new[] { -220f, 150f, -65f, 235f, -180f, 75f, 0f }[Acertos], -100);
        legendaBotao.text = "ACERTAR O TEMPO";
        tituloQte.text = "No ponto certo!  " + Acertos + " / 7";
        AtualizarBola();
    }
    private void Update()
    {
        if (EtapaAtual != Etapa.Assar || Ocupada || fade.EmTransicao) return;
        // PingPong preserva os extremos mesmo em frames longos. O tempo não depende de timeScale.
        if (Time.unscaledTime >= liberarClique) trajeto += Time.unscaledDeltaTime * Velocidade;
        confirmarTempo.interactable = PodeAcertarTempo;
        PosicaoBola = Mathf.PingPong(trajeto, 1);
        AtualizarBola();
        pulso += Time.unscaledDeltaTime * 2;
        brilhoForno.color = new Color(1, .69f, .37f, .18f + Mathf.Sin(pulso) * .04f);
#if !ENABLE_INPUT_SYSTEM
        if (Input.GetKeyDown(KeyCode.Space)) TentarAcertar();
#endif
    }
    private void AtualizarBola() { bola.anchoredPosition = new Vector2((PosicaoBola - .5f) * (trilho.rect.width - bola.rect.width), 0); }
    public void TentarAcertar()
    {
        if (!PodeAcertarTempo) return;
        float x = bola.anchoredPosition.x;
        bool acertou = Mathf.Abs(x - alvo.anchoredPosition.x) <= alvo.rect.width * .5f;
        if (!acertou)
        {
            retorno.text = "Quase! Espere a bolinha chegar ao verde.";
            retorno.color = new Color(.62f, .36f, .32f);
            Tocar(somErro); liberarClique = Time.unscaledTime + .22f;
            return;
        }
        Acertos++;
        marcas[Acertos - 1].color = new Color(.47f, .71f, .49f);
        retorno.text = "Perfeito! Mais um passo no ponto certo.";
        retorno.color = new Color(.31f, .52f, .34f);
        Tocar(somAcerto);
        if (Acertos == 7)
        {
            EtapaAtual = Etapa.Pronto; Ocupada = true;
            painelQte.interactable = painelQte.blocksRaycasts = false;
            confirmarTempo.interactable = false;
            tituloQte.text = "No ponto certo!  7 / 7";
            AtualizarCaderno(); StartCoroutine(Finalizar());
        }
        else { PrepararRodada(); AtualizarCaderno(); }
    }
    private IEnumerator Finalizar()
    {
        yield return new WaitForSecondsRealtime(.55f);
        resultado.gameObject.SetActive(true);
        forma.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
        Tocar(somPronto);
        for (float t = 0; t < .55f; t += Time.unscaledDeltaTime)
        {
            float p = Mathf.SmoothStep(0, 1, t / .55f);
            resultado.transform.localScale = escalaResultado * Mathf.Lerp(.65f, 1, p);
            resultado.color = new Color(1, 1, 1, p);
            painelQte.alpha = 1 - p;
            brilhoForno.color = new Color(1, .69f, .37f, .18f * (1 - p));
            yield return null;
        }
        resultado.transform.localScale = escalaResultado; resultado.color = Color.white;
        painelQte.alpha = 0;
        yield return new WaitForSecondsRealtime(.8f);
        for (float t = 0; t < .4f; t += Time.unscaledDeltaTime)
        {
            janelaFinal.alpha = Mathf.SmoothStep(0, 1, t / .4f);
            yield return null;
        }
        janelaFinal.alpha = 1; janelaFinal.interactable = janelaFinal.blocksRaycasts = true;
        Ocupada = false;
    }
    public void Entregar()
    {
        if (EtapaAtual != Etapa.Pronto || Ocupada || janelaFinal.alpha < 1 || fade.EmTransicao) return;
        entregar.interactable = false;
        Tocar(somForma); fade.IrParaCena(proximaCena);
    }
    private void AtualizarCaderno()
    {
        string texto = "";
        for (int i = 0; i < etapas.Length; i++)
        {
            string linha = i < (int)EtapaAtual ? "<color=#B98C9D><s>" + etapas[i] + "</s></color>" :
                i == (int)EtapaAtual ? "<color=#BD5080>" + etapas[i] + "</color>" : "<color=#FF92B4>" + etapas[i] + "</color>";
            texto += (i == 0 ? "" : "\n\n") + linha;
        }
        ordem.text = texto;
        instrucao.text = EtapaAtual == Etapa.EncherForma ? "Arraste o bowl\npara a forma\ne solte a massa." :
            EtapaAtual == Etapa.LevarAoForno ? "Agora leve a forma\ncheia até a porta\ndo forno." :
            EtapaAtual == Etapa.Assar ? "Clique no botão\nmarrom quando a\nbolinha estiver\nna faixa verde." : "Macarons no ponto!\nVamos preparar\na entrega?";
        progresso.text = EtapaAtual == Etapa.Assar ? Acertos + " / 7 acertos" : EtapaAtual == Etapa.Pronto ? "Receita pronta!" : EtapaAtual == Etapa.EncherForma ? "Primeiro, a forma" : "Hora de assar";
        progresso.color = rosaEscuro;
    }
    private void Tocar(AudioClip clip) { if (clip != null && efeitos != null) efeitos.PlayOneShot(clip, .55f); }
    private void OnDisable()
    {
#if ENABLE_INPUT_SYSTEM
        teclaTempo?.Disable(); teclaTempo?.Dispose(); teclaTempo = null;
#endif
    }
}
