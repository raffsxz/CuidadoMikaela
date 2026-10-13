using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class ArrastavelForno : MonoBehaviour
{
    public enum Utensilio { Bowl, Forma }
    public Utensilio utensilio;
    public FornoReceita receita;
    public bool Entregue { get; private set; }
    private static ArrastavelForno ativo;
    private Vector3 origem, escala, offset;
    private SpriteRenderer arte;
    private Collider2D area;
    private int ordem;
    private Coroutine retorno;
#if ENABLE_INPUT_SYSTEM
    private InputAction pressionar, mover;
#endif
    private void Awake()
    {
        origem = transform.position;
        escala = transform.localScale;
        arte = GetComponent<SpriteRenderer>();
        area = GetComponent<Collider2D>();
        ordem = arte.sortingOrder;
    }
    private void OnEnable()
    {
#if ENABLE_INPUT_SYSTEM
        pressionar = new InputAction("Pegar utensílio", InputActionType.Button, "<Pointer>/press");
        mover = new InputAction("Arrastar utensílio", InputActionType.PassThrough, "<Pointer>/position");
        pressionar.started += _ => Pegar(Ponteiro());
        pressionar.canceled += _ => Soltar(Ponteiro());
        mover.performed += _ => Mover(Ponteiro());
        pressionar.Enable();
        mover.Enable();
#endif
    }
    private Vector3 Ponteiro()
    {
        if (Camera.main == null) return transform.position;
#if ENABLE_INPUT_SYSTEM
        Vector3 p = Pointer.current != null ? (Vector3)Pointer.current.position.ReadValue() : Vector3.zero;
#else
        Vector3 p = Input.mousePosition;
#endif
        p.z = origem.z - Camera.main.transform.position.z;
        p = Camera.main.ScreenToWorldPoint(p);
        p.z = origem.z;
        return p;
    }
    private void Pegar(Vector3 p)
    {
        if (Entregue || ativo != null || receita == null || !receita.PodeArrastar(utensilio) || !area.OverlapPoint(p)) return;
        if (retorno != null) StopCoroutine(retorno);
        ativo = this;
        offset = transform.position - p;
        transform.localScale = escala * 1.04f;
        arte.sortingOrder = 20;
    }
    private void Mover(Vector3 p) { if (ativo == this) transform.position = p + offset; }
    private void Soltar(Vector3 p)
    {
        if (ativo != this) return;
        Mover(p);
        ativo = null;
        transform.localScale = escala;
        if (!receita.TentarSoltar(this, p)) Retornar();
    }
    public void Aceitar()
    {
        Entregue = true;
        if (ativo == this) ativo = null;
        area.enabled = false;
    }
    public void Retornar()
    {
        if (Entregue) return;
        if (ativo == this) ativo = null;
        if (retorno != null) StopCoroutine(retorno);
        transform.localScale = escala;
        arte.sortingOrder = ordem;
        retorno = StartCoroutine(Voltar());
    }
    private IEnumerator Voltar()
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
    private void Update()
    {
#if !ENABLE_INPUT_SYSTEM
        var p = Ponteiro();
        if (Input.GetMouseButtonDown(0)) Pegar(p);
        if (Input.GetMouseButton(0)) Mover(p);
        if (Input.GetMouseButtonUp(0)) Soltar(p);
#else
        if (ativo == this) Mover(Ponteiro());
#endif
    }
    private void OnApplicationFocus(bool foco) { if (!foco && ativo == this) Retornar(); }
    private void OnDisable()
    {
        if (ativo == this) ativo = null;
#if ENABLE_INPUT_SYSTEM
        pressionar?.Disable(); mover?.Disable();
        pressionar?.Dispose(); mover?.Dispose();
        pressionar = mover = null;
#endif
    }
}
