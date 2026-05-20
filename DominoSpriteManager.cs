using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DominoSpriteManager : MonoBehaviour
{
    public static DominoSpriteManager instance;

    public List<Sprite> sprites = new List<Sprite>();

    private Dictionary<string, Sprite> diccionario =
        new Dictionary<string, Sprite>();

    void Awake()
    {
        instance = this;

        foreach (Sprite sprite in sprites)
        {
            diccionario[sprite.name] = sprite;
        }
    }

    public Sprite ObtenerSprite(int a, int b)
    {
        string nombre = a + "-" + b;

        if (diccionario.ContainsKey(nombre))
        {
            return diccionario[nombre];
        }

        nombre = b + "-" + a;

        if (diccionario.ContainsKey(nombre))
        {
            return diccionario[nombre];
        }

        Debug.LogError(
            "No se encontró sprite para " + a + "-" + b +
            ". Nombres disponibles:"
        );

        foreach(var key in diccionario.Keys)
        {
            Debug.Log(key);
        }        
        return null;
    }
}
