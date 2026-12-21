using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SpawnerInfinitoVR : MonoBehaviour
{
    [Header("Qué spawnear")]
    public GameObject prefab;
    public Transform puntoSpawn;
    public float delayRespawn = 0.25f;

    [Header("Limpieza opcional")]
    public bool destruirSiCaeLejos = true;
    public float alturaMinima = -5f;

    private GameObject instanciaActual;
    private XRGrabInteractable grabActual;
    private bool programandoRespawn;

    private void Start()
    {
        SpawnInmediato();
    }

    public void SpawnInmediato()
    {
        if (prefab == null) return;

        Transform destino = puntoSpawn != null ? puntoSpawn : transform;
        instanciaActual = Instantiate(prefab, destino.position, destino.rotation);
        programandoRespawn = false;

        grabActual = instanciaActual.GetComponentInChildren<XRGrabInteractable>();
        if (grabActual != null)
        {
            grabActual.selectEntered.AddListener(OnAgarrado);
        }
    }

    private void OnAgarrado(SelectEnterEventArgs args)
    {
        DesuscribirGrab();

        if (!programandoRespawn)
            StartCoroutine(RespawnConDelay());
    }

    private void Update()
    {
        if (programandoRespawn) return;

        if (instanciaActual == null)
        {
            StartCoroutine(RespawnConDelay());
            return;
        }

        if (destruirSiCaeLejos && instanciaActual.transform.position.y < alturaMinima)
        {
            Destroy(instanciaActual);
            StartCoroutine(RespawnConDelay());
        }
    }

    private IEnumerator RespawnConDelay()
    {
        programandoRespawn = true;
        yield return new WaitForSeconds(delayRespawn);
        SpawnInmediato();
        programandoRespawn = false;
    }

    private void OnDestroy()
    {
        DesuscribirGrab();
    }

    private void DesuscribirGrab()
    {
        if (grabActual != null)
        {
            grabActual.selectEntered.RemoveListener(OnAgarrado);
            grabActual = null;
        }
    }
}