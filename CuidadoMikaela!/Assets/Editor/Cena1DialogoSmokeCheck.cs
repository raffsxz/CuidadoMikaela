using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif

[InitializeOnLoad]
public static class Cena1DialogoSmokeCheck
{
    private static int passo, pagina;
    private static double inicio, aguardar;
    private static DialogoCutscene d;
    private const string report = "QA/Cena1-resultado.txt";
    static Cena1DialogoSmokeCheck() { EditorApplication.update += Update; }
    [MenuItem("Mikaela/Testar Cena1 e CenaDialogo %#F6")]
    public static void Testar()
    {
        if (EditorApplication.isPlaying) return;
        EditorSceneManager.OpenScene("Assets/Scenes/Cena1.unity");
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        passo = pagina = 0; inicio = 0;
        SessionState.SetBool("Cena1DialogoSmoke", true); EditorApplication.isPlaying = true;
    }
    private static void Check(bool ok, string text)
    { if (!ok) throw new Exception(text); File.AppendAllText(report, "PASS: " + text + "\n"); }
    private static void Update()
    {
        if (!SessionState.GetBool("Cena1DialogoSmoke", false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        try
        {
            double now = EditorApplication.timeSinceStartup;
            if (inicio == 0) { inicio = now; aguardar = now + 1.3; File.WriteAllText(report, "Cutscene Cena1 → CenaDialogo → Cena2 em Play Mode\n"); }
            if (now - inicio > 90) throw new Exception("Timeout na cutscene");
            if (now < aguardar) return;
            if (passo == 0)
            {
                d = UnityEngine.Object.FindFirstObjectByType<DialogoCutscene>();
                Check(d != null && !d.fade.EmTransicao, "Fade inicial termina e libera a cutscene");
                Time.timeScale = 0;
                Check(d.Digitando && d.texto.maxVisibleCharacters > 0, "Texto aparece letra por letra");
                Check(d.texto.font.name.Contains("Chewy") && d.falas.Length == 6, "Fonte do jogo e seis momentos da história");
                Check(d.memoria.enabled && d.mikaela.enabled, "Artes de infância e Mikaela visíveis na primeira fala");
                Check(Raycast(d.avancar.gameObject), "Clique na cena alcança o avanço");
#if ENABLE_INPUT_SYSTEM
                InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(Key.Space)); InputSystem.Update();
                InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState()); InputSystem.Update();
#else
                d.avancar.onClick.Invoke();
#endif
                Check(!d.Digitando && d.Indice == 0, "Espaço revela a fala inteira sem pular página");
                Check(!d.texto.isTextOverflowing, "Texto da primeira fala cabe no balão");
                Capturar("QA/Cena1-infancia.png"); passo = 1; aguardar = now + .25;
            }
            else if (passo == 1 || passo == 7)
            {
                if (!d.PodeAvancar) return;
                if (d.Digitando)
                {
                    d.avancar.onClick.Invoke();
                    Check(!d.Digitando && d.Indice == pagina, "Clique revela sem pular a fala " + (pagina + 1) + " de " + SceneManager.GetActiveScene().name);
                    aguardar = now + .22; return;
                }
                Check(!d.texto.isTextOverflowing, "Fala " + (pagina + 1) + " cabe no balão de " + SceneManager.GetActiveScene().name);
                if (passo == 1)
                {
                    if (pagina == 1) { Check(d.fundo.material == d.materialMemoria, "Lembrança da padaria usa preto e branco"); Capturar("QA/Cena1-padaria-memoria.png"); }
                    if (pagina == 3) { Check(!d.fundo.enabled && !d.mikaela.enabled, "Perda da mãe é contada em tela preta"); Capturar("QA/Cena1-despedida.png"); }
                    if (pagina == 4) Check(!d.fundo.enabled, "Pesadelos e memórias permanecem em tela preta");
                }
                else
                {
                    Check(d.nome.text == d.falas[pagina].pessoa, "Nome de quem fala correto no atendimento " + (pagina + 1));
                    if (pagina == 0) Capturar("QA/CenaDialogo-cliente.png");
                    if (pagina == 3) Capturar("QA/CenaDialogo-mikaela.png");
                    if (pagina == 5) { Check(d.fundo.sprite == d.falas[5].fundo && !d.cliente.enabled, "Última fala corta para a cozinha"); Capturar("QA/CenaDialogo-cozinha.png"); }
                }
                int antes = d.Indice; d.avancar.onClick.Invoke(); d.avancar.onClick.Invoke();
                Check(d.Ocupada, "Cliques repetidos não pulam a transição da fala " + (pagina + 1));
                if (pagina < 5)
                {
                    pagina++; aguardar = now + (passo == 1 && pagina == 4 ? 2.05 : .95);
                }
                else if (passo == 1) { passo = 2; aguardar = now + 1; }
                else { passo = 8; aguardar = now + 2.3; }
            }
            else if (passo == 2)
            {
                Check(d.ConviteVisivel && !d.CartaAberta, "Carta espera o clique do jogador para abrir");
                d.aceitar.onClick.Invoke(); Check(!d.fade.EmTransicao, "Aceitação não pode ocorrer antes de abrir a carta");
                Check(Raycast(d.abrirCarta.gameObject), "Botão de abrir carta recebe cliques");
                Capturar("QA/Cena1-convite.png");
                d.abrirCarta.onClick.Invoke(); d.abrirCarta.onClick.Invoke(); Check(d.Ocupada, "Abertura da carta não duplica");
                passo = 3; aguardar = now + .7;
            }
            else if (passo == 3)
            {
                Check(d.CartaAberta && d.aceitar.interactable && !d.Ocupada, "Carta abre com animação mesmo com tempo pausado");
                Capturar("QA/Cena1-carta.png");
                foreach (var t in d.papel.GetComponentsInChildren<TMP_Text>()) Check(!t.isTextOverflowing, "Texto da carta cabe: " + t.name);
                Check(Raycast(d.aceitar.gameObject), "Aceitar convite recebe clique na carta aberta");
                d.aceitar.onClick.Invoke(); d.aceitar.onClick.Invoke();
                Check(d.fade.EmTransicao && !d.aceitar.interactable, "Aceitar inicia fade e bloqueia repetição");
                passo = 4; aguardar = now + 2.3;
            }
            else if (passo == 4)
            {
                Check(SceneManager.GetActiveScene().name == "CenaDialogo", "Carta leva à CenaDialogo");
                d = UnityEngine.Object.FindFirstObjectByType<DialogoCutscene>();
                Check(d != null && !d.fade.EmTransicao && Time.timeScale == 1, "Atendimento termina o fade e restaura o tempo");
                Check(d.cliente.enabled && d.nome.text == "Cliente", "Atendimento começa pela cliente em silhueta");
                Time.timeScale = 0; pagina = 0; passo = 7;
            }
            else if (passo == 8)
            {
                Check(SceneManager.GetActiveScene().name == "Cena2", "Fim do atendimento inicia a gameplay na Cena2");
                Check(Time.timeScale == 1, "Tempo restaurado para o ciclo de gameplay");
                Capturar("QA/Cena2-apos-dialogo.png");
                SessionState.SetBool("Cena1DialogoSmoke", false); EditorApplication.isPlaying = false;
                Debug.Log("CENA1_DIALOGO_SMOKE_OK");
            }
        }
        catch (Exception ex)
        {
            File.AppendAllText(report, "FAIL: " + ex + "\n"); SessionState.SetBool("Cena1DialogoSmoke", false);
            Time.timeScale = 1; EditorApplication.isPlaying = false; Debug.LogException(ex);
        }
    }
    private static bool Raycast(GameObject obj)
    {
        Canvas.ForceUpdateCanvases();
        var eventData = new PointerEventData(EventSystem.current) { position = Camera.main.WorldToScreenPoint(obj.transform.position) };
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(eventData, hits);
        return hits.Count > 0 && hits[0].gameObject == obj;
    }
    private static void Capturar(string path)
    {
        var camera = Camera.main; var anterior = camera.targetTexture; var ativo = RenderTexture.active;
        var rt = new RenderTexture(1920, 1080, 24); camera.targetTexture = rt;
        foreach (var t in UnityEngine.Object.FindObjectsByType<TMP_Text>(FindObjectsSortMode.None)) { t.SetAllDirty(); t.ForceMeshUpdate(); }
        Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active = rt;
        var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); tex.Apply(); File.WriteAllBytes(path, tex.EncodeToPNG());
        camera.targetTexture = anterior; RenderTexture.active = ativo;
        UnityEngine.Object.DestroyImmediate(tex); UnityEngine.Object.DestroyImmediate(rt);
    }
}
