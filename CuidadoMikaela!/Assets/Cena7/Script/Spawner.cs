// Spawner.cs (substitui)
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Cliente prefabCliente;
    public Transform entrada;
    public Mesa[] mesas;
    public ClienteDados[] clientes;
    public float atrasoInicial = 1f;
    public float intervaloAposSentar = 8f;

    void Start()
    {
        StartCoroutine(Rotina());
    }

    IEnumerator Rotina()
    {
        yield return new WaitForSeconds(atrasoInicial);

        int total = Mathf.Min(clientes.Length, mesas.Length);
        for (int i = 0; i < total; i++)
        {
            var c = Instantiate(prefabCliente, entrada.position, Quaternion.identity);
            var anim = c.GetComponent<ClienteAnimado>();
            anim.Configurar(clientes[i].framesAndar, clientes[i].spriteSentado);
            c.pedido = new List<Comida>(clientes[i].pedido);

            bool sentou = false;
            mesas[i].Sentar(anim, c, () => sentou = true);
            yield return new WaitUntil(() => sentou);

            if (i < total - 1)
                yield return new WaitForSeconds(intervaloAposSentar);
        }
    }
}