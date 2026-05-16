using UnityEngine;

public class ZonaMeta : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.VictoriaJugador();
        }
    }
}