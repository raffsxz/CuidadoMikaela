using UnityEngine;

public class EfeitoZoom : MonoBehaviour
{
    private Vector3 escalaOriginal;
    private Vector3 escalaAlvo;
    public float fatorZoom = 1.15f; // Tamanho com zoom (15% maior)
    public float velocidadeAnimacao = 15f; // Quão rápido é o zoom

    void Start()
    {
        escalaOriginal = transform.localScale;
        escalaAlvo = escalaOriginal;
    }

    void Update()
    {
        // Faz a transição suave do tamanho atual para o tamanho alvo
        transform.localScale = Vector3.Lerp(transform.localScale, escalaAlvo, Time.deltaTime * velocidadeAnimacao);
    }

    private void OnMouseEnter()
    {
        // Define o alvo como a escala maior
        escalaAlvo = escalaOriginal * fatorZoom;
    }

    private void OnMouseExit()
    {
        // Retorna o alvo para a escala normal
        escalaAlvo = escalaOriginal;
    }
}