using UnityEngine;

public class DetectorCaida : MonoBehaviour
{
    private AudioSource audioSource;
    private bool yaPerdio = false; // Evita que el sonido se repita en bucle

    void Start()
    {
        // Recuperamos el componente de audio del suelo
        audioSource = GetComponent<AudioSource>();
    }

    // Este método detecta colisiones reales en la escena
    void OnCollisionEnter(Collision collision)
    {
        // FILTRO COMPLETO: Si aún no se reproduce el sonido Y el objeto que chocó contra el suelo tiene el Tag "Cilindro"
        if (!yaPerdio && collision.gameObject.CompareTag("Cilindro"))
        {
            yaPerdio = true; // Bloqueamos para que solo suene una vez
            audioSource.Play(); // Suena el clip de pérdida
            Debug.Log("¡Colapso detectado! El cilindro " + collision.gameObject.name + " tocó el suelo.");
        }
    }
}