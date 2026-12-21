using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SistemaApagon : MonoBehaviour
{
    [Header("Luces de la pizzería")]
    public List<Light> lucesPizzeria = new List<Light>();
    public GameObject objetoApagadoExtra; // Ej: indicador rojo o aviso de apagón

    [Header("Pantalla de la tele")]
    public GameObject pantallaTele; // Arrastra aquí PantallaTele o Canvas de comandas
    public bool apagarTeleEnApagon = true;

    [Header("Intensidad en apagón")]
    [Range(0f, 1f)]
    public float multiplicadorIntensidadApagon = 0.08f; // 0 = apagado total, 0.08 = muy tenue
    public bool usarTransicionSuave = true;
    public float velocidadTransicion = 4f;

    [Header("Temporizador aleatorio")]
    public bool activarApagonesAutomaticos = true;
    public float tiempoMinimoEntreApagones = 25f;
    public float tiempoMaximoEntreApagones = 60f;
    public float graciaInicialSegundos = 15f;

    [Header("Botón de encendido")]
    public bool permitirEncenderSoloEnApagon = true;
    public float cooldownBoton = 0.5f;

    [Header("Audio opcional")]
    public AudioSource audioSource;
    public AudioClip sonidoApagon;
    public AudioClip sonidoEncendido;

    public bool hayApagon { get; private set; }
    private Coroutine cicloApagones;
    private Coroutine transicionLuces;
    private float ultimoPulso;
    private readonly Dictionary<Light, float> intensidadesOriginales = new Dictionary<Light, float>();

    private void Awake()
    {
        GuardarIntensidadesOriginales();
    }

    private void OnEnable()
    {
        if (activarApagonesAutomaticos)
            cicloApagones = StartCoroutine(CicloApagones());
    }

    private void OnDisable()
    {
        if (cicloApagones != null)
            StopCoroutine(cicloApagones);
    }

    private void GuardarIntensidadesOriginales()
    {
        intensidadesOriginales.Clear();
        foreach (Light luz in lucesPizzeria)
        {
            if (luz != null && !intensidadesOriginales.ContainsKey(luz))
                intensidadesOriginales[luz] = luz.intensity;
        }
    }

    private IEnumerator CicloApagones()
    {
        yield return new WaitForSeconds(graciaInicialSegundos);

        while (true)
        {
            float espera = Random.Range(tiempoMinimoEntreApagones, tiempoMaximoEntreApagones);
            yield return new WaitForSeconds(espera);

            if (!hayApagon)
                ProvocarApagon();
        }
    }

    [ContextMenu("Probar Apagón ahora")]
    public void ProvocarApagon()
    {
        if (intensidadesOriginales.Count == 0)
            GuardarIntensidadesOriginales();

        hayApagon = true;
        AplicarIntensidadLuces(enApagon: true);

        if (audioSource != null && sonidoApagon != null)
            audioSource.PlayOneShot(sonidoApagon);

        Debug.Log("¡Apagón en la pizzería! Tele apagada y luces bajas. Pulsa el botón para restaurar.");
    }

    public void PulsarBotonEncender()
    {
        if (Time.time - ultimoPulso < cooldownBoton)
            return;

        if (permitirEncenderSoloEnApagon && !hayApagon)
            return;

        ultimoPulso = Time.time;
        RestaurarLuz();
    }

    [ContextMenu("Restaurar Luz ahora")]
    public void RestaurarLuz()
    {
        hayApagon = false;
        AplicarIntensidadLuces(enApagon: false);

        if (audioSource != null && sonidoEncendido != null)
            audioSource.PlayOneShot(sonidoEncendido);

        Debug.Log("Luz y tele restauradas en la pizzería.");
    }

    private void AplicarIntensidadLuces(bool enApagon)
    {
        if (objetoApagadoExtra != null)
            objetoApagadoExtra.SetActive(enApagon);

        if (pantallaTele != null && apagarTeleEnApagon)
            pantallaTele.SetActive(!enApagon);

        if (transicionLuces != null)
            StopCoroutine(transicionLuces);

        if (!usarTransicionSuave)
        {
            foreach (Light luz in lucesPizzeria)
            {
                if (luz == null) continue;
                float baseIntensity = intensidadesOriginales.TryGetValue(luz, out float v) ? v : luz.intensity;
                luz.intensity = enApagon ? baseIntensity * multiplicadorIntensidadApagon : baseIntensity;
            }
            return;
        }

        transicionLuces = StartCoroutine(AnimarIntensidad(enApagon));
    }

    private IEnumerator AnimarIntensidad(bool enApagon)
    {
        bool quedaPorAjustar = true;

        while (quedaPorAjustar)
        {
            quedaPorAjustar = false;

            foreach (Light luz in lucesPizzeria)
            {
                if (luz == null) continue;

                float baseIntensity = intensidadesOriginales.TryGetValue(luz, out float v) ? v : luz.intensity;
                float objetivo = enApagon ? baseIntensity * multiplicadorIntensidadApagon : baseIntensity;

                if (Mathf.Abs(luz.intensity - objetivo) > 0.01f)
                {
                    luz.intensity = Mathf.MoveTowards(luz.intensity, objetivo, velocidadTransicion * Time.deltaTime * Mathf.Max(1f, baseIntensity));
                    quedaPorAjustar = true;
                }
                else
                {
                    luz.intensity = objetivo;
                }
            }

            yield return null;
        }
    }
}
