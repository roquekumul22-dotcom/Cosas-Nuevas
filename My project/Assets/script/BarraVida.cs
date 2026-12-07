using UnityEngine;
using UnityEngine.UI;

public class BarraVida : MonoBehaviour
{
    [Header("Corazones nuevos (jade maya)")]
    public Sprite corazonLleno;
    public Sprite corazonVacio;

    [Header("Corazones viejos (los de tu juego)")]
    public Sprite viejoLleno;
    public Sprite viejoVacio;

    [Header("Cual usar")]
    public bool usarNuevos = true;

    [Header("Un Image por corazon, de izquierda a derecha")]
    public Image[] corazones;

    public int vidaActual;
    bool ultimoEstilo;

    void Start()
    {
        if (vidaActual <= 0 || vidaActual > corazones.Length)
            vidaActual = corazones.Length;
        ultimoEstilo = usarNuevos;
        Actualizar();
    }

    void Update()
    {
        // Si marcas o desmarcas "Usar Nuevos" mientras juegas, cambia al instante
        if (usarNuevos != ultimoEstilo)
        {
            ultimoEstilo = usarNuevos;
            Actualizar();
        }
    }

    public void CambiarEstilo() { usarNuevos = !usarNuevos; }

    public void RecibirDanio(int cantidad = 1)
    {
        vidaActual = Mathf.Max(0, vidaActual - cantidad);
        Actualizar();
    }

    public void Curar(int cantidad = 1)
    {
        vidaActual = Mathf.Min(corazones.Length, vidaActual + cantidad);
        Actualizar();
    }

    void Actualizar()
    {
        Sprite lleno = usarNuevos ? corazonLleno : viejoLleno;
        Sprite vacio = usarNuevos ? corazonVacio : viejoVacio;
        for (int i = 0; i < corazones.Length; i++)
            corazones[i].sprite = (i < vidaActual) ? lleno : vacio;
    }

    [ContextMenu("Probar: recibir daño")] void ProbarDanio() { RecibirDanio(1); }
    [ContextMenu("Probar: curar")] void ProbarCurar() { Curar(1); }
}