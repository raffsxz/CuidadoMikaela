using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Recria a configuração da receita pelo menu, sem depender de referências manuais.
public static class Cena3Setup
{
    private static TMP_FontAsset fonte;
    private static readonly Color rosa = new Color(1, 0.5707547f, 0.7069937f);
    [MenuItem("Mikaela/Configurar Cena3")]
    public static void Configurar()
    {
        fonte = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath("0ccb41a23460e7644b46dc4a1dd55a3a"));
        var cena = EditorSceneManager.OpenScene("Assets/Scenes/Cena3.unity");
        foreach (var nome in new[] { "CadernoReceita", "TituloReceita", "FadeReceita", "Colher", "RotulosIngredientes" })
        {
            foreach (var anterior in cena.GetRootGameObjects().Where(obj => obj.name == nome))
                UnityEngine.Object.DestroyImmediate(anterior);
        }
        var camera = Camera.main;
        camera.orthographicSize = 6;
        if (camera.GetComponent<EnquadramentoReceita>() == null) camera.gameObject.AddComponent<EnquadramentoReceita>();
        AjustarArte(GameObject.Find("Fundo"), Vector2.zero, 21.34f, 12);
        AjustarArte(GameObject.Find("livro_0"), new Vector2(6.25f, 0), 6.8f, 5.8f);
        AjustarArte(GameObject.Find("Tabua"), new Vector2(-6.5f, 0), 7.7f, 4.8f);
        GameObject.Find("Tabua").transform.rotation = Quaternion.Euler(0, 0, 90);
        GameObject.Find("Fundo").GetComponent<SpriteRenderer>().color = Color.white;
        GameObject.Find("Tabua").GetComponent<SpriteRenderer>().color = Color.white;
        var tigela = UnityEngine.Object.FindFirstObjectByType<Tigela>();
        var massaAntiga = tigela.transform.Find("Massa misturada");
        if (massaAntiga != null) UnityEngine.Object.DestroyImmediate(massaAntiga.gameObject);
        tigela.gameObject.name = "Bowl";
        AjustarArte(tigela.gameObject, new Vector2(-0.8f, -0.35f), 5.2f, 3.66f);
        var area = tigela.GetComponent<BoxCollider2D>();
        // Zona de soltura definida em unidades locais, independente da física de triggers.
        area.size = new Vector2(3.8f / tigela.transform.localScale.x, 1.9f / tigela.transform.localScale.y);
        area.offset = new Vector2(0, 0.55f / tigela.transform.localScale.y);
        var ingredientes = UnityEngine.Object.FindObjectsByType<ArrastarComida>(FindObjectsSortMode.None);
        foreach (var item in ingredientes)
        {
            int tipo = item.name.Contains("Farinha") ? 0 : item.name.Contains("Acucar") ? 1 : 2;
            item.ingrediente = (ArrastarComida.TipoIngrediente)tipo;
            item.tigela = tigela;
            item.transform.position = new Vector3(-6.5f, 2.4f - tipo * 2.4f, 0);
            var sprite = item.GetComponent<SpriteRenderer>();
            float fator = 2.1f / Mathf.Max(sprite.sprite.bounds.size.x, sprite.sprite.bounds.size.y);
            item.transform.localScale = Vector3.one * fator;
            sprite.sortingOrder = 5;
            foreach (var antiga in item.GetComponents<Collider2D>()) antiga.enabled = false;
            var collider = item.GetComponent<BoxCollider2D>();
            if (collider == null) collider = item.gameObject.AddComponent<BoxCollider2D>();
            collider.enabled = true;
            collider.isTrigger = true;
            collider.size = sprite.sprite.bounds.size;
            collider.offset = sprite.sprite.bounds.center;
            foreach (var componente in item.GetComponents<Component>())
            {
                EditorUtility.SetDirty(componente);
                PrefabUtility.RecordPrefabInstancePropertyModifications(componente);
            }
        }
        var canvas = CanvasMundo("CadernoReceita", new Vector2(6.25f, 0));
        Texto(canvas.transform, "Titulo", "Modo de preparo", new Vector2(-155, 205), new Vector2(265, 65), 30, rosa);
        tigela.textoEtapas = Texto(canvas.transform, "Ordem", "1. Farinha\n\n2. Açúcar\n\n3. Ovo\n\n4. Misturar", new Vector2(-155, 25), new Vector2(255, 280), 29, rosa);
        Texto(canvas.transform, "Passo", "Sua vez!", new Vector2(160, 205), new Vector2(250, 65), 30, rosa);
        tigela.textoInstrucao = Texto(canvas.transform, "Instrucao", "Arraste farinha\npara o bowl e solte.", new Vector2(160, 65), new Vector2(245, 165), 25, rosa);
        tigela.textoProgresso = Texto(canvas.transform, "Progresso", "0 / 3 ingredientes", new Vector2(160, -115), new Vector2(245, 85), 25, new Color(0.74f, 0.31f, 0.5f));
        Texto(canvas.transform, "Rodape", "Um pouquinho de carinho\nem cada etapa.", new Vector2(160, -225), new Vector2(245, 55), 18, rosa);
        var titulo = CanvasMundo("TituloReceita", new Vector2(0, 4.7f));
        Texto(titulo.transform, "Titulo", "Vamos preparar a massa!", Vector2.zero, new Vector2(1700, 100), 58, new Color(0.74f, 0.31f, 0.5f));
        var rotulos = CanvasMundo("RotulosIngredientes", Vector2.zero);
        for (int i = 0; i < 3; i++)
            Texto(rotulos.transform, "Ingrediente" + i, new[] { "Farinha", "Açúcar", "Ovo" }[i], new Vector2(-650, new[] { 125, -80, -370 }[i]), new Vector2(300, 50), 28, new Color(0.74f, 0.31f, 0.5f));
        tigela.fade = CriarFade();
        tigela.colher = CriarColher();
        tigela.colher.position = tigela.transform.position + new Vector3(0.6f, 0.75f, -0.1f);
        tigela.colher.gameObject.SetActive(false);
        tigela.massaMisturada = CriarMassa(tigela.transform);
        if (tigela.efeitoPoeiraFarinha != null)
        {
            tigela.efeitoPoeiraFarinha.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            tigela.efeitoPoeiraFarinha.transform.position = tigela.transform.position + Vector3.up * 0.65f;
            var main = tigela.efeitoPoeiraFarinha.main;
            main.playOnAwake = false;
            main.loop = false;
            main.useUnscaledTime = true;
            main.duration = 0.4f;
            main.startLifetime = 0.5f;
            main.startSize = 0.14f;
            main.startSpeed = 0.65f;
            main.startColor = new Color(1, 0.96f, 0.98f, 0.65f);
            main.gravityModifier = 0;
            var emission = tigela.efeitoPoeiraFarinha.emission;
            emission.rateOverTime = 0;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0, 12) });
            var shape = tigela.efeitoPoeiraFarinha.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.25f;
        }
        AdicionarMusica();
        EditorSceneManager.SaveScene(cena);
        CriarCena4();
        var cenas = EditorBuildSettings.scenes.ToList();
        foreach (string nome in new[] { "Cena2", "Cena3", "Cena4" })
        {
            string path = "Assets/Scenes/" + nome + ".unity";
            var existente = cenas.Find(s => s.path == path);
            if (existente == null) cenas.Add(new EditorBuildSettingsScene(path, true));
            else existente.enabled = true;
        }
        EditorBuildSettings.scenes = cenas.ToArray();
        EditorSceneManager.OpenScene("Assets/Scenes/Cena3.unity");
        Selection.activeGameObject = UnityEngine.Object.FindFirstObjectByType<Tigela>().gameObject;
        AssetDatabase.SaveAssets();
        Debug.Log("CENA3_SETUP_OK");
    }
    private static void AjustarArte(GameObject obj, Vector2 pos, float largura, float altura)
    {
        var sprite = obj.GetComponent<SpriteRenderer>();
        obj.transform.position = new Vector3(pos.x, pos.y, 0);
        obj.transform.localScale = new Vector3(largura / sprite.sprite.bounds.size.x, altura / sprite.sprite.bounds.size.y, 1);
    }
    private static Canvas CanvasMundo(string nome, Vector2 pos)
    {
        var obj = new GameObject(nome, typeof(RectTransform), typeof(Canvas));
        obj.transform.position = new Vector3(pos.x, pos.y, -1);
        obj.transform.localScale = Vector3.one * 0.01f;
        var canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 30;
        canvas.worldCamera = Camera.main;
        ((RectTransform)obj.transform).sizeDelta = new Vector2(680, 580);
        return canvas;
    }
    private static TMP_Text Texto(Transform pai, string nome, string texto, Vector2 pos, Vector2 tamanho, float size, Color cor)
    {
        var obj = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(pai, false);
        var rect = (RectTransform)obj.transform;
        rect.anchoredPosition = pos;
        rect.sizeDelta = tamanho;
        var tmp = obj.GetComponent<TextMeshProUGUI>();
        tmp.font = fonte;
        tmp.text = texto;
        tmp.fontSize = size;
        tmp.color = cor;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }
    private static ReceitaFade CriarFade()
    {
        var obj = new GameObject("FadeReceita", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup), typeof(ReceitaFade));
        var canvas = obj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        obj.GetComponent<CanvasGroup>().alpha = 0;
        obj.GetComponent<CanvasGroup>().blocksRaycasts = false;
        var img = new GameObject("Painel", typeof(RectTransform), typeof(Image));
        img.transform.SetParent(obj.transform, false);
        var rect = (RectTransform)img.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        img.GetComponent<Image>().color = new Color(0.11f, 0.065f, 0.085f, 1);
        return obj.GetComponent<ReceitaFade>();
    }
    private static Transform CriarColher()
    {
        var obj = new GameObject("Colher");
        var cabo = obj.AddComponent<LineRenderer>();
        cabo.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        cabo.useWorldSpace = false;
        cabo.positionCount = 2;
        cabo.SetPositions(new[] { Vector3.zero, new Vector3(0.7f, 1.2f, 0) });
        cabo.startWidth = 0.16f;
        cabo.endWidth = 0.11f;
        cabo.numCapVertices = 8;
        cabo.startColor = cabo.endColor = new Color(0.73f, 0.48f, 0.42f);
        cabo.sortingOrder = 15;
        var ponta = new GameObject("Ponta").AddComponent<LineRenderer>();
        ponta.transform.SetParent(obj.transform, false);
        ponta.sharedMaterial = cabo.sharedMaterial;
        ponta.useWorldSpace = false;
        ponta.positionCount = 2;
        ponta.SetPositions(new[] { new Vector3(-0.07f, -0.12f, 0), new Vector3(0.07f, 0.12f, 0) });
        ponta.startWidth = ponta.endWidth = 0.32f;
        ponta.numCapVertices = 12;
        ponta.startColor = ponta.endColor = new Color(0.83f, 0.59f, 0.51f);
        ponta.sortingOrder = 16;
        return obj.transform;
    }
    private static void AdicionarMusica()
    {
        if (GameObject.Find("MusicaReceita") != null) return;
        var audio = new GameObject("MusicaReceita").AddComponent<AudioSource>();
        audio.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Menu/Audio/zephiramusic-lofi-relax-582283.mp3");
        audio.loop = true;
        audio.playOnAwake = true;
        audio.volume = 0.22f;
    }
    private static void CriarCena4()
    {
        if (System.IO.File.Exists("Assets/Scenes/Cena4.unity"))
        {
            var existente = EditorSceneManager.OpenScene("Assets/Scenes/Cena4.unity");
            var bowlExistente = GameObject.Find("Massa pronta");
            if (bowlExistente != null && bowlExistente.transform.Find("Massa misturada") == null)
                CriarMassa(bowlExistente.transform).color = Color.white;
            var fadeExistente = UnityEngine.Object.FindFirstObjectByType<ReceitaFade>();
            if (fadeExistente != null) fadeExistente.GetComponent<CanvasGroup>().alpha = 0;
            EditorSceneManager.SaveScene(existente);
            return;
        }
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(EnquadramentoReceita)).GetComponent<Camera>();
        camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 0, -10);
        camera.orthographic = true;
        camera.orthographicSize = 6;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(1, 0.88f, 0.93f);
        var fundo = new GameObject("Fundo").AddComponent<SpriteRenderer>();
        fundo.sprite = CarregarSprite("Assets/Cena3/Artes/Fundo.png");
        AjustarArte(fundo.gameObject, Vector2.zero, 21.34f, 12);
        fundo.sortingOrder = -10;
        var livro = new GameObject("Caderno").AddComponent<SpriteRenderer>();
        livro.sprite = CarregarSprite("Assets/Cena3/Artes/livro.jpeg");
        AjustarArte(livro.gameObject, new Vector2(5.5f, 0), 7.4f, 5.8f);
        var bowl = new GameObject("Massa pronta").AddComponent<SpriteRenderer>();
        bowl.sprite = CarregarSprite("Assets/Cena3/Artes/Ovo.png");
        AjustarArte(bowl.gameObject, new Vector2(-3.5f, 0), 6, 4.25f);
        CriarMassa(bowl.transform).color = Color.white;
        var ui = CanvasMundo("CadernoReceita", new Vector2(5.5f, 0));
        Texto(ui.transform, "Titulo", "Massa pronta!", new Vector2(-175, 170), new Vector2(270, 90), 36, rosa);
        Texto(ui.transform, "Texto", "Farinha, açúcar\ne ovo misturados\ncom carinho.", new Vector2(-175, -25), new Vector2(270, 220), 27, rosa);
        Texto(ui.transform, "Cena", "Cena 4", new Vector2(175, 170), new Vector2(270, 90), 36, rosa);
        Texto(ui.transform, "Continuacao", "Tudo pronto\npara a próxima\nparte da receita!", new Vector2(175, -25), new Vector2(270, 220), 27, rosa);
        var titulo = CanvasMundo("TituloReceita", new Vector2(0, 4.7f));
        Texto(titulo.transform, "Titulo", "Muito bem, Mikaela!", Vector2.zero, new Vector2(1700, 100), 58, new Color(0.74f, 0.31f, 0.5f));
        CriarFade();
        AdicionarMusica();
        EditorSceneManager.SaveScene(cena, "Assets/Scenes/Cena4.unity");
    }
    private static Sprite CarregarSprite(string path) { return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().First(); }
    private static SpriteRenderer CriarMassa(Transform bowl)
    {
        const string path = "Assets/Cena3/Artes/MassaMisturada.png";
        if (!System.IO.File.Exists(path))
        {
            var textura = new Texture2D(512, 128, TextureFormat.RGBA32, false);
            for (int y = 0; y < textura.height; y++)
                for (int x = 0; x < textura.width; x++)
                {
                    float px = (x + 0.5f - 256) / 250f, py = (y + 0.5f - 64) / 60f;
                    float raio = Mathf.Sqrt(px * px + py * py);
                    float alpha = Mathf.Clamp01((1 - raio) * 80);
                    var cor = Color.Lerp(new Color(1, 0.91f, 0.73f), new Color(0.96f, 0.81f, 0.64f), Mathf.Clamp01(raio));
                    cor.a = alpha;
                    textura.SetPixel(x, y, cor);
                }
            textura.Apply();
            System.IO.File.WriteAllBytes(path, textura.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(textura);
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.spritePixelsPerUnit = 100;
            importer.SaveAndReimport();
        }
        var massa = new GameObject("Massa misturada").AddComponent<SpriteRenderer>();
        massa.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        massa.transform.SetParent(bowl, false);
        massa.transform.position = bowl.position + Vector3.up * 0.95f;
        massa.transform.localScale = new Vector3(4.2f / (massa.sprite.bounds.size.x * bowl.localScale.x), 0.95f / (massa.sprite.bounds.size.y * bowl.localScale.y), 1);
        massa.sortingOrder = 3;
        massa.color = new Color(1, 1, 1, 0);
        return massa;
    }
}
