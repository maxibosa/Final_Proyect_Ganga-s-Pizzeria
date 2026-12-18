using UnityEngine;

public class ZonaEntregaPizza : MonoBehaviour
{
    public string tagPizza = "Pizza";
    public ComandaBasica gestorComandas;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tagPizza) && gestorComandas != null)
        {
            gestorComandas.EntregarPizza();
        }
    }
}