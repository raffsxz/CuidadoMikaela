using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class Cena2UILayoutSetup
{
    [MenuItem("Mikaela/Conferir interface da Cena2 em resoluções de build %#F10")]
    public static void Conferir()
    {
        var canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        var camera = Camera.main;
        var modo = canvas.renderMode; var distancia = canvas.planeDistance;
        var alvo = camera.targetTexture; var ativo = RenderTexture.active;
        var entrada = canvas.transform.Find("Image").GetComponent<Image>(); var cor = entrada.color;
        var saida = canvas.transform.Find("Fade").GetComponent<CanvasGroup>(); var alpha = saida.alpha;
        File.WriteAllText("QA/Cena2-layout-resultado.txt", "Interface em 1920x1080, 1366x768, 1280x1024 e 2560x1080\n");
        try
        {
            entrada.color = new Color(cor.r, cor.g, cor.b, 0); saida.alpha = 0;
            canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = camera; canvas.planeDistance = 1;
            foreach (var resolucao in new[] { new Vector2Int(1920, 1080), new Vector2Int(1366, 768), new Vector2Int(1280, 1024), new Vector2Int(2560, 1080) })
            {
                var rt = new RenderTexture(resolucao.x, resolucao.y, 24);
                var tex = new Texture2D(resolucao.x, resolucao.y, TextureFormat.RGB24, false);
                try
                {
                    camera.targetTexture = rt;
                    Canvas.ForceUpdateCanvases(); canvas.GetComponent<CanvasScaler>().enabled = false; canvas.GetComponent<CanvasScaler>().enabled = true;
                    foreach (var t in canvas.GetComponentsInChildren<TMP_Text>()) { t.SetAllDirty(); t.ForceMeshUpdate(); }
                    Canvas.ForceUpdateCanvases(); camera.Render();
                    foreach (var painel in new[] { "Caderno fixo", "Relógio fixo" })
                    {
                        var cantos = new Vector3[4]; ((RectTransform)canvas.transform.Find(painel)).GetWorldCorners(cantos);
                        foreach (var canto in cantos)
                        {
                            var p = camera.WorldToViewportPoint(canto);
                            if (p.x < 0 || p.x > 1 || p.y < 0 || p.y > 1) throw new Exception(painel + " fora da tela em " + resolucao);
                        }
                    }
                    foreach (var t in canvas.GetComponentsInChildren<TMP_Text>())
                        if (t.isTextOverflowing) throw new Exception("Texto não cabe: " + t.name + " em " + resolucao);
                    RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, resolucao.x, resolucao.y), 0, 0); tex.Apply();
                    File.WriteAllBytes("QA/Cena2-layout-" + resolucao.x + "x" + resolucao.y + ".png", tex.EncodeToPNG());
                    File.AppendAllText("QA/Cena2-layout-resultado.txt", "PASS: " + resolucao + " — caderno, textos e relógio dentro da tela\n");
                }
                finally { camera.targetTexture = alvo; RenderTexture.active = ativo; UnityEngine.Object.DestroyImmediate(tex); UnityEngine.Object.DestroyImmediate(rt); }
            }
            Debug.Log("CENA2_UI_RESOLUCOES_OK");
        }
        catch (Exception ex) { File.AppendAllText("QA/Cena2-layout-resultado.txt", "FAIL: " + ex.Message); Debug.LogException(ex); }
        finally
        {
            canvas.renderMode = modo; canvas.planeDistance = distancia;
            entrada.color = cor; saida.alpha = alpha;
            canvas.GetComponent<CanvasScaler>().enabled = false; canvas.GetComponent<CanvasScaler>().enabled = true; Canvas.ForceUpdateCanvases();
        }
    }
    [MenuItem("Mikaela/Corrigir interface da Cena2 para build %#F9")]
    public static void Configurar()
    {
        if (EditorApplication.isPlaying) return;
        const string path = "Assets/Scenes/Cena2.unity";
        Directory.CreateDirectory("QA");
        if (!File.Exists("QA/Cena2-antes-layout.unity")) File.Copy(path, "QA/Cena2-antes-layout.unity");
        var scene = EditorSceneManager.OpenScene(path);
        var canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 2;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 1;
        var manager = UnityEngine.Object.FindFirstObjectByType<GerenciadorMissoes>();
        var livro = GameObject.Find("livro_0").GetComponent<SpriteRenderer>();
        var painel = ObterImagem(canvas.transform, "Caderno fixo", livro.sprite);
        Posicionar(painel.rectTransform, new Vector2(1, .5f), new Vector2(-340, 0), new Vector2(520, 410));
        painel.preserveAspect = true;
        // Preserva as referências dos contadores usadas pelo gerenciador das missões.
        foreach (var t in livro.GetComponentsInChildren<TMP_Text>())
        {
            t.transform.SetParent(painel.transform, false);
            t.transform.localScale = Vector3.one;
            t.alignment = TextAlignmentOptions.Left;
            t.raycastTarget = false;
            if (t.text.Contains("Ingredientes")) ArrumarTexto(t, new Vector2(-130, 155), new Vector2(210, 48), 28);
            else if (t.text.Contains("Pegue")) ArrumarTexto(t, new Vector2(-130, 92), new Vector2(210, 65), 19);
            else if (t.text.Contains("___") || t.text.Contains("──")) ArrumarTexto(t, new Vector2(-130, 54), new Vector2(210, 30), 19);
        }
        for (int i = 0; i < manager.listaDeMissoes.Count; i++)
        {
            var missao = manager.listaDeMissoes[i];
            float y = missao.nomeDaMissao == "Farinha" ? 20 : missao.nomeDaMissao == "Ovos" ? -35 : -90;
            ArrumarTexto(missao.componenteTexto, new Vector2(-130, y), new Vector2(210, 48), 23);
        }
        livro.enabled = false;
        var timer = GameObject.Find("Timer").GetComponent<SpriteRenderer>();
        var relogio = ObterImagem(canvas.transform, "Relógio fixo", timer.sprite);
        Posicionar(relogio.rectTransform, new Vector2(0, 1), new Vector2(140, -150), new Vector2(220, 250));
        relogio.preserveAspect = true; timer.enabled = false;
        manager.textoTimer.transform.SetParent(relogio.transform, false);
        manager.textoTimer.alignment = TextAlignmentOptions.Center;
        manager.textoTimer.raycastTarget = false;
        ArrumarTexto(manager.textoTimer, new Vector2(0, -30), new Vector2(140, 100), 42);
        // As duas camadas de fade cobrem a tela inteira em qualquer proporção.
        foreach (string nome in new[] { "Image", "Fade" })
        {
            var rt = canvas.transform.Find(nome) as RectTransform;
            if (rt == null) continue;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(.5f, .5f); rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = Vector2.zero; rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity; rt.localPosition = Vector3.zero;
            rt.SetAsLastSibling();
        }
        EditorSceneManager.SaveScene(scene, path);
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        Debug.Log("CENA2_UI_LAYOUT_OK");
    }
    private static Image ObterImagem(Transform pai, string nome, Sprite sprite)
    {
        var existente = pai.Find(nome);
        var image = existente != null ? existente.GetComponent<Image>() : new GameObject(nome, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(pai, false); image.sprite = sprite; image.raycastTarget = false;
        return image;
    }
    private static void Posicionar(RectTransform rt, Vector2 ancora, Vector2 pos, Vector2 tamanho)
    {
        rt.anchorMin = rt.anchorMax = ancora; rt.pivot = new Vector2(.5f, .5f);
        rt.anchoredPosition = pos; rt.sizeDelta = tamanho;
        rt.localScale = Vector3.one; rt.localRotation = Quaternion.identity;
        var p = rt.localPosition; p.z = 0; rt.localPosition = p;
    }
    private static void ArrumarTexto(TMP_Text texto, Vector2 pos, Vector2 tamanho, float fonte)
    {
        Posicionar(texto.rectTransform, new Vector2(.5f, .5f), pos, tamanho);
        texto.fontSize = fonte;
    }
}
