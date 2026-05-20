using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DominoVisual :
MonoBehaviour, IPointerClickHandler
{
    public dominoes ficha;

    public Image imagen;

    void Awake()
    {
        imagen = GetComponent<Image>();
    }

    public void Configurar(
        dominoes nuevaFicha,
        Sprite sprite
    )
    {
        ficha = nuevaFicha;

        imagen.sprite = sprite;
    }

    public void OnPointerClick(
        PointerEventData eventData
    )
    {
        GameManager.instance.JugarFichaJugador(this);
    }
}