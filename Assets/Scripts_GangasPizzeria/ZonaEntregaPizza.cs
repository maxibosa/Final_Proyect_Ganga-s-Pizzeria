using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class ZonaEntrega : MonoBehaviour
{
    [Header("Comanda y filtro")]
    public ComandaBasica comanda;
    public string tagPizza = "Pizza";
    public bool leerSocketsDeLaPizzaEntrante = true;

    [Header("Feedback confeti")]
    public ParticleSystem prefabConfeti;
    public Transform puntoConfeti;
    public float destruirConfetiTras = 4f;

    [Header("Control de entrega")]
    public float cooldownSegundos = 1f;
    private float ultimoDisparo;

    private void OnTriggerEnter(Collider other)
    {
        if (comanda == null || Time.time - ultimoDisparo < cooldownSegundos)
            return;

        Transform raizPizza = BuscarRaizConTag(other.transform, tagPizza);
        if (raizPizza == null)
            return;

        ultimoDisparo = Time.time;

        bool correcta = leerSocketsDeLaPizzaEntrante
            ? comanda.EvaluarPizza(raizPizza)
            : comanda.EntregarPizza();

        if (!correcta)
            return; // Si falla, se queda en la zona y no hay confeti

        LanzarConfeti(raizPizza);
        StartCoroutine(DestruirPizzaSegura(raizPizza.gameObject));
    }

    private void LanzarConfeti(Transform raizPizza)
    {
        if (prefabConfeti == null)
            return;

        Vector3 pos = puntoConfeti != null ? puntoConfeti.position : raizPizza.position;
        Quaternion rot = puntoConfeti != null ? puntoConfeti.rotation : Quaternion.identity;

        ParticleSystem instancia = Instantiate(prefabConfeti, pos, rot);
        instancia.Play();
        Destroy(instancia.gameObject, destruirConfetiTras);
    }

    private Transform BuscarRaizConTag(Transform actual, string tagBuscado)
    {
        while (actual != null)
        {
            if (actual.CompareTag(tagBuscado))
                return actual;
            actual = actual.parent;
        }
        return null;
    }

    private IEnumerator DestruirPizzaSegura(GameObject pizzaGO)
    {
        if (pizzaGO == null)
            yield break;

        XRGrabInteractable grab = pizzaGO.GetComponent<XRGrabInteractable>();
        if (grab != null)
            grab.enabled = false;

        yield return null;

        if (pizzaGO != null)
            Destroy(pizzaGO);
    }
}