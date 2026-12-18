using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ComandaBasica : MonoBehaviour
{
    [Header("Lo que pide esta comanda")]
    public string tagIngrediente1 = "Pepperoni";
    public int cantidadIngrediente1 = 1;

    public string tagIngrediente2 = "Champinon";
    public int cantidadIngrediente2 = 1;

    [Header("Puntos y sockets de la pizza")]
    public int puntosPorComanda = 100;
    public int puntosActuales = 0;

    // Arrastra aquí todos los objetos de la pizza que tienen XRSocketInteractor
    public List<XRSocketInteractor> socketsDeLaPizza = new List<XRSocketInteractor>();

    public void EntregarPizza()
    {
        int contador1 = 0;
        int contador2 = 0;

        foreach (XRSocketInteractor socket in socketsDeLaPizza)
        {
            if (socket == null || !socket.hasSelection || socket.interactablesSelected.Count == 0)
            {
                continue;
            }

            GameObject objetoPegado = socket.interactablesSelected[0].transform.gameObject;

            if (objetoPegado.CompareTag(tagIngrediente1))
            {
                contador1++;
            }
            else if (objetoPegado.CompareTag(tagIngrediente2))
            {
                contador2++;
            }
        }

        bool cumpleIngrediente1 = (contador1 == cantidadIngrediente1);
        bool cumpleIngrediente2 = (contador2 == cantidadIngrediente2);

        if (cumpleIngrediente1 && cumpleIngrediente2)
        {
            puntosActuales += puntosPorComanda;
            Debug.Log("¡Comanda correcta! Puntos totales: " + puntosActuales);
        }
        else
        {
            Debug.Log("Comanda incorrecta. No se suman puntos.");
        }
    }
}