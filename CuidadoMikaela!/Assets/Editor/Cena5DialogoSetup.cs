using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Cena5DialogoSetup
{
    [MenuItem("Mikaela/Configurar entrega e despedida da Cena5 %#F7")]
    public static void Configurar()
    {
        if (EditorApplication.isPlaying) return;
        Directory.CreateDirectory("QA");
        const string destino = "Assets/Scenes/Cena5.unity";
        if (!File.Exists("QA/Cena5-antes.unity")) File.Copy(destino, "QA/Cena5-antes.unity");
        // A cena de atendimento é o modelo: arte, fontes, som e todos os controles são reutilizados.
        var cena = EditorSceneManager.OpenScene("Assets/Scenes/CenaDialogo.unity");
        var d = UnityEngine.Object.FindFirstObjectByType<DialogoCutscene>();
        var fundo = d.falas[0].fundo; var retrato = d.falas[0].retrato;
        d.gameObject.name = "Entrega dos macarons e agradecimento";
        d.terminarComCarta = true; d.proximaCena = "Menu";
        d.tituloCapitulo = "Macarons prontos • Um novo começo";
        d.falas = new[] {
            Fala("Mikaela", "Aqui estão seus macarons! Preparei cada um com muito carinho. Espero que deixem o reencontro de vocês ainda mais doce.", fundo, retrato),
            Fala("Cliente", "Que lindos, Mikaela! E estão deliciosos... Esse sabor me trouxe tantas lembranças boas. Meu marido vai adorar!", fundo, retrato, true),
            Fala("Cliente", "Obrigada por cuidar do nosso pedido com tanto carinho. É muito bom ver esta padaria cheia de vida outra vez. Continue se esforçando, você está no caminho certo!", fundo, retrato, true),
            Fala("Mikaela", "Muito obrigada! Ouvir isso significa muito para mim. Ainda tenho bastante para aprender, mas vou continuar dando o meu melhor em cada receita.", fundo, retrato),
            Fala("Cliente", "Tenho certeza de que sua mãe ficaria muito orgulhosa de você. Voltaremos em breve! Até a próxima, Mikaela.", fundo, retrato, true),
            Fala("Mikaela", "Até a próxima! Um pedido entregue, um sorriso de volta... Mãe, espero estar deixando você orgulhosa. Vou seguir em frente, levando nosso carinho comigo.", fundo, retrato)
        };
        d.nome.text = "Mikaela"; d.texto.text = d.falas[0].texto;
        d.capitulo.text = d.tituloCapitulo; d.contador.text = "01 / 06";
        d.mikaela.color = Color.white; d.cliente.enabled = false;
        foreach (var i in d.cliente.GetComponentsInChildren<UnityEngine.UI.Image>()) i.enabled = false;
        Alterar(d.convite.transform, "Título", "Uma carta para você");
        Alterar(d.convite.transform, "Destinatária", "Para você,\ncom carinho.");
        Alterar(d.papel, "Convite", "Obrigada por jogar!");
        Alterar(d.papel, "Texto da carta", "Querido jogador,\n\nObrigada por experimentar a primeira versão de Cuidado, Mikaela!\n\nSua companhia tornou este primeiro pedido ainda mais especial. Cada receita é um pequeno passo para Mikaela reencontrar suas memórias e continuar o legado de sua mãe.\n\nEspero que você tenha gostado deste começo. Até a próxima fornada!");
        Alterar(d.papel, "Assinatura", "Por Rafaela Gaspar Gonçalves, 1JD.");
        Alterar(d.aceitar.transform, "Rótulo", "Voltar ao menu");
        d.convite.gameObject.name = "Carta de agradecimento ao jogador";
        d.aceitar.gameObject.name = "Voltar ao menu";
        EditorSceneManager.SaveScene(cena, destino);
        EditorBuildSettings.scenes = EditorBuildSettings.scenes.Select(s => new EditorBuildSettingsScene(s.path, s.path == destino || s.enabled)).ToArray();
        AssetDatabase.SaveAssets();
        EditorWindow.GetWindow(Type.GetType("UnityEditor.GameView,UnityEditor")).Focus();
        Debug.Log("CENA5_DIALOGO_SETUP_OK");
    }
    private static DialogoCutscene.Fala Fala(string pessoa, string texto, Sprite fundo, Sprite retrato, bool cliente = false)
    { return new DialogoCutscene.Fala { pessoa = pessoa, texto = texto, fundo = fundo, retrato = retrato, cliente = cliente }; }
    private static void Alterar(Transform pai, string nome, string texto)
    { pai.GetComponentsInChildren<TMP_Text>(true).Single(t => t.name == nome).text = texto; }
}
