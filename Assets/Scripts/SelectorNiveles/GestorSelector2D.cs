
using UnityEngine;
using UnityEngine.InputSystem;

public class GestorSelector2D : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform cursor;

    [Header("Configuracion")]
    [SerializeField, Min(0f)] private float radioSeleccion = 0.35f;

    [Header("Input System")]
    [SerializeField] private InputActionReference accionConfirmar;

    private NivelSelector2D[] niveles;
    private NivelSelector2D nivelSeleccionado;

    private bool cargandoEscena;

    private void Start()
    {
        niveles = GetComponentsInChildren<NivelSelector2D>();
    }

    private void LateUpdate()
    {
        ActualizarSeleccion();
        ComprobarConfirmacion();
    }

    private void ActualizarSeleccion()
    {
        NivelSelector2D nivelCercano = null;
        float distanciaMinima = float.MaxValue;

        foreach (NivelSelector2D nivel in niveles)
        {
            if (nivel == null || !nivel.isActiveAndEnabled)
                continue;

            float distancia = Vector2.Distance(cursor.position, nivel.transform.position);

            if (distancia <= radioSeleccion && distancia < distanciaMinima)
            {
                distanciaMinima = distancia;
                nivelCercano = nivel;
            }
        }

        if (nivelSeleccionado == nivelCercano)
            return;

        if (nivelSeleccionado != null)
            nivelSeleccionado.CambiarSeleccion(false);

        nivelSeleccionado = nivelCercano;

        if (nivelSeleccionado != null)
            nivelSeleccionado.CambiarSeleccion(true);
    }

    private void ComprobarConfirmacion()
    {
        if (cargandoEscena || nivelSeleccionado == null)
            return;

        if (accionConfirmar == null || accionConfirmar.action == null)
            return;

        if (accionConfirmar.action.WasPerformedThisFrame())
        {
            cargandoEscena = nivelSeleccionado.ConfirmarNivel();
        }
    }
}
