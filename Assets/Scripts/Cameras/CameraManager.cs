using UnityEngine;
using TMPro;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private Camera[] camaras;
    [SerializeField] private float cooldown = 2f;
    [SerializeField] private TextMeshProUGUI textoCamara;
    [SerializeField] private TextMeshProUGUI textoCooldown;

    [Header("Audio")]
    [SerializeField] private AudioSource sonidoCamara;

    private int camaraActiva = 0;
    private float tiempoUltimoCambio = -Mathf.Infinity;

    void Start()
    {
        ActivarCamara(0);
    }

    void Update()
    {
        for (int i = 0; i < camaras.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                TryCambiarCamara(i);
            }
        }

        ActualizarCooldownUI();
    }

    void TryCambiarCamara(int index)
    {
        if (Time.time - tiempoUltimoCambio < cooldown) return;
        if (index == camaraActiva) return;
        if (index >= camaras.Length) return;

        ActivarCamara(index);
        tiempoUltimoCambio = Time.time;
    }

    void ActivarCamara(int index)
    {
        for (int i = 0; i < camaras.Length; i++)
            camaras[i].gameObject.SetActive(i == index);

        camaraActiva = index;
        textoCamara.text = "Cámara: " + (index + 1);
        tiempoUltimoCambio = Time.time;
        sonidoCamara.Play();
    }

    void ActualizarCooldownUI()
    {
        float tiempoRestante = cooldown - (Time.time - tiempoUltimoCambio);

        if (tiempoRestante <= 0)
            textoCooldown.text = "Listo";
        else
            textoCooldown.text = "Cooldown: " + tiempoRestante.ToString("F1") + "s";
    }

    public int GetCamaraActiva() => camaraActiva;
    public Camera GetCamara(int index) => camaras[index];
}