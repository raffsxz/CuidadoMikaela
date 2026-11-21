// ClienteDados.cs (novo)
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ClienteDados
{
    public string nome;
    public Sprite[] framesAndar;
    public Sprite spriteSentado;
    public List<Comida> pedido;
}