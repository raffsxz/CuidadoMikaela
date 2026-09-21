using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("MENU")]
    public GameObject mainPanel;
    public GameObject creditsPanel;

    [Header("FADE")]
    public CanvasGroup fade;
    public float fadeSpeed = 1.5f;

    private void Start()
    {
        creditsPanel.SetActive(false);

        if (fade != null)
        {
            fade.alpha = 1;
            StartCoroutine(FadeIn());
        }
    }

    public void Jogar(string nomeCena)
    {
        StartCoroutine(CarregarCena(nomeCena));
    }

    public void AbrirCreditos()
    {
        mainPanel.SetActive(false);
        creditsPanel.SetActive(true);
    }

    public void Voltar()
    {
        creditsPanel.SetActive(false);
        mainPanel.SetActive(true);
    }

    public void Sair()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator CarregarCena(string nomeCena)
    {
        yield return StartCoroutine(FadeOut());

        // Carrega de forma assíncrona para evitar travadinhas.
        SceneManager.LoadSceneAsync(nomeCena);
    }

    private IEnumerator FadeIn()
    {
        while (fade.alpha > 0)
        {
            fade.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }

        fade.alpha = 0;
        fade.blocksRaycasts = false;
    }

    private IEnumerator FadeOut()
    {
        fade.blocksRaycasts = true;

        while (fade.alpha < 1)
        {
            fade.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }

        fade.alpha = 1;
    }
}