using System.Collections;
using UnityEngine;
using TMPro;

public class TextoPiscanteSuave : MonoBehaviour
{
    private TextMeshProUGUI textoComponente;

    [Header("Configurações do Efeito")]
    [Tooltip("Velocidade do efeito. Números menores deixam mais lento.")]
    public float velocidadePisque = 2.0f;

    void Start()
    {
        textoComponente = GetComponent<TextMeshProUGUI>();
        textoComponente.text = "Pressione qualquer tecla para continuar...";

        // Garante que o texto comece visível
        textoComponente.enabled = true;

        StartCoroutine(CicloPiscarSuave());
    }

    IEnumerator CicloPiscarSuave()
    {
        while (true)
        {
            // Transição para SUMIR (Fade Out)
            float progresso = 1f;
            while (progresso > 0.1f) // Não apaga 100% para não sumir totalmente da vista
            {
                progresso -= Time.deltaTime * velocidadePisque;
                DefinirOpacidade(progresso);
                yield return null;
            }

            // Transição para APARECER (Fade In)
            while (progresso < 1f)
            {
                progresso += Time.deltaTime * velocidadePisque;
                DefinirOpacidade(progresso);
                yield return null;
            }
        }
    }

    // Função auxiliar para mudar apenas a transparência das letras
    void DefinirOpacidade(float valorAlfa)
    {
        Color corAtual = textoComponente.color;
        corAtual.a = Mathf.Clamp01(valorAlfa);
        textoComponente.color = corAtual;
    }
}