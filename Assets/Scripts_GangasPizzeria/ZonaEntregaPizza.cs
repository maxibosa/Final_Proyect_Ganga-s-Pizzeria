using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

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
    private readonly HashSet<int> pizzasEnProceso = new HashSet<int>();

    private void OnTriggerEnter(Collider other)
    {
        if (comanda == null || Time.time - ultimoDisparo < cooldownSegundos)
            return;

        Transform raizPizza = BuscarRaizConTag(other.transform, tagPizza);
        if (raizPizza == null)
            return;

        int idPizza = raizPizza.gameObject.GetInstanceID();
        if (pizzasEnProceso.Contains(idPizza))
            return;

        bool correcta = leerSocketsDeLaPizzaEntrante
            ? comanda.EvaluarPizza(raizPizza)
            : comanda.EntregarPizza();

        if (!correcta)
            return; // Si falla, se queda en la zona y no hay confeti

        ultimoDisparo = Time.time;
        pizzasEnProceso.Add(idPizza);

        LanzarConfeti(raizPizza);
        StartCoroutine(DestruirEntregaCompletaSegura(raizPizza.gameObject));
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

    private IEnumerator DestruirEntregaCompletaSegura(GameObject pizzaGO)
    {
        if (pizzaGO == null)
            yield break;

        int idPizza = pizzaGO.GetInstanceID();

        // Bloquea agarre de la pizza para que no se pueda rescatar durante el borrado
        XRGrabInteractable grabPizza = pizzaGO.GetComponent<XRGrabInteractable>();
        if (grabPizza != null)
            grabPizza.enabled = false;

        // Recoge todos los ingredientes pegados en los sockets de la pizza
        HashSet<GameObject> ingredientesABorrar = new HashSet<GameObject>();
        XRSocketInteractor[] sockets = pizzaGO.GetComponentsInChildren<XRSocketInteractor>(true);

        foreach (XRSocketInteractor socket in sockets)
        {
            if (socket == null)
                continue;

            foreach (var interactable in socket.interactablesSelected)
            {
                if (interactable == null)
                    continue;

                GameObject objIngrediente = interactable.transform.gameObject;
                if (objIngrediente != pizzaGO)
                    ingredientesABorrar.Add(objIngrediente);
            }

            socket.socketActive = false;
        }

        // Espera un frame para que XR Interaction Toolkit libere selecciones limpiamente
        yield return null;

        foreach (GameObject ingrediente in ingredientesABorrar)
        {
            if (ingrediente != null)
                Destroy(ingrediente);
        }

        if (pizzaGO != null)
            Destroy(pizzaGO);

        pizzasEnProceso.Remove(idPizza);
    }
}
