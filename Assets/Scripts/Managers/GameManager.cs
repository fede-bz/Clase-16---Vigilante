using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private int puntajeInicial = 10;
    [SerializeField] private TextMeshProUGUI textoPuntaje;
    [SerializeField] private GameObject panelVictoriaVigilante;
    [SerializeField] private GameObject panelVictoriaJugador;

    [Header("Audio")]
    [SerializeField] private AudioSource musicaFondo;
    [SerializeField] private AudioSource sonidoDeteccion;
    [SerializeField] private AudioSource sonidoVictoria;

    private int puntaje;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        puntaje = puntajeInicial;
        ActualizarUI();
        panelVictoriaVigilante.SetActive(false);
        panelVictoriaJugador.SetActive(false);
        Time.timeScale = 1f;
    }

    public void JugadorDetectado()
    {
        puntaje--;
        ActualizarUI();
        sonidoDeteccion.Play();

        if (puntaje <= 0)
            VictoriaVigilante();
    }

    void ActualizarUI()
    {
        textoPuntaje.text = "Vidas: " + puntaje;
    }

    void VictoriaVigilante()
    {
        panelVictoriaVigilante.SetActive(true);
        musicaFondo.Stop();
        sonidoVictoria.Play();
        Time.timeScale = 0f;
    }

    public void VictoriaJugador()
    {
        panelVictoriaJugador.SetActive(true);
        musicaFondo.Stop();
        sonidoVictoria.Play();
        Time.timeScale = 0f;
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}