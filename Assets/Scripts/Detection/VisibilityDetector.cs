using UnityEngine;

public class VisibilityDetector : MonoBehaviour
{
    [SerializeField] private CameraManager cameraManager;
    [SerializeField] private Renderer playerRenderer;
    [SerializeField] private float intervaloChequeo = 0.5f;

    private float timerChequeo = 0f;

    void Update()
    {
        timerChequeo += Time.deltaTime;
        if (timerChequeo >= intervaloChequeo)
        {
            timerChequeo = 0f;
            ChequearVisibilidad();
        }
    }

    void ChequearVisibilidad()
    {
        int indexActivo = cameraManager.GetCamaraActiva();
        Camera camActiva = cameraManager.GetCamara(indexActivo);

        if (camActiva == null || !camActiva.gameObject.activeInHierarchy) return;

        // Chequeo 1: está dentro del frustum?
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camActiva);
        bool enFrustum = GeometryUtility.TestPlanesAABB(planes, playerRenderer.bounds);
        if (!enFrustum) return;

        // Chequeo 2: hay algo bloqueando la visión?
        Vector3 direccion = playerRenderer.bounds.center - camActiva.transform.position;
        float distancia = direccion.magnitude;

        if (Physics.Raycast(camActiva.transform.position, direccion.normalized, out RaycastHit hit, distancia))
        {
            if (hit.collider.gameObject == playerRenderer.gameObject)
            {
                GameManager.Instance.JugadorDetectado();
            }
        }
    }
}