
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [Header("Configuração da Cena")]
    [SerializeField] private string sceneName;
    [SerializeField] private int sceneIndex = -1;

    [Header("Fade")]
    [Tooltip("CanvasGroup do painel preto que cobre a tela.")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;

    [Tooltip("Duração do fade em segundos.")]
    [Min(0f)]
    [SerializeField] private float fadeDuration = 0.5f;

    [Tooltip("Faz fade in automaticamente ao iniciar a cena.")]
    [SerializeField] private bool fadeInOnStart = true;

    [Tooltip("Começa com a tela preta antes do fade in.")]
    [SerializeField] private bool startBlack = true;

    [Header("Eventos")]
    public UnityEvent onBeforeSceneChange;
    public UnityEvent onAfterSceneChange;

    [Header("Configurações")]
    [SerializeField] private bool preventMultipleCalls = true;
    [SerializeField] private bool showDebugLogs = true;

    private bool isChangingScene;
    private Coroutine fadeCoroutine;

    private static UnityEvent pendingAfterSceneChange;
    private static bool sceneLoadedListenerRegistered;

    public string SceneName => sceneName;
    public bool IsChangingScene => isChangingScene;

    private void Awake()
    {
        if (fadeCanvasGroup == null)
        {
            Debug.LogWarning(
                "[SceneChanger] Nenhum CanvasGroup foi atribuído. " +
                "As trocas acontecerão sem fade.",
                this
            );

            return;
        }

        fadeCanvasGroup.alpha = startBlack ? 1f : 0f;
        fadeCanvasGroup.blocksRaycasts = startBlack;
        fadeCanvasGroup.interactable = false;
    }

    private void Start()
    {
        if (fadeInOnStart && fadeCanvasGroup != null)
        {
            fadeCoroutine = StartCoroutine(FadeIn());
        }
    }

    // Troca para a cena configurada no Inspector.
    public void ChangeScene()
    {
        if (!CanChangeScene())
            return;

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError(
                "[SceneChanger] Defina o nome da cena no Inspector.",
                this
            );
            return;
        }

        string targetPath = FindScenePath(sceneName);

        if (string.IsNullOrEmpty(targetPath))
        {
            Debug.LogError(
                $"[SceneChanger] Cena '{sceneName}' não encontrada " +
                "nas cenas incluídas no Build Profile.",
                this
            );
            return;
        }

        BeginTransition(() => SceneManager.LoadSceneAsync(targetPath));
    }

    // Troca usando o índice da cena configurado no Inspector.
    public void ChangeSceneByIndex()
    {
        if (!CanChangeScene())
            return;

        if (sceneIndex < 0 ||
            sceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError(
                $"[SceneChanger] Índice inválido: {sceneIndex}.",
                this
            );
            return;
        }

        BeginTransition(() => SceneManager.LoadSceneAsync(sceneIndex));
    }

    // Troca para uma cena usando seu nome recebido por UnityEvent.
    public void ChangeScene(string targetSceneName)
    {
        if (!CanChangeScene())
            return;

        if (string.IsNullOrWhiteSpace(targetSceneName))
            return;

        string targetPath = FindScenePath(targetSceneName);

        if (string.IsNullOrEmpty(targetPath))
        {
            Debug.LogError(
                $"[SceneChanger] Cena '{targetSceneName}' não encontrada.",
                this
            );
            return;
        }

        BeginTransition(() => SceneManager.LoadSceneAsync(targetPath));
    }

    // Troca para uma cena usando seu índice recebido por UnityEvent.
    public void ChangeScene(int targetSceneIndex)
    {
        if (!CanChangeScene())
            return;

        if (targetSceneIndex < 0 ||
            targetSceneIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError(
                $"[SceneChanger] Índice inválido: {targetSceneIndex}.",
                this
            );
            return;
        }

        BeginTransition(
            () => SceneManager.LoadSceneAsync(targetSceneIndex)
        );
    }

    // Reinicia a cena atual.
    public void ReloadCurrentScene()
    {
        if (!CanChangeScene())
            return;

        string currentScenePath = SceneManager.GetActiveScene().path;

        if (string.IsNullOrEmpty(currentScenePath))
            return;

        BeginTransition(
            () => SceneManager.LoadSceneAsync(currentScenePath)
        );
    }

    private bool CanChangeScene()
    {
        if (preventMultipleCalls && isChangingScene)
            return false;

        isChangingScene = true;
        return true;
    }

    private void BeginTransition(
        System.Func<AsyncOperation> loadOperation)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        onBeforeSceneChange?.Invoke();

        // Guarda o evento para executá-lo depois do carregamento,
        // mesmo que este componente seja destruído com a cena antiga.
        pendingAfterSceneChange = onAfterSceneChange;

        if (!sceneLoadedListenerRegistered)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            sceneLoadedListenerRegistered = true;
        }

        if (fadeCanvasGroup != null)
        {
            fadeCoroutine = StartCoroutine(
                FadeOutAndLoad(loadOperation)
            );
        }
        else
        {
            LoadScene(loadOperation);
        }
    }

    private IEnumerator FadeIn()
    {
        fadeCanvasGroup.blocksRaycasts = true;

        yield return Fade(1f, 0f);

        fadeCanvasGroup.blocksRaycasts = false;
        fadeCoroutine = null;
    }

    private IEnumerator FadeOutAndLoad(
        System.Func<AsyncOperation> loadOperation)
    {
        fadeCanvasGroup.blocksRaycasts = true;

        yield return Fade(fadeCanvasGroup.alpha, 1f);

        LoadScene(loadOperation);
        fadeCoroutine = null;
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeDuration <= 0f)
        {
            fadeCanvasGroup.alpha = to;
            yield break;
        }

        float elapsed = 0f;
        fadeCanvasGroup.alpha = from;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / fadeDuration);

            // Suavização da transição.
            progress = progress * progress * (3f - 2f * progress);

            fadeCanvasGroup.alpha = Mathf.Lerp(from, to, progress);

            yield return null;
        }

        fadeCanvasGroup.alpha = to;
    }

    private void LoadScene(
        System.Func<AsyncOperation> loadOperation)
    {
        try
        {
            AsyncOperation operation = loadOperation();

            if (operation == null)
            {
                Debug.LogError(
                    "[SceneChanger] Falha ao iniciar o carregamento.",
                    this
                );

                pendingAfterSceneChange = null;
                isChangingScene = false;
            }
            else if (showDebugLogs)
            {
                Debug.Log(
                    "[SceneChanger] Carregamento da cena iniciado.",
                    this
                );
            }
        }
        catch (System.Exception exception)
        {
            pendingAfterSceneChange = null;
            isChangingScene = false;
            Debug.LogException(exception, this);
        }
    }

    private static string FindScenePath(string targetSceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string fileName = Path.GetFileNameWithoutExtension(path);

            if (fileName == targetSceneName)
                return path;
        }

        return string.Empty;
    }

    private static void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode)
    {
        UnityEvent callback = pendingAfterSceneChange;
        pendingAfterSceneChange = null;

        if (callback != null)
            callback.Invoke();

        if (sceneLoadedListenerRegistered)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            sceneLoadedListenerRegistered = false;
        }
    }

    private void OnDestroy()
    {
        // Não remova o listener estático aqui: a cena antiga
        // pode destruir este componente durante o carregamento.
    }
}
