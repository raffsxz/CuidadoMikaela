// Mesa.cs (substitui)
using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Mesa : MonoBehaviour
{
    public Transform[] assentos;

    Cliente[] clientes;
    bool[] prontos;

    void Awake()
    {
        clientes = new Cliente[assentos.Length];
        prontos = new bool[assentos.Length];
    }

    public bool TemLugar => IndiceLivre() >= 0;

    int IndiceLivre()
    {
        for (int i = 0; i < clientes.Length; i++)
            if (clientes[i] == null) return i;
        return -1;
    }

    public void Sentar(ClienteAnimado anim, Cliente c, Action aoSentar = null)
    {
        int i = IndiceLivre();
        if (i < 0) return;

        clientes[i] = c;
        prontos[i] = false;
        anim.IrPara(assentos[i].position, () =>
        {
            prontos[i] = true;
            aoSentar?.Invoke();
        });
    }

    void OnMouseDown()
    {
        if (AtendimentoUI.Aberta) return;

        for (int i = 0; i < clientes.Length; i++)
        {
            if (clientes[i] != null && prontos[i] && clientes[i].estado == Cliente.Estado.Esperando)
            {
                AtendimentoUI.Instancia.Abrir(clientes[i]);
                return;
            }
        }
    }
}