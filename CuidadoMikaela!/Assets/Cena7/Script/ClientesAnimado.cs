// ClienteAnimado.cs (substitui)
using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ClienteAnimado : MonoBehaviour
{
    public Sprite[] framesAndar;
    public Sprite spriteSentado;
    public float velocidade = 2.5f;
    public float fps = 6f;

    SpriteRenderer sr;
    Vector3 destino;
    bool andando;
    float tempoAnim;
    Action aoChegar;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Configurar(Sprite[] frames, Sprite sentado)
    {
        framesAndar = frames;
        spriteSentado = sentado;
        if (frames != null && frames.Length > 0) sr.sprite = frames[0];
    }

    public void IrPara(Vector3 pos, Action callback = null)
    {
        destino = pos;
        aoChegar = callback;
        andando = true;
        tempoAnim = 0f;
    }

    void Update()
    {
        if (!andando) return;

        Vector3 dir = destino - transform.position;
        if (Mathf.Abs(dir.x) > 0.01f) sr.flipX = dir.x < 0f;

        transform.position = Vector3.MoveTowards(transform.position, destino, velocidade * Time.deltaTime);

        if (framesAndar != null && framesAndar.Length > 0)
        {
            tempoAnim += Time.deltaTime * fps;
            int n = framesAndar.Length;
            int ciclo = n > 1 ? 2 * n - 2 : 1;
            int k = (int)tempoAnim % ciclo;
            sr.sprite = framesAndar[k < n ? k : ciclo - k];
        }

        if ((destino - transform.position).sqrMagnitude < 0.0001f)
        {
            andando = false;
            if (spriteSentado != null) sr.sprite = spriteSentado;
            var cb = aoChegar;
            aoChegar = null;
            cb?.Invoke();
        }
    }
}