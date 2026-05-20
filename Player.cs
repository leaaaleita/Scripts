using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player 
{
    public string nombre;
    public List<dominoes> mano = new List<dominoes>();

    public Player(string nombreJugador)
    {
        nombre = nombreJugador;
    }

    public void AgregarFicha(dominoes ficha)
    {
        mano.Add(ficha);
    }
}
