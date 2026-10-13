using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
public static class Cena4SmokeCheck
{
    private static int passo, erros;
    private static double inicio, aguardar;
    private static FornoReceita receita;
    private static float ultimoCentro, ultimaVelocidade;
    private const string relatorio = "QA/Cena4-resultado.txt";
    static Cena4SmokeCheck() { EditorApplication.update += Atualizar; }
    [MenuItem("Mikaela/Testar Cena4")]
    public static void Testar()
    {
        if (EditorApplication.isPlaying) return;
        EditorSceneManager.OpenScene("Assets/Scenes/Cena4.unity");
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        passo = erros = 0; inicio = 0;
        SessionState.SetBool("Cena4Smoke", true);
        EditorApplication.isPlaying = true;
    }
    private static void Checar(bool ok, string texto)
    {
        if (!ok) throw new Exception(texto);
        File.AppendAllText(relatorio, "PASS: " + texto + "\n");
    }
    private static void Atualizar()
    {
        if (!SessionState.GetBool("Cena4Smoke", false) || !EditorApplication.isPlaying || EditorApplication.isCompiling) return;
        try
        {
            double agora = EditorApplication.timeSinceStartup;
            if (inicio == 0)
            {
                inicio = agora; aguardar = agora + 1.5;
                File.WriteAllText(relatorio, "Validação da Cena4 em Play Mode\n");
                Time.timeScale = 0;
            }
            if (agora - inicio > 60) throw new Exception("Timeout no fluxo do forno");
            if (agora < aguardar) return;
            if (passo == 0)
            {
                receita = UnityEngine.Object.FindFirstObjectByType<FornoReceita>();
                Checar(receita != null && !receita.fade.EmTransicao, "Fade inicial termina mesmo com tempo pausado");
                Checar(receita.instrucao.font.name.Contains("Chewy"), "Mesma fonte da Cena2");
                Capturar("QA/Cena4-inicio.png");
                receita.confirmarTempo.onClick.Invoke(); receita.entregar.onClick.Invoke();
                Checar(receita.Acertos == 0 && SceneManager.GetActiveScene().name == "Cena4", "QTE e entrega bloqueados antes da preparação");
                Checar(!receita.TentarSoltar(receita.forma, receita.entradaForno.bounds.center), "Forma vazia não entra no forno");
                Checar(!receita.TentarSoltar(receita.bowl, new Vector2(50, 50)), "Soltura fora da forma não avança");
                Arrastar(receita.bowl.transform.position, receita.forma.transform.position);
                Checar(receita.bowl.Entregue && receita.Ocupada, "Arraste real do bowl inicia o despejo");
                Checar(!receita.TentarSoltar(receita.bowl, receita.forma.transform.position), "Despejo não duplica");
                passo = 1; aguardar = agora + 1.3;
            }
            else if (passo == 1)
            {
                Checar(receita.EtapaAtual == FornoReceita.Etapa.LevarAoForno && !receita.Ocupada, "Despejo termina sem depender do timeScale");
                Checar(receita.porcoes.All(p => p.color.a == 1) && receita.massaBowl.color.a < .1f, "Massa sai do bowl e preenche a forma");
                Checar(receita.instrucao.text.Contains("porta"), "Caderno instrui a levar a forma ao forno");
                Capturar("QA/Cena4-forma.png");
                Checar(!receita.TentarSoltar(receita.forma, new Vector2(50, 50)), "Soltura da forma fora do forno não avança");
                Arrastar(receita.forma.transform.position, receita.entradaForno.bounds.center);
                Checar(receita.forma.Entregue, "Arraste real da forma é aceito no forno");
                passo = 2; aguardar = agora + 1.1;
            }
            else if (passo == 2)
            {
                if (!receita.PodeAcertarTempo) return;
                Checar(receita.EtapaAtual == FornoReceita.Etapa.Assar && receita.painelQte.interactable, "QTE só aparece depois da forma entrar");
                // Espera a bolinha sair do alvo para testar um erro.
                if (Mathf.Abs(receita.bola.anchoredPosition.x - receita.alvo.anchoredPosition.x) <= receita.alvo.rect.width * .5f + 12) return;
                receita.confirmarTempo.onClick.Invoke();
                Checar(receita.Acertos == 0 && receita.retorno.text.Contains("Quase"), "Erro informa nova tentativa e mantém o progresso");
                Capturar("QA/Cena4-qte.png");
                passo = 3; aguardar = agora + .5;
            }
            else if (passo == 3)
            {
                if (!receita.PodeAcertarTempo || !DentroDoAlvo()) return;
                int antes = receita.Acertos;
                ultimoCentro = receita.CentroAlvo; ultimaVelocidade = receita.Velocidade;
                Checar(BotaoVisivel(receita.confirmarTempo.gameObject), "Botão marrom recebe raycast na rodada " + (antes + 1));
                receita.confirmarTempo.onClick.Invoke();
                Checar(receita.Acertos == antes + 1, "Acerto dentro da faixa verde na rodada " + (antes + 1));
                receita.confirmarTempo.onClick.Invoke();
                Checar(receita.Acertos == antes + 1, "Clique repetido não duplica o acerto");
                if (receita.Acertos < 7)
                {
                    Checar(receita.CentroAlvo != ultimoCentro && receita.Velocidade != ultimaVelocidade, "Alvo e velocidade alternam após o acerto");
                    aguardar = agora + .55;
                }
                else { passo = 4; aguardar = agora + 2.5; }
            }
            else if (passo == 4)
            {
                Checar(receita.EtapaAtual == FornoReceita.Etapa.Pronto && receita.Acertos == 7, "Receita exige exatamente sete acertos");
                Checar(receita.resultado.gameObject.activeSelf && receita.janelaFinal.alpha == 1 && receita.janelaFinal.interactable, "Macaron e tela final aparecem com animação");
                Checar(receita.painelQte.alpha == 0 && !receita.painelQte.blocksRaycasts, "QTE concluído libera a interface");
                Checar(BotaoVisivel(receita.entregar.gameObject), "Botão de entrega recebe cliques na janela final");
                Capturar("QA/Cena4-pronta.png");
                receita.entregar.onClick.Invoke();
                Checar(receita.fade.EmTransicao && !receita.entregar.interactable, "Entrega inicia fade e bloqueia clique duplicado");
                passo = 5; aguardar = agora + 2.2;
            }
            else if (passo == 5)
            {
                Checar(SceneManager.GetActiveScene().name == "Cena5", "Botão de entrega carrega Cena5");
                var fade = UnityEngine.Object.FindFirstObjectByType<ReceitaFade>();
                Checar(!fade.EmTransicao && !fade.GetComponent<CanvasGroup>().blocksRaycasts && Time.timeScale == 1, "Cena5 termina fade, libera tela e restaura o tempo");
                Capturar("QA/Cena5-chegada.png");
                SessionState.SetBool("Cena4Smoke", false);
                EditorApplication.isPlaying = false;
                Debug.Log("CENA4_SMOKE_OK");
            }
        }
        catch (Exception ex)
        {
            erros++; File.AppendAllText(relatorio, "FAIL: " + ex + "\n");
            SessionState.SetBool("Cena4Smoke", false); Time.timeScale = 1;
            EditorApplication.isPlaying = false; Debug.LogException(ex);
        }
    }
    private static bool DentroDoAlvo() => Mathf.Abs(receita.bola.anchoredPosition.x - receita.alvo.anchoredPosition.x) < receita.alvo.rect.width * .5f - 10;
    private static bool BotaoVisivel(GameObject botao)
    {
        Canvas.ForceUpdateCanvases();
        var centro = Camera.main.WorldToScreenPoint(botao.transform.position);
        var evento = new PointerEventData(EventSystem.current) { position = centro };
        var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(evento, hits);
        return hits.Count > 0 && hits[0].gameObject == botao;
    }
    private static void Arrastar(Vector2 inicio, Vector2 fim)
    {
#if ENABLE_INPUT_SYSTEM
        MouseNoMundo(inicio, false); MouseNoMundo(inicio, true); MouseNoMundo(fim, true); MouseNoMundo(fim, false);
#else
        throw new Exception("Verificação de entrada requer Input System");
#endif
    }
#if ENABLE_INPUT_SYSTEM
    private static void MouseNoMundo(Vector2 ponto, bool pressionado)
    {
        InputSystem.QueueStateEvent(Mouse.current, new MouseState { position = Camera.main.WorldToScreenPoint(ponto), buttons = (ushort)(pressionado ? 1 : 0) });
        InputSystem.Update();
    }
#endif
    private static void Capturar(string path)
    {
        var camera = Camera.main; var anterior = camera.targetTexture; var ativo = RenderTexture.active;
        var rt = new RenderTexture(1920, 1080, 24); camera.targetTexture = rt;
        Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active = rt;
        var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0); tex.Apply(); File.WriteAllBytes(path, tex.EncodeToPNG());
        camera.targetTexture = anterior; RenderTexture.active = ativo;
        UnityEngine.Object.DestroyImmediate(tex); UnityEngine.Object.DestroyImmediate(rt);
    }
}
