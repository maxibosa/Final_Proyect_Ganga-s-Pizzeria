using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerRatas : MonoBehaviour
{
    public GameObject rataPrefab;
    public List<Transform> puntosMesa = new List<Transform>();

    public float tiempoMinimo = 4f;
    public float tiempoMaximo = 8f;
    public int maximoRatas = 3;

    private List<GameObject> ratasVivas = new List<GameObject>();

    void Start()
    {
        StartCoroutine(SacarRatas());
    }

    IEnumerator SacarRatas()
    {
        while (true)
        {
            float espera = Random.Range(tiempoMinimo, tiempoMaximo);
            yield return new WaitForSeconds(espera);

            // Quitamos de la lista las ratas que ya hayan sido borradas en la ventana
            ratasVivas.RemoveAll(r => r == null);

            if (rataPrefab != null && puntosMesa.Count > 0 && ratasVivas.Count < maximoRatas)
            {
                int numeroAzar = Random.Range(0, puntosMesa.Count);
                Transform puntoElegido = puntosMesa[numeroAzar];

                GameObject nuevaRata = Instantiate(rataPrefab, puntoElegido.position, puntoElegido.rotation);
                ratasVivas.Add(nuevaRata);
            }
        }
    }
}