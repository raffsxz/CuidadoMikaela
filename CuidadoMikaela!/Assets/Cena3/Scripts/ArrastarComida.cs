using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Collider2D))]
public class ArrastarComida : MonoBehaviour
{
    public enum TipoIngrediente { Farinha, Acucar, Ovo }
    public TipoIngrediente ingrediente;
    public Tigela tigela;
    public bool Consumido { get; private set; }
    private static ArrastarComida arrastando;
    private Vector3 origem, escala, offset;
    private Collider2D area;
    private SpriteRenderer arte;
    private int ordem;
    private Coroutine retorno;
#if ENABLE_INPUT_SYSTEM
    private InputAction pressionar;
    private void OnEnable()
    {
        pressionar = new InputAction("Arrastar ingrediente", InputActionType.Button, "<Pointer>/press");
        pressionar.started += _ => Iniciar(Ponteiro());
        pressionar.canceled += _ => Soltar(Ponteiro());
        pressionar.Enable();
    }
#endif

    private void Awake()
    {
        origem = transform.position;
        escala = transform.localScale;
        foreach (var collider in GetComponents<Collider2D>())
            if (collider.enabled) { area = collider; break; }
        if (area == null) area = GetComponent<Collider2D>();
        arte = GetComponent<SpriteRenderer>();
        if (arte != null) ordem = arte.sortingOrder;
        var corpo = GetComponent<Rigidbody2D>();
        if (corpo != null)
        {
            corpo.bodyType = RigidbodyType2D.Kinematic;
            corpo.linearVelocity = Vector2.zero;
            corpo.angularVelocity = 0;
            corpo.gravityScale = 0;
        }
    }
    private Vector3 Ponteiro()
    {
        if (Camera.main == null) return transform.position;
#if ENABLE_INPUT_SYSTEM
        Vector3 p = Pointer.current != null ? (Vector3)Pointer.current.position.ReadValue() : Input.mousePosition;
#else
        var p = Input.mousePosition;
#endif
        p.z = transform.position.z - Camera.main.transform.position.z;
        p = Camera.main.ScreenToWorldPoint(p);
        p.z = origem.z;
        return p;
    }
    private void Iniciar(Vector3 p)
    {
        if (Consumido || tigela == null || !tigela.PodeArrastar || area == null) return;
        if (arrastando == null && area.OverlapPoint(p))
        {
            if (retorno != null) StopCoroutine(retorno);
            arrastando = this;
            offset = transform.position - p;
            transform.localScale = escala * 1.06f;
            if (arte != null) arte.sortingOrder = 20;
        }
    }
    private void Update()
    {
        if (Consumido || tigela == null || !tigela.PodeArrastar || Camera.main == null) return;
        var p = Ponteiro();
#if !ENABLE_INPUT_SYSTEM
        if (Input.GetMouseButtonDown(0)) Iniciar(p);
#endif
        if (arrastando != this) return;
        transform.position = p + offset;
#if !ENABLE_INPUT_SYSTEM
        if (Input.GetMouseButtonUp(0)) Soltar(p);
#endif
    }
    private void Soltar(Vector3 p)
    {
        if (arrastando == this)
        {
            transform.position = p + offset;
            arrastando = null;
            transform.localScale = escala;
            if (!tigela.TentarAdicionar(this, p)) VoltarParaOLugar();
        }
    }
    public void Consumir()
    {
        Consumido = true;
        arrastando = null;
        area.enabled = false;
    }
    public void VoltarParaOLugar()
    {
        if (Consumido) return;
        if (arrastando == this) arrastando = null;
        if (retorno != null) StopCoroutine(retorno);
        transform.localScale = escala;
        if (arte != null) arte.sortingOrder = ordem;
        retorno = StartCoroutine(Retornar());
    }
    private IEnumerator Retornar()
    {
        var inicio = transform.position;
        for (float t = 0; t < 0.25f; t += Time.unscaledDeltaTime)
        {
            transform.position = Vector3.Lerp(inicio, origem, Mathf.SmoothStep(0, 1, t / 0.25f));
            yield return null;
        }
        transform.position = origem;
        retorno = null;
    }
    private void OnApplicationFocus(bool foco) { if (!foco && arrastando == this) VoltarParaOLugar(); }
    private void OnDisable()
    {
        if (arrastando == this) arrastando = null;
#if ENABLE_INPUT_SYSTEM
        if (pressionar != null) { pressionar.Disable(); pressionar.Dispose(); pressionar = null; }
#endif
    }
}
