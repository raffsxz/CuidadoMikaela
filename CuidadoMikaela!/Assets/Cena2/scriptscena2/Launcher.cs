using UnityEngine;
using System.Collections;

public class Launcher : MonoBehaviour
{
    public GameObject[] ingredientesPrefab;
    public Transform[] pontosDeSpawn;

    public float forcaMinimaUp = 20f;
    public float forcaMaximaUp = 26f;
    public float forcaLateral = 6f;
    public float tempoSpawnMin = 1.5f;
    public float tempoSpawnMax = 3f;

    void Start()
    {
        StartCoroutine(CicloDeSpawn());
    }

    IEnumerator CicloDeSpawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(tempoSpawnMin, tempoSpawnMax));
            SpawnIngrediente();
        }
    }

    void SpawnIngrediente()
    {
        if (ingredientesPrefab.Length == 0 || pontosDeSpawn.Length == 0) return;

        GameObject prefabAleatorio = ingredientesPrefab[Random.Range(0, ingredientesPrefab.Length)];
        Transform pontoAleatorio = pontosDeSpawn[Random.Range(0, pontosDeSpawn.Length)];

        GameObject ingrediente = Instantiate(prefabAleatorio, pontoAleatorio.position, pontoAleatorio.rotation);

        // Chamamos a função de empurrar no próximo frame para a gravidade não anular o impulso
        StartCoroutine(EmpurrarNoProximoFrame(ingrediente));
    }

    IEnumerator EmpurrarNoProximoFrame(GameObject obj)
    {
        // Espera um frame físico para a Unity registrar o objeto no mapa
        yield return new WaitForFixedUpdate();

        if (obj == null) yield break;

        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Zera qualquer queda inicial
            rb.linearVelocity = Vector2.zero;

            // Calcula e aplica as forças perfeitas para o arco
            float forcaVertical = Random.Range(forcaMinimaUp, forcaMaximaUp);
            float direcaoLateral = Random.Range(-forcaLateral, forcaLateral);

            Vector2 forcaFinal = new Vector2(direcaoLateral, forcaVertical);
            rb.AddForce(forcaFinal, ForceMode2D.Impulse);
        }

        // Destrói após 4 segundos para limpar a memória
        Destroy(obj, 4f);
    }
}