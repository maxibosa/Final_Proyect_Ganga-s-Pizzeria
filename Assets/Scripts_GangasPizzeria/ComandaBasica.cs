using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ComandaBasica : MonoBehaviour
{
    [Header("Lo que pide esta comanda")]
    public string tagIngrediente1 = "Pepperoni";
    public int cantidadIngrediente1 = 2;

    public string tagIngrediente2 = "Champinon";
    public int cantidadIngrediente2 = 3;

    [Tooltip("Si es false, no permite ingredientes extra ni de otros tags en los sockets.")]
    public bool permitirIngredientesExtra = false;

    [Header("Dinero y sockets de la pizza")]
    public string simboloMoneda = "$";
    public int puntosPorComanda = 100;
    public int puntosActuales = 0;

    [Header("UI de la tele (opcional)")]
    public TMP_Text textoDinero;

    // Arrastra aquí todos los objetos de la pizza que tienen XRSocketInteractor
    public List<XRSocketInteractor> socketsDeLaPizza = new List<XRSocketInteractor>();

    private void Start()
    {
        RefrescarUI();
    }

    /// <summary>
    /// Valida los sockets de la pizza actual. Devuelve true si la comanda es correcta.
    /// </summary>
    public bool EntregarPizza()
    {
        return EvaluarSockets(socketsDeLaPizza);
    }

    /// <summary>
    /// Variante útil si quieres leer los sockets de una pizza concreta que entra al trigger.
    /// </summary>
    public bool EvaluarPizza(Transform raizPizza)
    {
        if (raizPizza == null)
            return false;

        XRSocketInteractor[] socketsDetectados = raizPizza.GetComponentsInChildren<XRSocketInteractor>(true);
        if (socketsDetectados == null || socketsDetectados.Length == 0)
            return EvaluarSockets(socketsDeLaPizza);

        return EvaluarSockets(socketsDetectados);
    }

    private bool EvaluarSockets(IEnumerable<XRSocketInteractor> sockets)
    {
        if (sockets == null)
            return false;

        int contador1 = 0;
        int contador2 = 0;
        int totalOcupados = 0;

        foreach (XRSocketInteractor socket in sockets)
        {
            if (socket == null || !socket.hasSelection || socket.interactablesSelected.Count == 0)
                continue;

            totalOcupados++;
            GameObject objetoPegado = socket.interactablesSelected[0].transform.gameObject;

            if (objetoPegado.CompareTag(tagIngrediente1))
                contador1++;
            else if (objetoPegado.CompareTag(tagIngrediente2))
                contador2++;
        }

        bool cumple1 = contador1 == cantidadIngrediente1;
        bool cumple2 = contador2 == cantidadIngrediente2;
        bool sinExtras = permitirIngredientesExtra || (totalOcupados == contador1 + contador2);

        if (cumple1 && cumple2 && sinExtras)
        {
            puntosActuales += puntosPorComanda;
            RefrescarUI();
            Debug.Log($"¡Comanda correcta! Caja: {simboloMoneda}{puntosActuales}");
            return true;
        }

        Debug.Log($"Comanda incorrecta ({tagIngrediente1}: {contador1}/{cantidadIngrediente1}, {tagIngrediente2}: {contador2}/{cantidadIngrediente2}, total sockets: {totalOcupados}).");
        return false;
    }

    public void RefrescarUI()
    {
        if (textoDinero != null)
            textoDinero.text = $"{simboloMoneda}{puntosActuales}";
    }
}
