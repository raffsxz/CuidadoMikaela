using UnityEngine;
using UnityEngine.EventSystems;

public class SlotComida : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private SpriteRenderer icone;      // SpriteRenderer filho que mostra a comida
    [SerializeField] private float tamanhoIcone = 3.5f;  // tamanho da comida dentro do slot (unidades locais do quadrado)
    [SerializeField] private float zoom = 1.15f;
    [SerializeField] private float velocidade = 14f;

    private CozinhaManager manager;
    private Comida comida;
    private Transform t;
    private Vector3 escalaOriginal;
    private Vector3 alvo;
    private bool animando;

    private void Awake()
    {
        t = transform;
        escalaOriginal = t.localScale;
        alvo = escalaOriginal;
    }

    public void Iniciar(CozinhaManager m)
    {
        manager = m;
    }

    public void Definir(Comida c, Sprite sprite)
    {
        comida = c;
        icone.sprite = sprite;
        icone.enabled = sprite != null;
        if (sprite == null) return;

        // normaliza o tamanho e centraliza, independente do tamanho/pivô do sprite
        Bounds b = sprite.bounds;
        float escala = tamanhoIcone / Mathf.Max(b.size.x, b.size.y);
        Transform it = icone.transform;
        it.localScale = new Vector3(escala, escala, 1f);
        it.localPosition = new Vector3(-b.center.x * escala, -b.center.y * escala, it.localPosition.z);
    }

    public void OnPointerEnter(PointerEventData e)
    {
        alvo = escalaOriginal * zoom;
        animando = true;
    }

    public void OnPointerExit(PointerEventData e)
    {
        alvo = escalaOriginal;
        animando = true;
    }

    public void OnPointerClick(PointerEventData e)
    {
        manager.Selecionar(comida);
    }

    private void Update()
    {
        if (!animando) return;

        t.localScale = Vector3.Lerp(t.localScale, alvo, velocidade * Time.unscaledDeltaTime);

        if ((t.localScale - alvo).sqrMagnitude < 0.0001f)
        {
            t.localScale = alvo;
            animando = false;
        }
    }

    private void OnDisable()
    {
        alvo = escalaOriginal;
        animando = false;
        if (t) t.localScale = escalaOriginal;
    }
}