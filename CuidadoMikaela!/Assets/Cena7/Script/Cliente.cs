// Cliente.cs (substitui)
using System.Collections.Generic;
using UnityEngine;

public class Cliente : MonoBehaviour
{
    public enum Estado { Esperando, Anotado }

    public Estado estado = Estado.Esperando;
    public List<Comida> pedido = new List<Comida>();
}