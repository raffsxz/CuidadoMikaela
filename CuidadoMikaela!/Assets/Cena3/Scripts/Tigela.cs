using System.Collections;
using TMPro;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class Tigela : MonoBehaviour
{
    public Sprite spriteTigelaVazia, spriteComFarinha, spriteComAcucar, spriteComOvo;
    public ParticleSystem efeitoPoeiraFarinha;
    public TMP_Text textoEtapas, textoInstrucao, textoProgresso;
    public ReceitaFade fade;
    public Transform colher;
    public SpriteRenderer massaMisturada;
    public string proximaCena = "Cena4";
    [Min(1)] public int voltasParaMisturar = 3;
    public int PassoAtual { get; private set; }
    public float ProgressoMistura => Mathf.Clamp01(Mathf.Abs(anguloAcumulado) / (360f * voltasParaMisturar));
    public bool PodeArrastar => PassoAtual < 3 && !ocupada && (fade == null || !fade.EmTransicao);
    private SpriteRenderer arte;
    private Collider2D area;
    private Vector3 escalaInicial;
    private Vector3 escalaMassaInicial;
    private Vector2 tamanhoInicial;
    private bool ocupada, mexendo, concluida;
    private float ultimoAngulo, anguloAcumulado;
    private Quaternion rotacaoInicial;
    private readonly string[] nomes = { "Farinha", "Açúcar", "Ovo" };
#if ENABLE_INPUT_SYSTEM
    private InputAction movimento, pressionar;
    private void OnEnable()
    {
        movimento = new InputAction("Mover colher", InputActionType.PassThrough, "<Pointer>/position");
        pressionar = new InputAction("Segurar colher", InputActionType.Button, "<Pointer>/press");
        movimento.performed += contexto => ProcessarPonteiro(contexto.ReadValue<Vector2>(), Pointer.current != null && Pointer.current.press.isPressed);
        pressionar.started += _ => ProcessarPonteiro(Pointer.current.position.ReadValue(), true);
        pressionar.canceled += _ => mexendo = false;
        movimento.Enable();
        pressionar.Enable();
    }
    private void OnDisable()
    {
        movimento?.Disable();
        pressionar?.Disable();
        movimento?.Dispose();
        pressionar?.Dispose();
        movimento = pressionar = null;
    }
#endif
    private void Awake()
    {
        arte = GetComponent<SpriteRenderer>();
        area = GetComponent<Collider2D>();
        escalaInicial = transform.localScale;
        tamanhoInicial = arte.sprite.bounds.size;
        rotacaoInicial = transform.rotation;
        if (colher != null) colher.gameObject.SetActive(false);
        if (massaMisturada != null)
        {
            escalaMassaInicial = massaMisturada.transform.lossyScale;
            massaMisturada.color = new Color(1, 1, 1, 0);
        }
    }
    private void Start() { AtualizarCaderno(); }
    public bool TentarAdicionar(ArrastarComida comida, Vector2 ponto)
    {
        if (!PodeArrastar || comida == null || comida.Consumido || !area.OverlapPoint(ponto)) return false;
        if ((int)comida.ingrediente != PassoAtual)
        {
            if (textoInstrucao != null) textoInstrucao.text = "Quase! Primeiro adicione\n" + nomes[PassoAtual].ToLowerInvariant() + ".";
            return false;
        }
        ocupada = true;
        comida.Consumir();
        StartCoroutine(Adicionar(comida));
        return true;
    }
    private IEnumerator Adicionar(ArrastarComida comida)
    {
        Vector3 inicio = comida.transform.position, escala = comida.transform.localScale;
        var renderer = comida.GetComponent<SpriteRenderer>();
        for (float t = 0; t < 0.32f; t += Time.unscaledDeltaTime)
        {
            float p = Mathf.SmoothStep(0, 1, t / 0.32f);
            comida.transform.position = Vector3.Lerp(inicio, transform.position + Vector3.up * 0.4f, p);
            comida.transform.localScale = escala * Mathf.Lerp(1, 0.25f, p);
            if (renderer != null) renderer.color = new Color(1, 1, 1, 1 - p);
            yield return null;
        }
        Sprite[] estados = { spriteComFarinha, spriteComAcucar, spriteComOvo };
        AplicarSprite(estados[PassoAtual]);
        if (PassoAtual == 0 && efeitoPoeiraFarinha != null) efeitoPoeiraFarinha.Play();
        Destroy(comida.gameObject);
        PassoAtual++;
        ocupada = false;
        if (PassoAtual == 3 && colher != null) colher.gameObject.SetActive(true);
        AtualizarCaderno();
    }
    private void AplicarSprite(Sprite sprite)
    {
        if (sprite == null) return;
        arte.sprite = sprite;
        var tamanho = sprite.bounds.size;
        transform.localScale = new Vector3(escalaInicial.x * tamanhoInicial.x / tamanho.x,
            escalaInicial.y * tamanhoInicial.y / tamanho.y, escalaInicial.z);
        if (massaMisturada != null)
        {
            massaMisturada.transform.localScale = new Vector3(escalaMassaInicial.x / transform.lossyScale.x,
                escalaMassaInicial.y / transform.lossyScale.y, 1);
            massaMisturada.transform.position = transform.position + Vector3.up * 0.95f;
        }
    }
    private void Update()
    {
#if !ENABLE_INPUT_SYSTEM
        ProcessarPonteiro(Input.mousePosition, Input.GetMouseButton(0));
#endif
    }
    private void ProcessarPonteiro(Vector2 posicaoTela, bool pressionado)
    {
        if (PassoAtual != 3 || ocupada || concluida || (fade != null && fade.EmTransicao) || Camera.main == null) return;
        Vector3 p = posicaoTela;
        p.z = transform.position.z - Camera.main.transform.position.z;
        Vector2 ponto = Camera.main.ScreenToWorldPoint(p);
        Vector2 direcao = ponto - ((Vector2)transform.position + Vector2.up * 0.95f);
        bool dentro = Mathf.Pow(direcao.x / 2.05f, 2) + Mathf.Pow(direcao.y / 0.85f, 2) <= 1 && direcao.magnitude > 0.22f;
        float angulo = Mathf.Atan2(direcao.y / 0.42f, direcao.x) * Mathf.Rad2Deg;
        if (!pressionado || !dentro) { mexendo = false; return; }
        if (!mexendo) { ultimoAngulo = angulo; mexendo = true; return; }
        float delta = Mathf.DeltaAngle(ultimoAngulo, angulo);
        ultimoAngulo = angulo;
        if (Mathf.Abs(delta) > 120) return;
        RegistrarMovimentoMistura(delta);
        if (concluida) return;
        transform.rotation = rotacaoInicial * Quaternion.Euler(0, 0, Mathf.Sin(angulo * Mathf.Deg2Rad) * 2.5f);
        if (colher != null)
        {
            colher.position = new Vector3(ponto.x, ponto.y, -0.1f);
            colher.rotation = Quaternion.Euler(0, 0, -25 + Mathf.Sin(angulo * Mathf.Deg2Rad) * 18);
        }
    }
    public void RegistrarMovimentoMistura(float delta)
    {
        if (PassoAtual != 3 || concluida || ocupada) return;
        anguloAcumulado += delta;
        if (massaMisturada != null) massaMisturada.color = new Color(1, 1, 1, ProgressoMistura);
        AtualizarCaderno();
        if (ProgressoMistura >= 1)
        {
            concluida = true;
            PassoAtual = 4;
            transform.rotation = rotacaoInicial;
            AtualizarCaderno();
            StartCoroutine(Concluir());
        }
    }
    private IEnumerator Concluir()
    {
        yield return new WaitForSecondsRealtime(1.2f);
        if (fade != null) fade.IrParaCena(proximaCena);
    }
    private void AtualizarCaderno()
    {
        if (textoEtapas != null)
        {
            string texto = "";
            for (int i = 0; i < 4; i++)
            {
                string linha = (i + 1) + ". " + (i < 3 ? nomes[i] : "Misturar");
                if (i < PassoAtual) linha = "<color=#A78998><s>" + linha + "</s></color>";
                else if (i == PassoAtual) linha = "<color=#BD507F>" + linha + "</color>";
                texto += linha + (i < 3 ? "\n\n" : "");
            }
            textoEtapas.text = texto;
        }
        if (textoInstrucao != null) textoInstrucao.text = PassoAtual < 3
            ? "Arraste " + nomes[PassoAtual].ToLowerInvariant() + "\npara o bowl e solte."
            : PassoAtual == 3 ? "Segure no bowl e faça\ncírculos para misturar.\nComplete " + voltasParaMisturar + " voltas!" : "Tudo misturado!\nVamos continuar\nna próxima etapa.";
        if (textoProgresso != null) textoProgresso.text = PassoAtual < 3
            ? PassoAtual + " / 3 ingredientes" : PassoAtual == 3 ? "Misturando\n" + Mathf.RoundToInt(ProgressoMistura * 100) + "%" : "Receita pronta!";
    }
}
