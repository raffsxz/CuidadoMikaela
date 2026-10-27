using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CalendarioTela : MonoBehaviour
{
    [Header("Componentes de Interface")]
    public TextMeshProUGUI textoPiscante;

    [Header("Configuração dos Corações (Sprites)")]
    [Tooltip("Arraste os 7 corações na ordem: Domingo(0), Segunda(1), Terça(2)... até Sábado(6)")]
    public SpriteRenderer[] coracoesDosDias;

    [Header("Velocidades")]
    public float velocidadePisqueCoracao = 4.0f;
    public float velocidadePisqueTexto = 2.0f;

    private bool transicaoConcluida = false;

    void Start()
    {
        if (textoPiscante != null)
        {
            textoPiscante.text = "Pressione qualquer tecla para continuar...";
            textoPiscante.enabled = false; // Começa totalmente escondido
        }

        RestaurarTodosOsCoracoes();

        // Inicia a sequência exata de animações
        StartCoroutine(CoreografiaCalendario());
    }

    void Update()
    {
        // SÓ PERMITE PULAR se a transição inteira (incluindo as 2 piscadas da segunda) terminou!
        if (transicaoConcluida && Input.anyKeyDown)
        {
            IniciarProximoDia();
        }
    }

    IEnumerator CoreografiaCalendario()
    {
        yield return new WaitForSeconds(0.2f); // Pequena folga técnica ao iniciar a cena

        // 1. FAZ O DOMINGO (ELEMENT 0) PISCAR 2 VEZES
        if (coracoesDosDias != null && coracoesDosDias.Length > 0 && coracoesDosDias[0] != null)
        {
            SpriteRenderer coracaoDomingo = coracoesDosDias[0];

            for (int i = 0; i < 2; i++)
            {
                yield return StartCoroutine(ExecutarUmaPiscada(coracaoDomingo));
            }

            MudarAlfa(coracaoDomingo, 1f); // Garante que o domingo termine totalmente visível
        }

        yield return new WaitForSeconds(0.5f); // Pausa dramática entre os dias

        // 2. AVANÇA O DIA GLOBALMENTE PARA A SEGUNDA-FEIRA
        if (GerenciadorDeDias.Instancia != null)
        {
            GerenciadorDeDias.Instancia.diaAtual = GerenciadorDeDias.DiaDaSemana.Segunda;
        }

        // 3. FAZ A SEGUNDA-FEIRA (ELEMENT 1) PISCAR AS 2 PRIMEIRAS VEZES OBRIGATÓRIAS
        if (coracoesDosDias != null && coracoesDosDias.Length > 1 && coracoesDosDias[1] != null)
        {
            SpriteRenderer coracaoSegunda = coracoesDosDias[1];

            for (int i = 0; i < 2; i++)
            {
                yield return StartCoroutine(ExecutarUmaPiscada(coracaoSegunda));
            }

            // 4. SÓ AGORA A TRANSIÇÃO TERMINOU! LIBERA O MUNDO E INSTANCIA OS LOOPS INFINITOS
            transicaoConcluida = true;

            // Deixa a Segunda piscando para sempre a partir de agora
            StartCoroutine(CicloPiscarInfinitoCoracao(coracaoSegunda));
        }
        else
        {
            // Proteção de segurança: Se por acaso faltar o objeto da segunda, libera o teclado para o jogo não travar
            transicaoConcluida = true;
        }

        // 5. ATIVA E MOSTRA O TEXTO PISCANTE NA PARTE INFERIOR
        if (textoPiscante != null)
        {
            textoPiscante.enabled = true;
            StartCoroutine(CicloPiscarTexto());
        }
    }

    // Executa exatamente uma piscada de ida e volta (baixa opacidade e retorna)
    IEnumerator ExecutarUmaPiscada(SpriteRenderer alvo)
    {
        float progresso = 1f;
        while (progresso > 0.2f)
        {
            progresso -= Time.deltaTime * velocidadePisqueCoracao;
            MudarAlfa(alvo, progresso);
            yield return null;
        }
        while (progresso < 1f)
        {
            progresso += Time.deltaTime * velocidadePisqueCoracao;
            MudarAlfa(alvo, progresso);
            yield return null;
        }
    }

    // Loop contínuo que mantém a segunda piscando após a liberação do clique
    IEnumerator CicloPiscarInfinitoCoracao(SpriteRenderer alvo)
    {
        while (true)
        {
            yield return StartCoroutine(ExecutarUmaPiscada(alvo));
        }
    }

    IEnumerator CicloPiscarTexto()
    {
        while (true)
        {
            float progresso = 1f;
            while (progresso > 0.1f)
            {
                progresso -= Time.deltaTime * velocidadePisqueTexto;
                Color c = textoPiscante.color; c.a = Mathf.Clamp01(progresso); textoPiscante.color = c;
                yield return null;
            }
            while (progresso < 1f)
            {
                progresso += Time.deltaTime * velocidadePisqueTexto;
                Color c = textoPiscante.color; c.a = Mathf.Clamp01(progresso); textoPiscante.color = c;
                yield return null;
            }
        }
    }

    void MudarAlfa(SpriteRenderer alvo, float valorAlfa)
    {
        if (alvo == null) return;
        Color corAtual = alvo.color;
        corAtual.a = Mathf.Clamp01(valorAlfa);
        alvo.color = corAtual;
    }

    void RestaurarTodosOsCoracoes()
    {
        foreach (var sprite in coracoesDosDias)
        {
            if (sprite != null) MudarAlfa(sprite, 1f);
        }
    }

    void IniciarProximoDia()
    {
        if (GerenciadorDeDias.Instancia != null)
        {
            GerenciadorDeDias.Instancia.CarregarCenaDoDia();
        }
        else
        {
            // Atalho de segurança caso você esteja testando a cena avulsa diretamente
            SceneManager.LoadScene("CenaDialogo");
        }
    }
}

