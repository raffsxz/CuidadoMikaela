using UnityEngine;
using UnityEngine.SceneManagement;

public class GerenciadorDeDias : MonoBehaviour
{
    public static GerenciadorDeDias Instancia;

    // Lista ordenada começando por Domingo para bater com a sua Hierarchy!
    // Domingo=0, Segunda=1, Terça=2, Quarta=3, Quinta=4, Sexta=5, Sábado=6
    public enum DiaDaSemana { Domingo, Segunda, Terca, Quarta, Quinta, Sexta, Sabado }

    [Header("Progresso do Calendário")]
    public DiaDaSemana diaAtual = DiaDaSemana.Domingo; // Começa no Domingo!
    public int semanaAtual = 1;

    private void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Chamado para avançar o dia
    public void FinalizarDia()
    {
        if (diaAtual == DiaDaSemana.Sabado)
        {
            diaAtual = DiaDaSemana.Domingo;
            semanaAtual++;
        }
        else
        {
            diaAtual++;
        }

        SceneManager.LoadScene("Cena_Calendario");
    }

    // Leva para a cena de diálogo após o clique no calendário
    public void CarregarCenaDoDia()
    {
        // Envia sempre para a CenaDialogo após a tela do calendário
        SceneManager.LoadScene("CenaDialogo");
    }
}

