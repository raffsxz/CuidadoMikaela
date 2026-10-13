using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif

[InitializeOnLoad]
public static class Cena3SmokeCheck
{
    private static int passo;
    private static double aguardar, inicio;
    private static Tigela bowl;
    private static Vector2 tamanho;
    static Cena3SmokeCheck() { EditorApplication.update += Atualizar; }
    [MenuItem("Mikaela/Testar Cena3")]
    public static void Testar()
    {
        if (EditorApplication.isPlaying) return;
        EditorSceneManager.OpenScene("Assets/Scenes/Cena3.unity");
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        SessionState.SetBool("Cena3Smoke", true);
        passo = 0;
        inicio = 0;
        EditorApplication.isPlaying = true;
    }
    private static void Verificar(bool ok, string mensagem)
    {
        if (!ok) throw new Exception(mensagem);
        File.AppendAllText("QA/resultado.txt", "PASS: " + mensagem + "\n");
    }
    private static void Atualizar()
    {
        if (!SessionState.GetBool("Cena3Smoke", false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        try
        {
            double agora = EditorApplication.timeSinceStartup;
            if (inicio == 0) { inicio = agora; aguardar = agora + 1.5; Time.timeScale = 0; File.WriteAllText("QA/resultado.txt", "Validação em Play Mode\n"); }
            if (agora - inicio > 30) throw new Exception("Timeout no fluxo da receita");
            if (agora < aguardar) return;
            if (passo == 0)
            {
                bowl = UnityEngine.Object.FindFirstObjectByType<Tigela>();
                Verificar(bowl != null && bowl.PodeArrastar, "Fade inicial libera a interação");
                Verificar(bowl.textoInstrucao.text.Contains("farinha"), "Instrução inicial no caderno");
                tamanho = bowl.GetComponent<SpriteRenderer>().bounds.size;
                File.WriteAllText("QA/bounds.txt", string.Join("\n", UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Select(s => s.name + " pos=" + s.transform.position + " bounds=" + s.bounds)));
                Capturar("QA/Cena3-inicio.png");
                bowl.RegistrarMovimentoMistura(1080);
                Verificar(bowl.ProgressoMistura == 0, "Mistura bloqueada antes dos ingredientes");
                var farinha = Comida(0);
                Verificar(!bowl.TentarAdicionar(farinha, new Vector2(50, 50)), "Soltura fora do bowl não avança");
                Verificar(!bowl.TentarAdicionar(Comida(1), Ponto()), "Açúcar fora da ordem não avança");
                Time.timeScale = 0;
#if ENABLE_INPUT_SYSTEM
                MouseNoMundo(farinha.transform.position, false);
                MouseNoMundo(farinha.transform.position, true);
                MouseNoMundo(Ponto(), true);
                MouseNoMundo(Ponto(), false);
                Verificar(farinha.Consumido, "Arraste de farinha processa eventos de pressionar, mover e soltar");
#else
                Verificar(bowl.TentarAdicionar(farinha, Ponto()), "Farinha aceita no bowl");
#endif
                Verificar(!bowl.TentarAdicionar(farinha, Ponto()), "Ingrediente não pode ser adicionado duas vezes");
                passo = 1; aguardar = agora + 0.6;
            }
            else if (passo == 1)
            {
                Verificar(bowl.PassoAtual == 1, "Animação da farinha termina mesmo com timeScale zero");
                Verificar(Vector2.Distance(tamanho, bowl.GetComponent<SpriteRenderer>().bounds.size) < 0.01f, "Bowl mantém tamanho ao trocar sprite");
                Verificar(bowl.textoInstrucao.text.Contains("açúcar"), "Caderno avança para açúcar");
                Verificar(!bowl.TentarAdicionar(Comida(2), Ponto()), "Ovo fora da ordem não avança");
                Verificar(bowl.TentarAdicionar(Comida(1), Ponto()), "Açúcar aceito");
                passo = 2; aguardar = agora + 0.6;
            }
            else if (passo == 2)
            {
                Verificar(bowl.PassoAtual == 2, "Caderno avança para ovo");
                Verificar(bowl.TentarAdicionar(Comida(2), Ponto()), "Ovo aceito");
                passo = 3; aguardar = agora + 0.6;
            }
            else if (passo == 3)
            {
                Verificar(bowl.PassoAtual == 3 && bowl.colher.gameObject.activeSelf, "Mistura e colher liberadas após os ingredientes");
                Capturar("QA/Cena3-mistura.png");
                bowl.RegistrarMovimentoMistura(60);
                bowl.RegistrarMovimentoMistura(-60);
                Verificar(bowl.ProgressoMistura == 0, "Oscilar sem girar não completa a mistura");
#if ENABLE_INPUT_SYSTEM
                Vector2 centro = (Vector2)bowl.transform.position + Vector2.up * 0.95f;
                MouseNoMundo(centro + Vector2.right * 1.4f, true);
                for (int i = 1; i <= 55; i++)
                {
                    float angulo = i * 20 * Mathf.Deg2Rad;
                    MouseNoMundo(centro + new Vector2(Mathf.Cos(angulo) * 1.4f, Mathf.Sin(angulo) * 0.55f), true);
                }
                MouseNoMundo(centro + Vector2.right * 1.4f, false);
#else
                for (int i = 0; i < 18; i++) bowl.RegistrarMovimentoMistura(60);
#endif
                Verificar(bowl.PassoAtual == 4 && bowl.ProgressoMistura == 1, "Três voltas completam a receita");
                Capturar("QA/Cena3-pronta.png");
                passo = 4; aguardar = agora + 3.5;
            }
            else if (passo == 4)
            {
                Verificar(SceneManager.GetActiveScene().name == "Cena4", "Carregamento assíncrono da Cena4 após fade");
                var fade = UnityEngine.Object.FindFirstObjectByType<ReceitaFade>();
                Verificar(fade != null && !fade.EmTransicao && !fade.GetComponent<CanvasGroup>().blocksRaycasts, "Fade de chegada termina sem bloquear a tela");
                Verificar(Time.timeScale == 1, "Cena4 restaura o tempo");
                Capturar("QA/Cena4.png");
                SessionState.SetBool("Cena3Smoke", false);
                Time.timeScale = 1;
                EditorApplication.isPlaying = false;
                Debug.Log("CENA3_SMOKE_OK");
            }
        }
        catch (Exception ex)
        {
            File.AppendAllText("QA/resultado.txt", "FAIL: " + ex + "\n");
            SessionState.SetBool("Cena3Smoke", false);
            Time.timeScale = 1;
            EditorApplication.isPlaying = false;
            Debug.LogException(ex);
        }
    }
    private static ArrastarComida Comida(int tipo) => UnityEngine.Object.FindObjectsByType<ArrastarComida>(FindObjectsSortMode.None).First(c => (int)c.ingrediente == tipo);
    private static Vector2 Ponto() => (Vector2)bowl.transform.position + Vector2.up * 0.55f;
#if ENABLE_INPUT_SYSTEM
    private static void MouseNoMundo(Vector2 ponto, bool pressionado)
    {
        var mouse = Mouse.current;
        if (mouse == null) throw new Exception("Mouse não encontrado para testar a entrada");
        InputSystem.QueueStateEvent(mouse, new MouseState { position = Camera.main.WorldToScreenPoint(ponto), buttons = (ushort)(pressionado ? 1 : 0) });
        InputSystem.Update();
    }
#endif
    private static void Capturar(string path)
    {
        var camera = Camera.main;
        var anterior = camera.targetTexture;
        var ativo = RenderTexture.active;
        var rt = new RenderTexture(1920, 1080, 24);
        camera.targetTexture = rt;
        Canvas.ForceUpdateCanvases();
        camera.Render();
        RenderTexture.active = rt;
        var imagem = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        imagem.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        imagem.Apply();
        File.WriteAllBytes(path, imagem.EncodeToPNG());
        camera.targetTexture = anterior;
        RenderTexture.active = ativo;
        UnityEngine.Object.DestroyImmediate(imagem);
        UnityEngine.Object.DestroyImmediate(rt);
    }
}
