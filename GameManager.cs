using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public List<dominoes> mazo =
        new List<dominoes>();

    public List<Player> jugadores =
        new List<Player>();

    public int turnoActual = 0;

    [Header("Prefabs")]
    public GameObject dominoPrefab;

    [Header("Zonas")]
    public Transform zonaJugador;
    public Transform zonaTablero;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI turnoText;
    public TextMeshProUGUI estadoJuegoText;

    public TextMeshProUGUI cpu1Cantidad;
    public TextMeshProUGUI cpu2Cantidad;
    public TextMeshProUGUI cpu3Cantidad;

    public int score;

    private bool primeraFicha = true;

    private int izquierda = -1;
    private int derecha = -1;

    private Vector2 posicionIzquierda;
    private Vector2 posicionDerecha;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        CrearJugadores();

        CrearMazo();

        Barajar();

        Repartir();

        score = 0;

        UpdateScoreText();

        DecidirPrimerTurno();

        MostrarManoJugador();

        ActualizarContadoresCPU();

        turnoText.text =
            "Turno: " +
            jugadores[turnoActual].nombre;

        if (turnoActual != 0)
        {
            Invoke(nameof(JugarCPU), 1.5f);
        }
    }

    public void AddPoints(int points)
    {
        score += points;

        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text =
            "Puntos: " + score;
    }

    void CrearMazo()
    {
        mazo.Clear();

        for (int i = 0; i <= 6; i++)
        {
            for (int j = i; j <= 6; j++)
            {
                mazo.Add(
                    new dominoes(i, j)
                );
            }
        }
    }

    void Barajar()
    {
        for (int i = 0; i < mazo.Count; i++)
        {
            dominoes temp = mazo[i];

            int randomIndex =
                Random.Range(i, mazo.Count);

            mazo[i] =
                mazo[randomIndex];

            mazo[randomIndex] = temp;
        }
    }

    void Repartir()
    {
        for (int i = 0; i < 7; i++)
        {
            foreach (Player jugador in jugadores)
            {
                jugador.AgregarFicha(
                    mazo[0]
                );

                mazo.RemoveAt(0);
            }
        }
    }

    void MostrarManoJugador()
    {
        foreach (Transform hijo in zonaJugador)
        {
            Destroy(hijo.gameObject);
        }

        Player jugador = jugadores[0];

        for (int i = 0;
            i < jugador.mano.Count;
            i++)
        {
            dominoes ficha =
                jugador.mano[i];

            GameObject nuevaFicha =
                Instantiate(
                    dominoPrefab,
                    zonaJugador
                );

            Sprite sprite =
                DominoSpriteManager.instance
                .ObtenerSprite(
                    ficha.ladoA,
                    ficha.ladoB
                );

            nuevaFicha
                .GetComponent<DominoVisual>()
                .Configurar(
                    ficha,
                    sprite
                );

            RectTransform rect =
                nuevaFicha
                .GetComponent<RectTransform>();

            rect.anchoredPosition =
                new Vector2(
                    i * 90f,
                    0
                );

            rect.rotation =
    Quaternion.identity;
        }
    }

    public void JugarFichaJugador(
        DominoVisual visual
    )
    {
        if (turnoActual != 0)
        {
            return;
        }

        dominoes ficha = visual.ficha;

        if (!PuedeJugar(ficha) &&
            !primeraFicha)
        {
            turnoText.text =
                "NO VAS";

            Invoke(
                nameof(PasarTurnoJugador),
                1.5f
            );

            return;
        }

        jugadores[0]
            .mano.Remove(ficha);

        ColocarFichaEnTablero(ficha);

        Destroy(visual.gameObject);

        MostrarManoJugador();

        ActualizarContadoresCPU();

        VerificarVictoria();

        SiguienteTurno();

        turnoText.text =
            "Turno: " +
            jugadores[turnoActual].nombre;

        Invoke(nameof(JugarCPU), 1.5f);
    }

    void PasarTurnoJugador()
    {
        SiguienteTurno();

        turnoText.text =
            "Turno: " +
            jugadores[turnoActual].nombre;

        Invoke(nameof(JugarCPU), 1.5f);
    }

    void ColocarFichaEnTablero(dominoes ficha)
{
    GameObject nuevaFicha = Instantiate(dominoPrefab, zonaTablero);

    DominoVisual visual = nuevaFicha.GetComponent<DominoVisual>();

    Sprite sprite =
        DominoSpriteManager.instance.ObtenerSprite(ficha.ladoA, ficha.ladoB);

    visual.Configurar(ficha, sprite);
    visual.enabled = false;

    RectTransform rect = nuevaFicha.GetComponent<RectTransform>();

    float espacio = 140f;

    //CASO 1: primera ficha
    if (primeraFicha)
    {
        rect.anchoredPosition = Vector2.zero;
        rect.rotation = (ficha.EsDoble())
            ? Quaternion.identity
            : Quaternion.Euler(0, 0, 90);

        izquierda = ficha.ladoA;
        derecha = ficha.ladoB;

        posicionIzquierda = Vector2.zero;
        posicionDerecha = Vector2.zero;

        primeraFicha = false;
        return;
    }

    //DECIDIR DIRECCIÓN (FORZAR SOLO UNA)
    bool puedeIzquierda = (ficha.ladoA == izquierda || ficha.ladoB == izquierda);
    bool puedeDerecha   = (ficha.ladoA == derecha || ficha.ladoB == derecha);

    bool vaIzquierda = puedeIzquierda && !puedeDerecha;

    //CASO IZQUIERDA
    if (vaIzquierda)
    {
        posicionIzquierda += new Vector2(-espacio, 0);
        rect.anchoredPosition = posicionIzquierda;

        rect.rotation = (ficha.EsDoble())
            ? Quaternion.identity
            : Quaternion.Euler(0, 0, 90);

        izquierda = (ficha.ladoA == izquierda) ? ficha.ladoB : ficha.ladoA;
        return;
    }

    //CASO DERECHA
    if (puedeDerecha)
    {
        posicionDerecha += new Vector2(espacio, 0);
        rect.anchoredPosition = posicionDerecha;

        rect.rotation = (ficha.EsDoble())
            ? Quaternion.identity
            : Quaternion.Euler(0, 0, 90);

        derecha = (ficha.ladoA == derecha) ? ficha.ladoB : ficha.ladoA;
        return;
    }

    Debug.LogWarning("Ficha inválida colocada: " + ficha.ladoA + "/" + ficha.ladoB);
}

    bool PuedeJugar(dominoes ficha)
    {
        return
            ficha.ladoA == izquierda ||
            ficha.ladoB == izquierda ||
            ficha.ladoA == derecha ||
            ficha.ladoB == derecha;
    }
    dominoes AjustarFicha(dominoes ficha, int extremo)
{
    Debug.Log("Ajustando ficha");
    // Si ya coincide en A, está bien orientada
    if (ficha.ladoA == extremo)
        return ficha;

    // Si coincide en B, la invertimos
    if (ficha.ladoB == extremo)
    {
        return new dominoes(ficha.ladoB, ficha.ladoA);
    }

    return ficha;
}

    bool TieneMovimiento(Player jugador)
    {
        foreach (
            dominoes ficha
            in jugador.mano
        )
        {
            if (PuedeJugar(ficha))
            {
                return true;
            }
        }

        return false;
    }

    void JugarCPU()
    {
        if (turnoActual == 0)
        {
            if (
                !TieneMovimiento(
                    jugadores[0]
                )
            )
            {
                turnoText.text =
                    "NO VAS";

                Invoke(
                    nameof(PasarTurnoJugador),
                    1.5f
                );
            }

            return;
        }

        Player cpu =
            jugadores[turnoActual];

        bool jugo = false;

        for (int i = 0;
            i < cpu.mano.Count;
            i++)
        {
            dominoes ficha =
                cpu.mano[i];

            if (primeraFicha || PuedeJugar(ficha))
            {
                ColocarFichaEnTablero(
                    ficha
                );

                cpu.mano.RemoveAt(i);

                jugo = true;

                break;
            }
        }

        if (!jugo)
        {
            turnoText.text =
                cpu.nombre +
                " NO VA";
        }
        else
        {
            turnoText.text =
                cpu.nombre +
                " JUGO";
        }

        ActualizarContadoresCPU();

        VerificarVictoria();

        Invoke(
            nameof(SiguienteTurnoCPU),
            1.5f
        );
    }

    void SiguienteTurnoCPU()
    {
        SiguienteTurno();

        turnoText.text =
            "Turno: " +
            jugadores[turnoActual].nombre;

        if (turnoActual != 0)
        {
            Invoke(nameof(JugarCPU), 1.5f);
        }
    }

    void ActualizarContadoresCPU()
    {
        cpu1Cantidad.text =
            "CPU 1: " +
            jugadores[1].mano.Count;

        cpu2Cantidad.text =
            "CPU 2: " +
            jugadores[2].mano.Count;

        cpu3Cantidad.text =
            "CPU 3: " +
            jugadores[3].mano.Count;
    }

    void VerificarVictoria()
    {
        for (int i = 0;
            i < jugadores.Count;
            i++)
        {
            if (
                jugadores[i]
                .mano.Count == 0
            )
            {
                FinalizarJuego(i);

                return;
            }
        }
    }

    void FinalizarJuego(int ganador)
    {
        int puntos = 0;

        for (int i = 0;
            i < jugadores.Count;
            i++)
        {
            if (i == ganador)
            {
                continue;
            }

            foreach (
                dominoes ficha
                in jugadores[i].mano
            )
            {
                puntos +=
                    ficha.ladoA +
                    ficha.ladoB;
            }
        }

        if (ganador == 0)
        {
            estadoJuegoText.text =
                "GANASTE";

            AddPoints(puntos);
        }
        else
        {
            estadoJuegoText.text =
                "GANO " +
                jugadores[ganador].nombre;
        }

        turnoText.text =
            "FIN DEL JUEGO";

        CancelInvoke();
    }

    void CrearJugadores()
    {
        jugadores.Clear();

        jugadores.Add(
            new Player("Jugador")
        );

        jugadores.Add(
            new Player("CPU 1")
        );

        jugadores.Add(
            new Player("CPU 2")
        );

        jugadores.Add(
            new Player("CPU 3")
        );
    }

    void DecidirPrimerTurno()
    {
        int mejorDoble = -1;

        dominoes fichaInicial =
            null;

        for (int i = 0;
            i < jugadores.Count;
            i++)
        {
            foreach (
                dominoes ficha
                in jugadores[i].mano
            )
            {
                if (
                    ficha.EsDoble() &&
                    ficha.ladoA > mejorDoble
                )
                {
                    mejorDoble =
                        ficha.ladoA;

                    fichaInicial =
                        ficha;

                    turnoActual = i;
                }
            }
        }

        if (fichaInicial != null)
        {
            jugadores[turnoActual]
                .mano.Remove(
                    fichaInicial
                );

            ColocarFichaEnTablero(
                fichaInicial
            );

            MostrarManoJugador();

            ActualizarContadoresCPU();

            SiguienteTurno();
        }
    }


    public void SiguienteTurno()
    {
        turnoActual++;

        if (
            turnoActual >=
            jugadores.Count
        )
        {
            turnoActual = 0;
        }
    }
}