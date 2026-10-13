using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public static class Cena4Setup
{
    private static TMP_FontAsset fonte;
    private static Sprite redondo, circulo;
    private static readonly Color rosa = new Color(1, .5707547f, .7069937f);
    private static readonly Color tinta = new Color(.74f, .31f, .5f);
    private static readonly Color marrom = new Color(.57f, .36f, .30f);
    [MenuItem("Mikaela/Configurar Cena4")]
    public static void Configurar()
    {
        if (EditorApplication.isPlaying) return;
        Directory.CreateDirectory("Assets/Cena4/Artes");
        Directory.CreateDirectory("Assets/Cena4/Audio");
        Directory.CreateDirectory("QA");
        if (!File.Exists("QA/Cena4-antes.unity")) File.Copy("Assets/Scenes/Cena4.unity", "QA/Cena4-antes.unity");
        fonte = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath("0ccb41a23460e7644b46dc4a1dd55a3a"));
        redondo = FormaUI("PainelArredondado", false);
        circulo = FormaUI("Bolinha", true);
        var fornoSprite = Importar("Forno");
        var formaSprite = Importar("Forma");
        var macaronSprite = Importar("Macaron");
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CameraEFundo();
        Eventos();
        var receita = new GameObject("Receita do forno").AddComponent<FornoReceita>();
        var forno = Arte("Forno", fornoSprite, new Vector2(-.3f, .9f), 6.2f, 4.5f, 1);
        receita.entradaForno = forno.gameObject.AddComponent<BoxCollider2D>();
        ((BoxCollider2D)receita.entradaForno).size = new Vector2(4.3f / forno.transform.localScale.x, 2.2f / forno.transform.localScale.y);
        ((BoxCollider2D)receita.entradaForno).offset = new Vector2(-.4f / forno.transform.localScale.x, -.7f / forno.transform.localScale.y);
        receita.entradaForno.isTrigger = true;
        receita.brilhoForno = Arte("Calor suave do forno", redondo, new Vector2(-.7f, .2f), 4.35f, 1.85f, 2);
        receita.brilhoForno.color = new Color(1, .69f, .37f, 0);
        var bowl = Arte("Bowl com a receita", SpriteExistente("Assets/Cena3/Artes/PoteVazio.png"), new Vector2(-6.6f, 2), 3.65f, 2.55f, 3);
        receita.bowlVazio = bowl.sprite;
        receita.bowl = Arrastavel(bowl, ArrastavelForno.Utensilio.Bowl, receita);
        receita.massaBowl = Arte("Massa no bowl", SpriteExistente("Assets/Cena3/Artes/MassaMisturada.png"), new Vector2(-6.6f, 2.66f), 2.95f, .67f, 4);
        receita.massaBowl.transform.SetParent(bowl.transform, true);
        var forma = Arte("Forma para macarons", formaSprite, new Vector2(-6.6f, -1.55f), 4.4f, 2, 3);
        receita.forma = Arrastavel(forma, ArrastavelForno.Utensilio.Forma, receita);
        receita.porcoes = new SpriteRenderer[6];
        for (int i = 0; i < 6; i++)
        {
            var pos = new Vector2(-6.6f + (i % 3 - 1) * .9f, -1.55f + (i < 3 ? .38f : -.12f));
            var porcao = Arte("Porção de massa " + (i + 1), SpriteExistente("Assets/Cena3/Artes/MassaMisturada.png"), pos, .64f, .27f, 5);
            porcao.transform.SetParent(forma.transform, true);
            porcao.color = new Color(1, 1, 1, 0);
            receita.porcoes[i] = porcao;
        }
        receita.resultado = Arte("Macaron pronto", macaronSprite, new Vector2(-2.6f, -.3f), 4.3f, 3.1f, 25);
        receita.resultado.gameObject.SetActive(false);
        receita.fioDeMassa = new GameObject("Fio de massa").AddComponent<LineRenderer>();
        receita.fioDeMassa.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        receita.fioDeMassa.positionCount = 2; receita.fioDeMassa.useWorldSpace = true;
        receita.fioDeMassa.startWidth = .10f; receita.fioDeMassa.endWidth = .15f; receita.fioDeMassa.numCapVertices = 8;
        receita.fioDeMassa.startColor = receita.fioDeMassa.endColor = new Color(1, .91f, .74f);
        receita.fioDeMassa.sortingOrder = 21; receita.fioDeMassa.enabled = false;
        Arte("Caderno", SpriteExistente("Assets/Cena3/Artes/livro.jpeg"), new Vector2(6.25f, .2f), 6.8f, 5.8f, 0);
        var livro = CanvasMundo("Caderno do forno", new Vector2(6.25f, .2f));
        Texto(livro.transform, "Modo de preparo", "Modo de preparo", new Vector2(-155, 205), new Vector2(270, 65), 30, rosa);
        receita.ordem = Texto(livro.transform, "Etapas", "1. Massa na forma\n\n2. Forma no forno\n\n3. Acertar o tempo\n\n4. Macarons prontos", new Vector2(-155, 20), new Vector2(265, 285), 26, rosa);
        Texto(livro.transform, "Sua vez", "Sua vez!", new Vector2(160, 205), new Vector2(245, 65), 30, rosa);
        receita.instrucao = Texto(livro.transform, "Instrução", "Arraste o bowl\npara a forma\ne solte a massa.", new Vector2(160, 50), new Vector2(245, 185), 25, rosa);
        receita.progresso = Texto(livro.transform, "Progresso", "Primeiro, a forma", new Vector2(160, -125), new Vector2(245, 75), 25, tinta);
        Texto(livro.transform, "Carinho", "Cada detalhe\nfaz a diferença.", new Vector2(160, -225), new Vector2(245, 55), 18, rosa);
        var titulos = CanvasMundo("Títulos da cozinha", Vector2.zero);
        Texto(titulos.transform, "Título", "Vamos assar os macarons!", new Vector2(0, 470), new Vector2(1750, 100), 58, tinta);
        Texto(titulos.transform, "Bowl", "Nossa receita", new Vector2(-660, 60), new Vector2(400, 55), 28, tinta);
        Texto(titulos.transform, "Forma", "Forma de macarons", new Vector2(-660, -285), new Vector2(445, 55), 28, tinta);
        Texto(titulos.transform, "Forno", "Forno", new Vector2(-30, -160), new Vector2(350, 55), 28, tinta);
        CriarQte(receita);
        CriarResultado(receita, macaronSprite);
        receita.fade = CriarFade();
        receita.efeitos = receita.gameObject.AddComponent<AudioSource>();
        receita.efeitos.playOnAwake = false; receita.efeitos.volume = .65f;
        receita.somAcerto = Som("Acerto", new[] { 660f, 880f }, .16f);
        receita.somErro = Som("TentarNovamente", new[] { 330f, 280f }, .12f);
        receita.somPronto = Som("ReceitaPronta", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, .13f);
        receita.somForma = Som("Utensilio", new[] { 440f, 560f }, .07f);
        Musica();
        EditorSceneManager.SaveScene(cena, "Assets/Scenes/Cena4.unity");
        CriarCena5(macaronSprite);
        var cenas = EditorBuildSettings.scenes.ToList();
        foreach (var nome in new[] { "Cena4", "Cena5" })
        {
            var path = "Assets/Scenes/" + nome + ".unity";
            var existente = cenas.Find(s => s.path == path);
            if (existente == null) cenas.Add(new EditorBuildSettingsScene(path, true)); else existente.enabled = true;
        }
        EditorBuildSettings.scenes = cenas.ToArray();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/Cena4.unity");
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        Debug.Log("CENA4_SETUP_OK");
    }
    private static void CameraEFundo()
    {
        var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(EnquadramentoReceita)).GetComponent<Camera>();
        camera.tag = "MainCamera"; camera.transform.position = new Vector3(0, 0, -10);
        camera.orthographic = true; camera.orthographicSize = 6;
        camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = new Color(1, .88f, .93f);
        Arte("Fundo", SpriteExistente("Assets/Cena3/Artes/Fundo.png"), Vector2.zero, 21.34f, 12, -10);
    }
    private static void Eventos()
    {
        var sistema = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        sistema.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();
#else
        sistema.AddComponent<StandaloneInputModule>();
#endif
    }
    private static ArrastavelForno Arrastavel(SpriteRenderer arte, ArrastavelForno.Utensilio tipo, FornoReceita receita)
    {
        var area = arte.gameObject.AddComponent<BoxCollider2D>(); area.isTrigger = true;
        area.size = arte.sprite.bounds.size; area.offset = arte.sprite.bounds.center;
        var arraste = arte.gameObject.AddComponent<ArrastavelForno>(); arraste.utensilio = tipo; arraste.receita = receita;
        return arraste;
    }
    private static void CriarQte(FornoReceita receita)
    {
        var canvas = CanvasMundo("Desafio do forno", new Vector2(-2.4f, -3.65f));
        var root = new GameObject("Desafio", typeof(RectTransform), typeof(CanvasGroup)); root.transform.SetParent(canvas.transform, false);
        receita.painelQte = root.GetComponent<CanvasGroup>(); receita.painelQte.alpha = 0;
        receita.tituloQte = Texto(root.transform, "Contagem", "No ponto certo!  0 / 7", new Vector2(0, 77), new Vector2(1100, 55), 31, tinta);
        var sombra = Painel(root.transform, "Contorno do trilho", new Vector2(0, -4), new Vector2(1150, 76), new Color(.81f, .62f, .65f));
        var trilho = Painel(root.transform, "Barra branca", Vector2.zero, new Vector2(1130, 64), new Color(1, .99f, .97f));
        receita.trilho = trilho.rectTransform;
        receita.alvo = Painel(trilho.transform, "Faixa verde", new Vector2(-200, 0), new Vector2(237, 48), new Color(.57f, .77f, .57f)).rectTransform;
        var bola = Painel(trilho.transform, "Bolinha", new Vector2(-545, 0), new Vector2(44, 44), tinta);
        bola.sprite = circulo; receita.bola = bola.rectTransform;
        receita.marcas = new Image[7];
        for (int i = 0; i < 7; i++)
        {
            receita.marcas[i] = Painel(root.transform, "Acerto " + (i + 1), new Vector2(445 + i * 19, 75), new Vector2(13, 13), new Color(.84f, .68f, .72f));
            receita.marcas[i].sprite = circulo;
        }
        receita.confirmarTempo = Botao(root.transform, "Acertar o tempo", "ACERTAR O TEMPO", new Vector2(-220, -100), new Vector2(345, 66), marrom, 25);
        receita.botaoTempo = receita.confirmarTempo.GetComponent<RectTransform>();
        receita.legendaBotao = receita.confirmarTempo.GetComponentInChildren<TMP_Text>();
        receita.retorno = Texto(root.transform, "Feedback", "Clique quando a bolinha passar pela faixa verde.", new Vector2(0, -158), new Vector2(1100, 45), 23, tinta);
        Texto(root.transform, "Teclado", "Você também pode usar Espaço", new Vector2(0, -199), new Vector2(800, 35), 18, tinta);
    }
    private static void CriarResultado(FornoReceita receita, Sprite macaron)
    {
        var canvas = CanvasMundo("Receita pronta", Vector2.zero, 100);
        var root = new GameObject("Janela final", typeof(RectTransform), typeof(CanvasGroup)); root.transform.SetParent(canvas.transform, false);
        receita.janelaFinal = root.GetComponent<CanvasGroup>(); receita.janelaFinal.alpha = 0;
        receita.janelaFinal.interactable = receita.janelaFinal.blocksRaycasts = false;
        var escuro = Painel(root.transform, "Fundo suave", Vector2.zero, new Vector2(2500, 1800), new Color(.31f, .16f, .23f, .52f)); escuro.sprite = null; escuro.raycastTarget = true;
        Painel(root.transform, "Sombra", new Vector2(0, -12), new Vector2(1000, 765), new Color(.56f, .29f, .4f, .6f));
        Painel(root.transform, "Cartão rosa", Vector2.zero, new Vector2(1000, 765), new Color(1, .82f, .88f));
        Painel(root.transform, "Cartão creme", Vector2.zero, new Vector2(950, 715), new Color(1, .97f, .94f));
        Texto(root.transform, "Título", "A receita ficou pronta!", new Vector2(0, 255), new Vector2(840, 95), 55, tinta);
        var doce = Painel(root.transform, "Nosso macaron", new Vector2(0, 65), new Vector2(345, 235), Color.white); doce.sprite = macaron; doce.preserveAspect = true;
        Texto(root.transform, "Pergunta", "Vamos entregar pra cliente?", new Vector2(0, -100), new Vector2(850, 80), 35, tinta);
        receita.entregar = Botao(root.transform, "Entregar para a cliente", "Vamos entregar!", new Vector2(0, -225), new Vector2(460, 88), tinta, 34);
        Texto(root.transform, "Feito com carinho", "Feito com carinho, por Mikaela", new Vector2(0, -307), new Vector2(820, 45), 22, rosa);
    }
    private static void CriarCena5(Sprite macaron)
    {
        if (File.Exists("Assets/Scenes/Cena5.unity")) return;
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CameraEFundo();
        Arte("Macarons para a cliente", macaron, new Vector2(-3.9f, .1f), 5.3f, 3.9f, 3);
        Arte("Caderno", SpriteExistente("Assets/Cena3/Artes/livro.jpeg"), new Vector2(5.4f, 0), 7.4f, 5.8f, 0);
        var canvas = CanvasMundo("Entrega", Vector2.zero);
        Texto(canvas.transform, "Título", "Vamos entregar para a cliente!", new Vector2(0, 470), new Vector2(1750, 100), 58, tinta);
        Texto(canvas.transform, "Pedido", "Pedido pronto!", new Vector2(370, 150), new Vector2(270, 110), 34, rosa);
        Texto(canvas.transform, "Receita", "Macarons\nfeitos com\nmuito carinho.", new Vector2(370, -50), new Vector2(270, 220), 27, rosa);
        Texto(canvas.transform, "Cliente", "A cliente\nestá esperando", new Vector2(710, 100), new Vector2(270, 150), 32, tinta);
        Texto(canvas.transform, "Chegada", "Tudo pronto\npara a entrega!", new Vector2(710, -95), new Vector2(270, 145), 26, rosa);
        CriarFade(); Musica();
        EditorSceneManager.SaveScene(cena, "Assets/Scenes/Cena5.unity");
    }
    private static SpriteRenderer Arte(string nome, Sprite sprite, Vector2 pos, float largura, float altura, int ordem)
    {
        var arte = new GameObject(nome).AddComponent<SpriteRenderer>(); arte.sprite = sprite;
        arte.transform.position = new Vector3(pos.x, pos.y, 0);
        arte.transform.localScale = new Vector3(largura / sprite.bounds.size.x, altura / sprite.bounds.size.y, 1);
        arte.sortingOrder = ordem; return arte;
    }
    private static Canvas CanvasMundo(string nome, Vector2 pos, int ordem = 30)
    {
        var obj = new GameObject(nome, typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        obj.transform.position = new Vector3(pos.x, pos.y, -1); obj.transform.localScale = Vector3.one * .01f;
        var canvas = obj.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace; canvas.sortingOrder = ordem; canvas.worldCamera = Camera.main;
        ((RectTransform)obj.transform).sizeDelta = new Vector2(1920, 1080);
        return canvas;
    }
    private static TMP_Text Texto(Transform pai, string nome, string texto, Vector2 pos, Vector2 tamanho, float size, Color cor)
    {
        var obj = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI)); obj.transform.SetParent(pai, false);
        var rect = (RectTransform)obj.transform; rect.anchoredPosition = pos; rect.sizeDelta = tamanho;
        var tmp = obj.GetComponent<TextMeshProUGUI>(); tmp.font = fonte; tmp.text = texto; tmp.fontSize = size; tmp.color = cor;
        tmp.alignment = TextAlignmentOptions.Center; tmp.raycastTarget = false; tmp.textWrappingMode = TextWrappingModes.Normal;
        return tmp;
    }
    private static Image Painel(Transform pai, string nome, Vector2 pos, Vector2 tamanho, Color cor)
    {
        var obj = new GameObject(nome, typeof(RectTransform), typeof(Image)); obj.transform.SetParent(pai, false);
        var img = obj.GetComponent<Image>(); img.rectTransform.anchoredPosition = pos; img.rectTransform.sizeDelta = tamanho;
        img.sprite = redondo; img.type = Image.Type.Sliced; img.color = cor; img.raycastTarget = false;
        return img;
    }
    private static Button Botao(Transform pai, string nome, string texto, Vector2 pos, Vector2 tamanho, Color cor, float size)
    {
        var imagem = Painel(pai, nome, pos, tamanho, Color.white); imagem.raycastTarget = true;
        var botao = imagem.gameObject.AddComponent<Button>(); botao.targetGraphic = imagem;
        var cores = botao.colors; cores.normalColor = cor; cores.highlightedColor = Color.Lerp(cor, Color.white, .17f);
        cores.pressedColor = Color.Lerp(cor, Color.black, .15f); cores.selectedColor = cor; cores.disabledColor = new Color(.76f, .66f, .68f); cores.fadeDuration = .1f;
        botao.colors = cores; botao.navigation = new Navigation { mode = Navigation.Mode.None };
        Texto(botao.transform, "Legenda", texto, Vector2.zero, tamanho - new Vector2(25, 10), size, new Color(1, .97f, .94f));
        return botao;
    }
    private static ReceitaFade CriarFade()
    {
        var obj = new GameObject("FadeReceita", typeof(RectTransform), typeof(Canvas), typeof(CanvasGroup), typeof(ReceitaFade));
        var canvas = obj.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 1000;
        var grupo = obj.GetComponent<CanvasGroup>(); grupo.alpha = 0; grupo.blocksRaycasts = false;
        var painel = new GameObject("Painel", typeof(RectTransform), typeof(Image)); painel.transform.SetParent(obj.transform, false);
        var rect = (RectTransform)painel.transform; rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
        painel.GetComponent<Image>().color = new Color(.11f, .065f, .085f);
        return obj.GetComponent<ReceitaFade>();
    }
    private static void Musica()
    {
        var audio = new GameObject("Música da receita").AddComponent<AudioSource>();
        audio.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Menu/Audio/zephiramusic-lofi-relax-582283.mp3");
        audio.loop = true; audio.playOnAwake = true; audio.volume = .18f;
    }
    private static Sprite SpriteExistente(string path) { return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().First(); }
    private static Sprite Importar(string nome)
    {
        string path = "Assets/Cena4/Artes/" + nome + ".png";
        if (!File.Exists(path)) throw new FileNotFoundException("Arte necessária: " + path);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path); importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single; importer.alphaIsTransparency = true;
        importer.isReadable = true; importer.textureCompression = TextureImporterCompression.Uncompressed; importer.maxTextureSize = 2048; importer.SaveAndReimport();
        // Recorte do sprite no importador: a imagem original e sua transparência ficam intactas.
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path); var pixels = tex.GetPixels32();
        int minX = tex.width, minY = tex.height, maxX = 0, maxY = 0;
        for (int y = 0; y < tex.height; y++) for (int x = 0; x < tex.width; x++)
        {
            if (pixels[y * tex.width + x].a < 24) continue;
            minX = Math.Min(minX, x); minY = Math.Min(minY, y); maxX = Math.Max(maxX, x); maxY = Math.Max(maxY, y);
        }
        var sprite = Sprite.Create(tex, new Rect(minX, minY, maxX - minX + 1, maxY - minY + 1), new Vector2(.5f, .5f), 100);
        var assetPath = "Assets/Cena4/Artes/" + nome + "Sprite.asset";
        var anterior = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (anterior == null) { AssetDatabase.CreateAsset(sprite, assetPath); return sprite; }
        UnityEngine.Object.DestroyImmediate(sprite); return anterior;
    }
    private static Sprite FormaUI(string nome, bool bolinha)
    {
        var path = "Assets/Cena4/Artes/" + nome + ".png";
        if (!File.Exists(path))
        {
            var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
            for (int y = 0; y < 128; y++) for (int x = 0; x < 128; x++)
            {
                float px = Mathf.Abs(x + .5f - 64), py = Mathf.Abs(y + .5f - 64);
                float distance = bolinha ? Mathf.Sqrt(px * px + py * py) - 62 : new Vector2(Mathf.Max(px - 40, 0), Mathf.Max(py - 40, 0)).magnitude - 23;
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(.5f - distance)));
            }
            tex.Apply(); File.WriteAllBytes(path, tex.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(tex);
        }
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path); importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single; importer.alphaIsTransparency = true; importer.spritePixelsPerUnit = 100;
        importer.spriteBorder = bolinha ? Vector4.zero : new Vector4(28, 28, 28, 28); importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    private static AudioClip Som(string nome, float[] notas, float duracao)
    {
        var path = "Assets/Cena4/Audio/" + nome + ".wav";
        if (!File.Exists(path))
        {
            const int hz = 22050; int porNota = (int)(hz * duracao), total = porNota * notas.Length;
            using (var writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + total * 2);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16); writer.Write((short)1); writer.Write((short)1);
                writer.Write(hz); writer.Write(hz * 2); writer.Write((short)2); writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(total * 2);
                for (int i = 0; i < total; i++)
                {
                    int local = i % porNota; float t = local / (float)hz;
                    float env = Mathf.Min(1, local / (hz * .008f)) * Mathf.Exp(-t * 18) * Mathf.Clamp01((porNota - local) / (hz * .025f));
                    float onda = Mathf.Sin(2 * Mathf.PI * notas[i / porNota] * t);
                    writer.Write((short)(onda * env * 5500));
                }
            }
        }
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }
}
