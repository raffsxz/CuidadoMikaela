using UnityEngine;
using UnityEngine.InputSystem;

public class LacaCorte : MonoBehaviour
{
    private Camera cam;
    private Collider2D colisorLamina;
    private TrailRenderer rastroLamina; // NOVO: Guarda o rastro de brilho
    private bool estaCortando = false;

    void Start()
    {
        cam = Camera.main;
        colisorLamina = GetComponent<Collider2D>();
        rastroLamina = GetComponent<TrailRenderer>(); // NOVO: Pega o rastro

        if (colisorLamina != null) colisorLamina.enabled = false;
        if (rastroLamina != null) rastroLamina.emitting = false; // NOVO: Começa apagado
    }

    void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            IniciarCorte();
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            PararCorte();
        }

        if (estaCortando)
        {
            AtualizarPosicao();
        }
    }

    void IniciarCorte()
    {
        estaCortando = true;
        if (colisorLamina != null) colisorLamina.enabled = true;

        // NOVO: Liga o brilho e limpa rastros antigos fantasmas
        if (rastroLamina != null)
        {
            rastroLamina.Clear();
            rastroLamina.emitting = true;
        }

        AtualizarPosicao();
    }

    void PararCorte()
    {
        estaCortando = false;
        if (colisorLamina != null) colisorLamina.enabled = false;
        if (rastroLamina != null) rastroLamina.emitting = false; // NOVO: Desliga o brilho ao soltar o mouse
    }

    void AtualizarPosicao()
    {
        Vector2 posicaoMouseTela = Mouse.current.position.ReadValue();
        Vector3 posicaoMouseMundo = cam.ScreenToWorldPoint(posicaoMouseTela);
        posicaoMouseMundo.z = 0f;
        transform.position = posicaoMouseMundo;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Ingrediente ingrediente = collision.GetComponent<Ingrediente>();
        if (ingrediente != null)
        {
            ingrediente.Cortar();
        }
    }
}