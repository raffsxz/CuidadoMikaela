using UnityEngine;
using TMPro;

public class GerenciadorMissoes : MonoBehaviour
{
    public static GerenciadorMissoes instancia;

    [Header("Missão 1: Farinhas")]
    public string nomeFarinha = "Farinha";
    public int metaFarinha = 5;
    public TextMeshProUGUI TextoFarinha;
    private int atualFarinha = 0;
    private bool feitaFarinha = false;

    [Header("Missão 2: Ovos")]
    public string nomeOvo = "Ovo";
    public int metaOvo = 5;
    public TextMeshProUGUI TextoOvo;
    private int atualOvo = 0;
    private bool feitaOvo = false;

    [Header("Missão 3: Açúcar")]
    public string nomeAcucar = "Acucar";
    public int metaAcucar = 3;
    public TextMeshProUGUI TextoAcucar;
    private int atualAcucar = 0;
    private bool feitaAcucar = false;

    void Awake()
    {
        // Cria a conexão para os outros scripts conversarem com o caderno
        if (instancia == null) instancia = this;
        else Destroy(gameObject);
    }

    public void RegistrarCorte(string nomeDoIngrediente)
    {
        // 1. Verifica se cortou Farinha
        if (!feitaFarinha && nomeDoIngrediente.Contains(nomeFarinha))
        {
            atualFarinha++;
            if (TextoFarinha != null) TextoFarinha.text = $"- {atualFarinha}/5 farinhas";

            if (atualFarinha >= metaFarinha)
            {
                RiscarTexto(TextoFarinha, $"- {metaFarinha}/5 farinhas");
                feitaFarinha = true;
            }
            return;
        }

        // 2. Verifica se cortou Ovo
        if (!feitaOvo && nomeDoIngrediente.Contains(nomeOvo))
        {
            atualOvo++;
            if (TextoOvo != null) TextoOvo.text = $"- {atualOvo}/5 ovos";

            if (atualOvo >= metaOvo)
            {
                RiscarTexto(TextoOvo, $"- {metaOvo}/5 ovos");
                feitaOvo = true;
            }
            return;
        }

        // 3. Verifica se cortou Açúcar
        if (!feitaAcucar && nomeDoIngrediente.Contains(nomeAcucar))
        {
            atualAcucar++;
            if (TextoAcucar != null) TextoAcucar.text = $"- {atualAcucar}/3 Açúcar";

            if (atualAcucar >= metaAcucar)
            {
                RiscarTexto(TextoAcucar, $"- {metaAcucar}/3 Açúcar");
                feitaAcucar = true;
            }
            return;
        }
    }

    void RiscarTexto(TextMeshProUGUI componenteTexto, string textoOriginal)
    {
        if (componenteTexto != null)
        {
            // Aplica a linha riscada e muda a cor para cinza escuro
            componenteTexto.text = $"<s>{textoOriginal}</s>";
            componenteTexto.color = new Color(0.4f, 0.4f, 0.4f);
        }
    }
}