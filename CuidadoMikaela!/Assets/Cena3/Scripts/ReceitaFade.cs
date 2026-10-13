using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class ReceitaFade : MonoBehaviour
{
    public float duracao = 0.65f;
    public bool EmTransicao { get; private set; } = true;
    private CanvasGroup painel;
    private void Awake()
    {
        Time.timeScale = 1;
        painel = GetComponent<CanvasGroup>();
        painel.alpha = 1;
        painel.blocksRaycasts = true;
    }
    private IEnumerator Start()
    {
        yield return Animar(0);
        EmTransicao = false;
        painel.blocksRaycasts = false;
    }
    public void IrParaCena(string cena)
    {
        if (EmTransicao) return;
        if (!Application.CanStreamedLevelBeLoaded(cena))
        {
            Debug.LogError("Cena ausente no Build Profile: " + cena);
            return;
        }
        EmTransicao = true;
        StopAllCoroutines();
        StartCoroutine(Carregar(cena));
    }
    private IEnumerator Carregar(string cena)
    {
        painel.blocksRaycasts = true;
        yield return Animar(1);
        Time.timeScale = 1;
        yield return SceneManager.LoadSceneAsync(cena);
    }
    private IEnumerator Animar(float destino)
    {
        float origem = painel.alpha;
        for (float t = 0; t < duracao; t += Time.unscaledDeltaTime)
        {
            painel.alpha = Mathf.Lerp(origem, destino, Mathf.SmoothStep(0, 1, t / duracao));
            yield return null;
        }
        painel.alpha = destino;
    }
}
