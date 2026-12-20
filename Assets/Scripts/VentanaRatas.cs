using UnityEngine;

public class VentanaRatas : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Rata"))
        {
            Debug.Log("¡Rata fuera!");
            Destroy(other.gameObject);
        }
    }
}