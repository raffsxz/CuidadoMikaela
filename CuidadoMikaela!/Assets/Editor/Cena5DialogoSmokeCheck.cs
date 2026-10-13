using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class Cena5DialogoSmokeCheck
{
    private static int passo, pagina;
    private static double inicio, aguardar;
    private static DialogoCutscene d;
    private const string report = "QA/Cena5-resultado.txt";
    static Cena5DialogoSmokeCheck() { EditorApplication.update += Update; }
    [MenuItem("Mikaela/Testar entrega e despedida da Cena5 %#F8")]
    public static void Testar()
    {
        if (EditorApplication.isPlaying) return;
        EditorSceneManager.OpenScene("Assets/Scenes/Cena5.unity");
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        passo = pagina = 0; inicio = 0;
        SessionState.SetBool("Cena5DialogoSmoke", true); EditorApplication.isPlaying = true;
    }
    private static void Check(bool ok, string text)
    { if (!ok) throw new Exception(text); File.AppendAllText(report, "PASS: " + text + "\n"); }
    private static void Update()
    {
        if (!SessionState.GetBool("Cena5DialogoSmoke", false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        try
        {
            double now = EditorApplication.timeSinceStartup;
            if (inicio == 0) { inicio = now; aguardar = now + 1.3; File.WriteAllText(report, "Cena5 → carta de agradecimento → Menu em Play Mode\n"); }
            if (now - inicio > 60) throw new Exception("Timeout na entrega");
            if (now < aguardar) return;
            if (passo == 0)
            {
                d = UnityEngine.Object.FindFirstObjectByType<DialogoCutscene>();
                Check(d != null && !d.fade.EmTransicao, "Mesmo controlador de diálogo, fade inicial concluído");
                Check(d.texto.font.name.Contains("Chewy") && d.falas.Length == 6, "Mesma fonte e seis falas de entrega");
                Check(d.terminarComCarta && d.proximaCena == "Menu", "Entrega termina na carta e retorna ao Menu");
                Time.timeScale = 0; passo = 1;
            }
            else if (passo == 1)
            {
                if (!d.PodeAvancar) return;
                if (d.Digitando)
                {
                    d.avancar.onClick.Invoke();
                    Check(!d.Digitando && d.Indice == pagina, "Revelar texto sem pular fala " + (pagina + 1));
                    aguardar = now + .22; return;
                }
                Check(d.Indice == pagina && d.nome.text == d.falas[pagina].pessoa, "Nome e ordem da fala " + (pagina + 1));
                Check(!d.texto.isTextOverflowing, "Fala " + (pagina + 1) + " cabe no balão");
                Check(d.fundo.sprite == d.falas[0].fundo && d.fundo.enabled, "Balcão original permanece na entrega " + (pagina + 1));
                Check(d.cliente.enabled == d.falas[pagina].cliente, "Silhueta acompanha quem fala " + (pagina + 1));
                if (pagina == 1) Capturar("QA/Cena5-cliente.png");
                if (pagina == 5) Capturar("QA/Cena5-mikaela.png");
                Check(Raycast(d.avancar.gameObject), "Clique alcança o diálogo " + (pagina + 1));
                d.avancar.onClick.Invoke(); d.avancar.onClick.Invoke();
                Check(d.Ocupada, "Transição bloqueia cliques repetidos " + (pagina + 1));
                if (pagina < 5) { pagina++; aguardar = now + .95; }
                else { passo = 2; aguardar = now + 1; }
            }
            else if (passo == 2)
            {
                Check(d.ConviteVisivel && !d.CartaAberta, "Carta final espera abertura");
                d.aceitar.onClick.Invoke(); Check(!d.fade.EmTransicao, "Retorno não ocorre antes de abrir a carta");
                Check(Raycast(d.abrirCarta.gameObject), "Abrir carta recebe clique");
                d.abrirCarta.onClick.Invoke(); d.abrirCarta.onClick.Invoke();
                Check(d.Ocupada, "Abertura não duplica"); passo = 3; aguardar = now + .7;
            }
            else if (passo == 3)
            {
                Check(d.CartaAberta && d.aceitar.interactable && !d.Ocupada, "Animação da carta funciona com tempo pausado");
                Capturar("QA/Cena5-carta.png");
                foreach (var t in d.papel.GetComponentsInChildren<TMP_Text>())
                {
                    Check(!t.isTextOverflowing, "Texto da carta cabe: " + t.name);
                    if (t.name == "Assinatura") Check(t.text == "Por Rafaela Gaspar Gonçalves, 1JD.", "Crédito solicitado na carta");
                    if (t.name == "Texto da carta") Check(t.text.Contains("primeira versão de Cuidado, Mikaela!"), "Agradecimento à primeira versão do jogo");
                }
                Check(Raycast(d.aceitar.gameObject), "Voltar ao menu recebe clique");
                d.aceitar.onClick.Invoke(); d.aceitar.onClick.Invoke();
                Check(d.fade.EmTransicao && !d.aceitar.interactable, "Retorno usa fade e impede repetição");
                passo = 4; aguardar = now + 2.3;
            }
            else if (passo == 4)
            {
                Check(SceneManager.GetActiveScene().name == "Menu", "Carta carrega o Menu");
                Check(Time.timeScale == 1, "Tempo restaurado no Menu");
                SessionState.SetBool("Cena5DialogoSmoke", false); EditorApplication.isPlaying = false;
                Debug.Log("CENA5_DIALOGO_SMOKE_OK");
            }
        }
        catch (Exception ex)
        {
            File.AppendAllText(report, "FAIL: " + ex + "\n"); SessionState.SetBool("Cena5DialogoSmoke", false);
            Time.timeScale = 1; EditorApplication.isPlaying = false; Debug.LogException(ex);
        }
    }
    private static bool Raycast(GameObject obj)
    {
        Canvas.ForceUpdateCanvases();
        var e = new PointerEventData(EventSystem.current) { position = Camera.main.WorldToScreenPoint(obj.transform.position) };
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(e, hits);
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
