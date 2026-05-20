using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dominoes 
{
    public int ladoA;
    public int ladoB;

    // Constructor
    public dominoes(int a, int b)
    {
        ladoA = a;
        ladoB = b;
    }

    // Verifica si la ficha es doble (ej: 6|6)
    public bool EsDoble()
    {
        return ladoA == ladoB;
    }

    // Convierte la ficha a texto para Debug.Log
    public override string ToString()
    {
        return "[" + ladoA + "|" + ladoB + "]";
    }
}
