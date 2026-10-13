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
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

public static class Cena1DialogoSetup
{
    private const string artes = "Assets/Cena1/ArtesCena1/";
    private const string novas = "Assets/Cena1/ArtesCutscene/";
    private static TMP_FontAsset fonte;
    private static Sprite redondo, bolinha, retrato, sorrindo, caixa, lembranca, carta, padaria, balcao, cozinha;
    private static Material cinza;
    private static readonly Color tinta = new Color(.40f, .20f, .34f);
    private static readonly Color rosa = new Color(.75f, .32f, .52f);
    [MenuItem("Mikaela/Configurar Cena1 e CenaDialogo %#F5")]
    public static void Configurar()
    {
        if (EditorApplication.isPlaying) return;
        Directory.CreateDirectory("QA"); Directory.CreateDirectory("Assets/Cena1/Audio");
        if (!File.Exists("QA/Cena1-antes.unity")) File.Copy("Assets/Scenes/Cena1.unity", "QA/Cena1-antes.unity");
        fonte = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath("0ccb41a23460e7644b46dc4a1dd55a3a"));
        redondo = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Cena4/Artes/PainelArredondado.png");
        bolinha = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Cena4/Artes/Bolinha.png");
        retrato = Recortar(artes + "MikaelaSemFundo.png", "MikaelaRetrato");
        sorrindo = Recortar(artes + "Design sem nome (2).png", "MikaelaSorrindo");
        caixa = Recortar(artes + "BalaoDeFala.png", "CaixaDialogo");
        lembranca = Recortar(novas + "LembrancaComMae.png", "Lembranca");
        carta = Recortar(novas + "CartaConvite.png", "Carta");
        padaria = Recortar(artes + "fundo_padaria.jpeg", "Padaria");
        balcao = Recortar(artes + "balcãore.jpg", "Balcao");
        cozinha = Recortar(artes + "Cozinha.jpg", "Cozinha");
        cinza = AssetDatabase.LoadAssetAtPath<Material>(novas + "LembrancaCinza.mat");
        if (cinza == null) { cinza = new Material(Shader.Find("Mikaela/LembrancaCinzaUI")); AssetDatabase.CreateAsset(cinza, novas + "LembrancaCinza.mat"); }
        CriarCena(true); CriarCena(false);
        var cenas = EditorBuildSettings.scenes.ToList();
        string path = "Assets/Scenes/CenaDialogo.unity";
        if (!cenas.Any(c => c.path == path))
        {
            int indice = cenas.FindIndex(c => c.path == "Assets/Scenes/Cena1.unity");
            cenas.Insert(indice + 1, new EditorBuildSettingsScene(path, true));
        }
        EditorBuildSettings.scenes = cenas.Select(c => new EditorBuildSettingsScene(c.path, c.path == path || c.path == "Assets/Scenes/Cena1.unity" || c.enabled)).ToArray();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/Cena1.unity");
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        Debug.Log("CENA1_DIALOGO_SETUP_OK");
    }
    private static void CriarCena(bool historia)
    {
        var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); camera.tag = "MainCamera";
        camera.transform.position = new Vector3(0, 0, -10);
        var cam = camera.GetComponent<Camera>(); cam.orthographic = true; cam.orthographicSize = 5.4f;
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
        camera.AddComponent<EnquadramentoReceita>();
        // O enquadramento das receitas usa altura 12; aqui a área da história é 1920 x 1080.
        UnityEngine.Object.DestroyImmediate(camera.GetComponent<EnquadramentoReceita>());
        camera.AddComponent<EnquadramentoDialogo>();
        var eventos = new GameObject("EventSystem", typeof(EventSystem)); eventos.SetActive(false);
#if ENABLE_INPUT_SYSTEM
        var modulo = eventos.AddComponent<InputSystemUIInputModule>();
        var acoes = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
        modulo.actionsAsset = acoes;
        modulo.point = InputActionReference.Create(acoes.FindAction("UI/Point", true));
        modulo.leftClick = InputActionReference.Create(acoes.FindAction("UI/Click", true));
        modulo.move = InputActionReference.Create(acoes.FindAction("UI/Navigate", true));
        modulo.submit = InputActionReference.Create(acoes.FindAction("UI/Submit", true));
        modulo.cancel = InputActionReference.Create(acoes.FindAction("UI/Cancel", true));
        modulo.scrollWheel = InputActionReference.Create(acoes.FindAction("UI/ScrollWheel", true));
#else
        eventos.AddComponent<StandaloneInputModule>();
#endif
        eventos.SetActive(true);
        var tela = Canvas("Cutscene", 0);
        var d = new GameObject(historia ? "História da Mikaela" : "Primeiro pedido").AddComponent<DialogoCutscene>();
        d.terminarComCarta = historia; d.proximaCena = historia ? "CenaDialogo" : "Cena2";
        d.materialMemoria = cinza;
        Imagem(tela.transform, "Tela preta", null, Vector2.zero, new Vector2(2500, 1500), Color.black);
        d.fundo = Imagem(tela.transform, "Fundo original da padaria", historia ? padaria : balcao, Vector2.zero, new Vector2(1920, 1080), Color.white);
        // Um botão invisível recebe clique em toda a cena. Artes e texto não interceptam a entrada.
        d.avancar = Botao(tela.transform, "Avançar diálogo", "", Vector2.zero, new Vector2(2500, 1500), Color.clear, 1);
        d.memoria = Imagem(tela.transform, "Lembrança de infância", lembranca, new Vector2(-330, 160), new Vector2(880, 535), Color.white); d.memoria.preserveAspect = true;
        d.memoria.enabled = historia;
        d.mikaela = Imagem(tela.transform, "Mikaela", historia ? retrato : sorrindo, new Vector2(620, 110), new Vector2(570, 760), Color.white); d.mikaela.preserveAspect = true;
        d.cliente = CriarSilhueta(tela.transform); d.cliente.enabled = !historia;
        foreach (var parte in d.cliente.GetComponentsInChildren<Image>()) parte.enabled = !historia;
        var etiqueta = Imagem(tela.transform, "Faixa de capítulo", redondo, new Vector2(0, 485), new Vector2(770, 55), new Color(1, .93f, .97f, .92f)); etiqueta.type = Image.Type.Sliced;
        d.capitulo = Texto(tela.transform, "Capítulo", historia ? "Um pouquinho da minha história" : "O primeiro pedido • Padaria reaberta", new Vector2(0, 485), new Vector2(740, 48), 27, tinta);
        var dialogo = Grupo(tela.transform, "Caixa de diálogo"); d.painelDialogo = dialogo;
        Imagem(dialogo.transform, "Balão original com asinhas", caixa, new Vector2(0, -250), new Vector2(1760, 546), Color.white);
        d.nome = Texto(dialogo.transform, "Quem fala", "Mikaela", new Vector2(-560, -69), new Vector2(485, 82), 39, tinta);
        d.texto = Texto(dialogo.transform, "Fala", "", new Vector2(0, -295), new Vector2(1510, 210), 38, tinta);
        d.texto.alignment = TextAlignmentOptions.TopLeft; d.texto.lineSpacing = 6;
        d.dica = Texto(dialogo.transform, "Próximo", "Clique para continuar  ›", new Vector2(460, -466), new Vector2(610, 43), 24, tinta);
        d.contador = Texto(dialogo.transform, "Página", "01 / 06", new Vector2(-640, -466), new Vector2(180, 43), 24, tinta);
        var falas = historia ? Historia() : Atendimento(); d.falas = falas;
        d.texto.text = falas[0].texto;
        CriarConvite(d, tela.transform);
        d.cortina = Grupo(tela.transform, "Fade entre lembranças");
        Imagem(d.cortina.transform, "Cortina preta", null, Vector2.zero, new Vector2(2500, 1500), Color.black);
        d.cortina.alpha = 0; d.cortina.blocksRaycasts = d.cortina.interactable = false;
        var fadeCanvas = Canvas("Fade de entrada e saída", 1000);
        var fade = Grupo(fadeCanvas.transform, "Fade"); fade.alpha = 0; fade.blocksRaycasts = false;
        Imagem(fade.transform, "Preto", null, Vector2.zero, new Vector2(2500, 1500), Color.black).raycastTarget = true;
        d.fade = fade.gameObject.AddComponent<ReceitaFade>(); d.fade.duracao = .7f;
        d.efeitos = d.gameObject.AddComponent<AudioSource>(); d.efeitos.playOnAwake = false; d.efeitos.volume = .45f;
        d.somLetra = Som("VozSuave", new[] { 580f }, .036f);
        d.somPagina = Som("VirarPagina", new[] { 740f, 620f }, .045f);
        d.somPapel = Som("AbrirCarta", new[] { 380f, 460f, 540f }, .09f);
        d.somAceitar = Som("NovoComeco", new[] { 523.25f, 659.25f, 783.99f }, .15f);
        d.musica = new GameObject("Música suave da padaria").AddComponent<AudioSource>();
        d.musica.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Menu/Audio/zephiramusic-lofi-relax-582283.mp3");
        d.musica.loop = d.musica.playOnAwake = true; d.musica.volume = .12f;
        EditorSceneManager.SaveScene(cena, "Assets/Scenes/" + (historia ? "Cena1" : "CenaDialogo") + ".unity");
    }
    private static DialogoCutscene.Fala[] Historia()
    {
        return new[] {
            Fala("Mikaela", "Desde pequena, eu adorava ajudar minha mãe a cozinhar. Era meu hobby favorito... Mas o melhor de tudo era passar aquele tempo com ela. Cada receita guardava um pedacinho de nós duas.", padaria, retrato, lembranca: true),
            Fala("Mikaela", "Minha mãe tinha uma padaria conhecida por todo o bairro. O cheirinho de pão quentinho e o carinho dela faziam as pessoas se sentirem em casa. Para mim, aquele lugar era o mundo inteiro.", padaria, retrato, cinza: true),
            Fala("Mikaela", "Na adolescência, comecei a ajudá-la na padaria de verdade. Entre uma fornada e outra, ela me ensinava que o ingrediente mais importante era o carinho. Eu achava que teríamos muitos anos assim...", preto: true),
            Fala("Mikaela", "Mas minha mãe adoeceu. Eu fiquei ao lado dela enquanto pude... Até que chegou o dia em que precisei me despedir. A cozinha ficou em silêncio. E eu senti tanta falta da voz dela.", preto: true),
            Fala("Mikaela", "A padaria fechou. Os pesadelos começaram, e aquelas memórias tão importantes, construídas com minha mãe, pareciam escapar de mim. Eu tinha medo de esquecer o que ainda nos mantinha juntas.", preto: true, pausa: true),
            Fala("Mikaela", "Até que, um dia, uma carta chegou: um convite para trabalhar na reabertura da padaria e continuar o legado da minha mãe. Meu coração voltou a encontrar um caminho. Eu sabia que queria aceitar.", padaria, sorrindo)
        };
    }
    private static DialogoCutscene.Fala[] Atendimento()
    {
        return new[] {
            Fala("Cliente", "Olá! Bom dia! Fiquei sabendo que a padaria reabriu depois de tanto tempo fechada. Eu estava com saudade deste lugar.", balcao, sorrindo, cliente: true),
            Fala("Cliente", "Foi aqui que tive meu primeiro encontro com meu marido. Hoje viemos juntos relembrar os velhos tempos... Algumas lembranças ficam ainda mais doces quando a gente volta, não é?", balcao, sorrindo, cliente: true),
            Fala("Cliente", "Gostaria de macarons para hoje, por favor! Quero dividir com ele um pouquinho desse carinho que sempre encontrei aqui.", balcao, sorrindo, cliente: true),
            Fala("Mikaela", "Fico muito feliz em saber disso! Esta padaria sempre cuidou de seus clientes com carinho. Saber que ela faz parte da história de vocês significa muito para mim.", balcao, sorrindo),
            Fala("Mikaela", "Pode deixar, vou preparar seu pedido. Espero que nossos macarons tornem esse reencontro ainda mais especial!", balcao, sorrindo),
            Fala("Mikaela", "Certo... Meu primeiro pedido desde a reabertura. Um passo de cada vez, do jeitinho que minha mãe me ensinou. Vamos colocar a mão na massa!", cozinha, sorrindo)
        };
    }
    private static DialogoCutscene.Fala Fala(string pessoa, string texto, Sprite fundo = null, Sprite retrato = null, bool preto = false, bool lembranca = false, bool cliente = false, bool cinza = false, bool pausa = false)
    { return new DialogoCutscene.Fala { pessoa = pessoa, texto = texto, fundo = fundo, retrato = retrato, preto = preto, lembranca = lembranca, cliente = cliente, pretoEBranco = cinza, pausaDramatica = pausa }; }
    private static void CriarConvite(DialogoCutscene d, Transform tela)
    {
        d.convite = Grupo(tela, "Uma carta para Mikaela");
        Imagem(d.convite.transform, "Fundo da carta", null, Vector2.zero, new Vector2(2500, 1500), new Color(.07f, .07f, .07f));
        Texto(d.convite.transform, "Título", "Uma carta para Mikaela", new Vector2(0, 425), new Vector2(1100, 80), 48, Color.white);
        var mini = Imagem(d.convite.transform, "Envelope", carta, new Vector2(0, 50), new Vector2(430, 540), Color.white); mini.preserveAspect = true;
        Texto(d.convite.transform, "Destinatária", "Para Mikaela,\ncom carinho.", new Vector2(0, 115), new Vector2(280, 180), 33, new Color(.3f, .3f, .3f));
        d.abrirCarta = Botao(d.convite.transform, "Abrir convite", "Abrir a carta", new Vector2(0, -320), new Vector2(490, 80), new Color(.92f, .92f, .92f), 33, new Color(.25f, .25f, .25f));
        d.cartaAberta = Grupo(d.convite.transform, "Convite aberto");
        Imagem(d.cartaAberta.transform, "Cobrir envelope fechado", null, Vector2.zero, new Vector2(2500, 1500), new Color(.07f, .07f, .07f));
        var papel = new GameObject("Papel e texto", typeof(RectTransform)); papel.transform.SetParent(d.cartaAberta.transform, false);
        d.papel = papel.GetComponent<RectTransform>(); d.papel.sizeDelta = new Vector2(800, 1000);
        var folha = Imagem(papel.transform, "Arte da carta", carta, new Vector2(0, 55), new Vector2(735, 880), Color.white); folha.preserveAspect = true;
        Texto(papel.transform, "Convite", "Um convite para recomeçar", new Vector2(0, 382), new Vector2(610, 80), 37, new Color(.24f, .24f, .24f));
        var corpo = Texto(papel.transform, "Texto da carta", "Querida Mikaela,\n\nQueremos reabrir a padaria de sua mãe. Convidamos você para trabalhar conosco e retomar as receitas que vocês criaram juntas.\n\nSeu talento pode devolver vida e carinho a este lugar.\n\nVocê aceita continuar esse legado?", new Vector2(0, 100), new Vector2(535, 435), 26, new Color(.3f, .3f, .3f));
        corpo.alignment = TextAlignmentOptions.TopLeft; corpo.lineSpacing = 5;
        Texto(papel.transform, "Assinatura", "Com carinho,\na equipe da padaria", new Vector2(0, -170), new Vector2(550, 90), 27, new Color(.35f, .35f, .35f));
        d.aceitar = Botao(d.cartaAberta.transform, "Aceitar contratação", "Aceitar e reabrir a padaria", new Vector2(0, -460), new Vector2(710, 76), new Color(.93f, .93f, .93f), 32, new Color(.2f, .2f, .2f));
        d.convite.alpha = d.cartaAberta.alpha = 0;
        d.convite.blocksRaycasts = d.convite.interactable = d.cartaAberta.blocksRaycasts = d.cartaAberta.interactable = false;
        d.aceitar.interactable = false;
    }
    private static Image CriarSilhueta(Transform pai)
    {
        // Silhueta simples, desenhada com formas: não substitui nenhuma arte da personagem.
        var torso = Imagem(pai, "Cliente • silhueta", bolinha, new Vector2(-615, 50), new Vector2(460, 590), Color.black);
        var cabeca = Imagem(torso.transform, "Cabeça", bolinha, new Vector2(0, 310), new Vector2(225, 260), Color.black);
        var pescoco = Imagem(torso.transform, "Pescoço", redondo, new Vector2(0, 205), new Vector2(100, 135), Color.black); pescoco.type = Image.Type.Sliced;
        // Os filhos recebem a mesma cor e são ocultados junto com o retrato.
        torso.gameObject.AddComponent<SilhuetaDialogo>();
        return torso;
    }
    private static Canvas Canvas(string nome, int ordem)
    {
        var obj = new GameObject(nome, typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        var c = obj.GetComponent<Canvas>(); c.renderMode = RenderMode.WorldSpace; c.worldCamera = Camera.main; c.sortingOrder = ordem;
        obj.GetComponent<RectTransform>().sizeDelta = new Vector2(1920, 1080); obj.transform.localScale = Vector3.one * .01f;
        obj.transform.position = new Vector3(0, 0, -1); return c;
    }
    private static CanvasGroup Grupo(Transform pai, string nome)
    {
        var g = new GameObject(nome, typeof(RectTransform), typeof(CanvasGroup)); g.transform.SetParent(pai, false);
        g.GetComponent<RectTransform>().sizeDelta = new Vector2(1920, 1080);
        var c = g.GetComponent<CanvasGroup>(); c.blocksRaycasts = c.interactable = false; return c;
    }
    private static Image Imagem(Transform pai, string nome, Sprite sprite, Vector2 pos, Vector2 tamanho, Color cor)
    {
        var obj = new GameObject(nome, typeof(RectTransform), typeof(Image)); obj.transform.SetParent(pai, false);
        var rt = obj.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = tamanho;
        var i = obj.GetComponent<Image>(); i.sprite = sprite; i.color = cor; i.raycastTarget = false; return i;
    }
    private static TMP_Text Texto(Transform pai, string nome, string conteudo, Vector2 pos, Vector2 tamanho, float tamanhoFonte, Color cor)
    {
        var obj = new GameObject(nome, typeof(RectTransform), typeof(TextMeshProUGUI)); obj.transform.SetParent(pai, false);
        var rt = obj.GetComponent<RectTransform>(); rt.anchoredPosition = pos; rt.sizeDelta = tamanho;
        var t = obj.GetComponent<TextMeshProUGUI>(); t.font = fonte; t.fontSize = tamanhoFonte; t.text = conteudo;
        t.color = cor; t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false; t.textWrappingMode = TextWrappingModes.Normal;
        return t;
    }
    private static Button Botao(Transform pai, string nome, string rotulo, Vector2 pos, Vector2 tamanho, Color cor, float tamanhoFonte, Color? tintaBotao = null)
    {
        var image = Imagem(pai, nome, redondo, pos, tamanho, cor); image.type = Image.Type.Sliced; image.raycastTarget = true;
        var b = image.gameObject.AddComponent<Button>(); b.targetGraphic = image; b.navigation = new Navigation { mode = Navigation.Mode.None };
        var cores = b.colors;
        bool neutro = Mathf.Approximately(cor.r, cor.g) && Mathf.Approximately(cor.g, cor.b);
        cores.highlightedColor = neutro ? Color.white : new Color(1, .95f, .98f);
        cores.pressedColor = neutro ? new Color(.8f, .8f, .8f) : new Color(.85f, .77f, .81f);
        cores.disabledColor = new Color(.65f, .65f, .65f); b.colors = cores;
        Texto(image.transform, "Rótulo", rotulo, Vector2.zero, tamanho - new Vector2(30, 5), tamanhoFonte, tintaBotao ?? tinta); return b;
    }
    private static Sprite Recortar(string path, string nome)
    {
        var asset = novas + nome + "Sprite.asset";
        var existente = AssetDatabase.LoadAssetAtPath<Sprite>(asset); if (existente != null) return existente;
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path); imp.isReadable = true; imp.maxTextureSize = 2048;
        imp.textureCompression = TextureImporterCompression.Uncompressed; imp.SaveAndReimport();
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path); var pixels = tex.GetPixels32();
        int x0 = tex.width, y0 = tex.height, x1 = 0, y1 = 0;
        for (int y = 0; y < tex.height; y++) for (int x = 0; x < tex.width; x++)
        { if (pixels[y * tex.width + x].a < 24) continue; x0 = Math.Min(x0, x); y0 = Math.Min(y0, y); x1 = Math.Max(x1, x); y1 = Math.Max(y1, y); }
        var sprite = Sprite.Create(tex, new Rect(x0, y0, x1 - x0 + 1, y1 - y0 + 1), new Vector2(.5f, .5f), 100);
        AssetDatabase.CreateAsset(sprite, asset); return sprite;
    }
    private static AudioClip Som(string nome, float[] notas, float duracao)
    {
        string path = "Assets/Cena1/Audio/" + nome + ".wav";
        if (!File.Exists(path))
        {
            const int hz = 22050; int porNota = (int)(hz * duracao), total = porNota * notas.Length;
            using (var w = new BinaryWriter(File.Create(path)))
            {
                w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + total * 2); w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(hz); w.Write(hz * 2); w.Write((short)2); w.Write((short)16);
                w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(total * 2);
                for (int i = 0; i < total; i++)
                {
                    int k = i % porNota; float t = k / (float)hz;
                    float env = Mathf.Clamp01(k / (hz * .005f)) * Mathf.Clamp01((porNota - k) / (hz * .012f)) * Mathf.Exp(-t * 18);
                    w.Write((short)(Mathf.Sin(2 * Mathf.PI * notas[i / porNota] * t) * env * 3600));
                }
            }
        }
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport); return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }
}
