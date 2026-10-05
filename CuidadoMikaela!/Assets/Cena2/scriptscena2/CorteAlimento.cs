using UnityEngine;

public class CorteAlimento : MonoBehaviour
{
    [Header("Configurações de Áudio")]
    public AudioSource audioSource;
    public AudioClip somDeCorte;

    // Exemplo de variação de som (opcional, deixa o jogo mais dinâmico)
    [Range(0.8f, 1.2f)]
    public float pitchMinimo = 0.9f;
    [Range(0.8f, 1.2f)]
    public float pitchMaximo = 1.1f;

    // Método chamado quando ocorre o corte
    public void Cortar()
    {
        // 1. (Opcional) Altera levemente a velocidade/tom do som para não ficar repetitivo
        audioSource.pitch = Random.Range(pitchMinimo, pitchMaximo);

        // 2. Toca o som de corte sem interromper outros sons em execução
        audioSource.PlayOneShot(somDeCorte);

        // Insira aqui a sua lógica existente (ex: dividir o prefab, somar pontos, etc.)
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Exemplo: Se o objeto que colidiu for o alimento ou a lâmina
        if (collision.CompareTag("Alimento"))
        {
            Cortar();
        }
    }
}