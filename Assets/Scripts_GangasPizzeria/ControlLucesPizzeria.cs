using System.Collections.Generic;
using UnityEngine;

public class ControlLucesPizzeria : MonoBehaviour
{
    public List<Light> lucesSala = new List<Light>();

    [Header("Penumbra manual (sin apagar del todo)")]
    [Range(0.05f, 1f)]
    public float factorIntensidadBaja = 0.15f;
    public float intensidadMinimaPenumbra = 0.8f;
    public float velocidadTransicion = 25f;

    private readonly Dictionary<Light, float> intensidadesOriginales = new Dictionary<Light, float>();
    private readonly Dictionary<Light, float> intensidadesObjetivo = new Dictionary<Light, float>();
    private bool estaEnPenumbra = false;

    private void Awake()
    {
        foreach (Light luz in lucesSala)
        {
            if (luz == null) continue;
            float inicial = luz.intensity > 0.01f ? luz.intensity : 10f;
            intensidadesOriginales[luz] = inicial;
            intensidadesObjetivo[luz] = inicial;
        }
    }

    private void Update()
    {
        foreach (Light luz in lucesSala)
        {
            if (luz == null) continue;
            if (!luz.enabled) luz.enabled = true;

            if (!intensidadesOriginales.ContainsKey(luz))
            {
                float inicial = luz.intensity > 0.01f ? luz.intensity : 10f;
                intensidadesOriginales[luz] = inicial;
                intensidadesObjetivo[luz] = inicial;
            }

            float objetivo = intensidadesObjetivo.TryGetValue(luz, out float target)
                ? target
                : intensidadesOriginales[luz];

            luz.intensity = Mathf.MoveTowards(luz.intensity, objetivo, velocidadTransicion * Time.deltaTime);
        }
    }

    public void AlternarLuces()
    {
        if (estaEnPenumbra)
            EncenderTodasLasLuces();
        else
            BajarLucesPenumbra();
    }

    public void BajarLucesPenumbra()
    {
        estaEnPenumbra = true;
        foreach (Light luz in lucesSala)
        {
            if (luz == null) continue;
            luz.enabled = true;
            float baseIntensity = intensidadesOriginales.TryGetValue(luz, out float orig) ? orig : luz.intensity;
            intensidadesObjetivo[luz] = Mathf.Min(
                baseIntensity,
                Mathf.Max(intensidadMinimaPenumbra, baseIntensity * factorIntensidadBaja)
            );
        }
        Debug.Log("[ControlLuces] Bajando a penumbra");
    }

    public void EncenderTodasLasLuces()
    {
        estaEnPenumbra = false;
        foreach (Light luz in lucesSala)
        {
            if (luz == null) continue;
            luz.enabled = true;
            if (intensidadesOriginales.TryGetValue(luz, out float original))
            {
                intensidadesObjetivo[luz] = original;
            }
        }
        Debug.Log("[ControlLuces] Encendiendo luces");
    }
}