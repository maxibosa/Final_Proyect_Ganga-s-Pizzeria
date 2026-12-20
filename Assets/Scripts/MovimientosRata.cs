using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class MovimientoRata : MonoBehaviour
{
    public float velocidad = 0.25f;
    public float tiempoCambioDireccion = 2f;

    private XRGrabInteractable grabInteractable;
    private float temporizador;
    private Vector3 direccionActual;
    private bool estaAgarrada = false;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        ElegirNuevaDireccion();
    }

    void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(AlAgarrar);
        grabInteractable.selectExited.AddListener(AlSoltar);
    }

    void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(AlAgarrar);
        grabInteractable.selectExited.RemoveListener(AlSoltar);
    }

    void AlAgarrar(SelectEnterEventArgs args)
    {
        estaAgarrada = true;
    }

    void AlSoltar(SelectExitEventArgs args)
    {
        estaAgarrada = false;
        ElegirNuevaDireccion();
    }

    void ElegirNuevaDireccion()
    {
        // Movimiento horizontal (X y Z) para moverse sobre la mesa
        float x = Random.Range(-1f, 1f);
        float z = Random.Range(-1f, 1f);
        direccionActual = new Vector3(x, 0f, z).normalized;
        temporizador = tiempoCambioDireccion;
    }

    void Update()
    {
        if (estaAgarrada) return;

        temporizador -= Time.deltaTime;
        if (temporizador <= 0f)
        {
            ElegirNuevaDireccion();
        }

        if (direccionActual != Vector3.zero)
        {
            transform.position += direccionActual * velocidad * Time.deltaTime;
            transform.forward = direccionActual;
        }
    }
}