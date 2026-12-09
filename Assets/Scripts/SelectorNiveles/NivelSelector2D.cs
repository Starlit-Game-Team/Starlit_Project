
using UnityEngine;

public class NivelSelector2D : MonoBehaviour
{
    [Header("Configuracion visual")]
    [SerializeField] private SpriteRenderer icono;

    [SerializeField] private Color colorSeleccionado = Color.yellow;

    private Color colorOriginal;

    private void Awake()
    {
        colorOriginal = icono.color;
    }

    public void CambiarSeleccion(bool seleccionado)
    {
        icono.color = seleccionado ? colorSeleccionado : colorOriginal;
    }
}
