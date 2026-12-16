using UnityEngine;
using UnityEngine.SceneManagement;

// Port web 2026. Objeto persistente que se crea solo al arrancar y anade, sin tocar las escenas de la jam:
//  - la pantalla de "haz clic" que exige el navegador antes de reproducir audio;
//  - "Press Any Key" de verdad en el menu (antes solo respondia al raton);
//  - los controles del modo un jugador en las instrucciones y al empezar la partida;
//  - la nota del port en el menu.
public class DeepDangerPort : MonoBehaviour
{
    public const string NotaPort =
        "Port web (2026) del juego original de la Global Game Jam 2017, hecho por Juan Carlos (juank) con ayuda de IA. " +
        "Gracias a todo el equipo original.";

    const string Controles =
        "Mover: flechas o WASD   ·   Torpedo: Espacio o J   ·   Sonar: Q o K\n" +
        "Modo un jugador: el sonar también se lanza solo cada pocos segundos.";

    const string EscenaMenu = "Start Menu";
    const string EscenaJuego = "Game";
    const string EscenaInstrucciones = "Instrucciones";
    const float SegundosAyudaEnPartida = 8f;

    static DeepDangerPort instance;
    static bool webDesbloqueado;

    static bool EsWeb
    {
        get { return Application.platform == RuntimePlatform.WebGLPlayer; }
    }

    static bool Desbloqueado
    {
        get { return !EsWeb || webDesbloqueado; }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Crear()
    {
        if (instance != null) return;
        var go = new GameObject("DeepDangerPort");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<DeepDangerPort>();
        silenciado = PlayerPrefs.GetInt(ClaveSilencio, 0) == 1;
        AudioListener.volume = silenciado ? 0f : 1f;
    }

    // ---------------------------------------------------------------- sonido

    const string ClaveSilencio = "port.silencio";
    static bool silenciado;

    static void CambiarSilencio()
    {
        silenciado = !silenciado;
        PlayerPrefs.SetInt(ClaveSilencio, silenciado ? 1 : 0);
        PlayerPrefs.Save();
        AudioListener.volume = silenciado ? 0f : 1f;
    }

    // Esquina superior derecha, en coordenadas de la interfaz (alto de referencia 540).
    static Rect BotonSonido(float ancho)
    {
        return new Rect(ancho - 128, 8, 120, 28);
    }

    void OnEnable() { SceneManager.sceneLoaded += AlCargarEscena; }
    void OnDisable() { SceneManager.sceneLoaded -= AlCargarEscena; }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (!Desbloqueado) AudioListener.pause = true;
        RepararEventSystem();
        if (escena.name != EscenaJuego) FondosDetras();
    }

    // En los creditos los retratos del equipo y el fondo son sprites en la misma capa, con el
    // mismo orden y a la misma profundidad. Unity 5 los dibujaba siempre en el mismo orden;
    // Unity 6 no lo garantiza y algunos retratos quedaban tapados por el fondo. Los sprites que
    // ocupan toda la pantalla (fondos) se mandan detras del resto.
    static void FondosDetras()
    {
        var cam = Camera.main;
        if (cam == null || !cam.orthographic) return;
        float altoVista = cam.orthographicSize * 2f;
        float anchoVista = altoVista * cam.aspect;
        foreach (var sr in FindObjectsByType<SpriteRenderer>())
        {
            if (sr.sortingOrder != 0) continue;
            var tam = sr.bounds.size;
            if (tam.x >= anchoVista * 0.9f && tam.y >= altoVista * 0.9f) sr.sortingOrder = -1;
        }
    }

    // Al actualizar desde Unity 5.4 el EventSystem de las escenas (guardadas en binario) pierde
    // la referencia a uno de sus scripts y los botones dejan de responder. Se rehace al cargar.
    static void RepararEventSystem()
    {
        var es = FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (es == null)
        {
            var viejo = GameObject.Find("EventSystem");
            var go = viejo != null ? viejo : new GameObject("EventSystem");
            es = go.AddComponent<UnityEngine.EventSystems.EventSystem>();
        }
        if (es.GetComponent<UnityEngine.EventSystems.BaseInputModule>() == null)
            es.gameObject.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }

    static bool TeclaDeTecladoPulsada()
    {
        if (!Input.anyKeyDown) return false;
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2)) return false;
        if (Input.GetKeyDown(KeyCode.Escape)) return false;
        if (Input.GetKeyDown(KeyCode.M)) return false; // M es silenciar
        return true;
    }

    void Update()
    {
        if (!Desbloqueado)
        {
            if (Input.anyKeyDown)
            {
                webDesbloqueado = true;
                AudioListener.pause = false;
            }
            return;
        }

        if (Input.GetKeyDown(KeyCode.M)) CambiarSilencio();

        if (SceneManager.GetActiveScene().name == EscenaMenu && Time.timeSinceLevelLoad > 0.5f && TeclaDeTecladoPulsada())
        {
            var lm = FindAnyObjectByType<LevelManager>();
            if (lm != null) lm.LoadLevel(EscenaJuego);
            else SceneManager.LoadScene(EscenaJuego);
        }
    }

    // ---------------------------------------------------------------- interfaz (IMGUI)

    GUIStyle estiloTitulo, estiloTexto, estiloPequeno;

    void CrearEstilos()
    {
        if (estiloTitulo != null) return;
        estiloTitulo = new GUIStyle(GUI.skin.label) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        estiloTitulo.normal.textColor = Color.white;
        estiloTexto = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
        estiloTexto.normal.textColor = Color.white;
        estiloPequeno = new GUIStyle(GUI.skin.label) { fontSize = 12, alignment = TextAnchor.LowerCenter, wordWrap = true };
        estiloPequeno.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
    }

    static void Panel(Rect r, float opacidad)
    {
        var c = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, opacidad);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = c;
    }

    void OnGUI()
    {
        CrearEstilos();
        float escala = Screen.height / 540f;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(escala, escala, 1f));
        float ancho = Screen.width / escala;
        float alto = 540f;

        if (!Desbloqueado)
        {
            Panel(new Rect(0, 0, ancho, alto), 0.85f);
            GUI.Label(new Rect(0, alto / 2 - 60, ancho, 60), "DEEP DANGER", estiloTitulo);
            GUI.Label(new Rect(0, alto / 2 + 10, ancho, 40), "Haz clic o pulsa una tecla para empezar", estiloTexto);
            return;
        }

        string escena = SceneManager.GetActiveScene().name;
        if (escena == EscenaMenu)
        {
            GUI.Label(new Rect(20, alto - 50, ancho - 40, 40), NotaPort, estiloPequeno);
        }
        else if (escena == EscenaInstrucciones)
        {
            Panel(new Rect(0, alto - 70, ancho, 60), 0.7f);
            GUI.Label(new Rect(10, alto - 70, ancho - 20, 60), Controles, estiloTexto);
        }
        else if (escena == EscenaJuego && Time.timeSinceLevelLoad < SegundosAyudaEnPartida)
        {
            Panel(new Rect(0, alto - 70, ancho, 60), 0.5f);
            GUI.Label(new Rect(10, alto - 70, ancho - 20, 60), Controles, estiloTexto);
        }

        if (estiloBotonSonido == null) estiloBotonSonido = new GUIStyle(GUI.skin.button) { fontSize = 14 };
        if (GUI.Button(BotonSonido(ancho), silenciado ? "Sonido: NO (M)" : "Sonido: SÍ (M)", estiloBotonSonido))
            CambiarSilencio();
    }

    GUIStyle estiloBotonSonido;
}
