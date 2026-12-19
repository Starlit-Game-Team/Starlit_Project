
using UnityEngine;
using UnityEngine.InputSystem;

public class GestorSelector3D : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform jugador;

    [Header("Input System")]
    [SerializeField] private InputActionReference accionConfirmar;

    private bool cargandoEscena;

    private NivelSelector3D[] niveles;
    private NivelSelector3D nivelSeleccionado;

    private void Start()
    {
        niveles = GetComponentsInChildren<NivelSelector3D>();
    }

    private void ActualizarSeleccion()
    {
        if (jugador == null)
            return;

        NivelSelector3D nivelCercano = null;
        float distanciaMinima = float.MaxValue;

        Vector2 posicionJugador = new Vector2(jugador.position.x, jugador.position.z);

        foreach (NivelSelector3D nivel in niveles)
        {
            if (nivel == null || !nivel.isActiveAndEnabled)
                continue;

            Vector2 posicionNivel = new Vector2(nivel.transform.position.x, nivel.transform.position.z);

            float distancia = Vector2.Distance(posicionJugador, posicionNivel);

            if (distancia <= nivel.RadioSeleccion && distancia < distanciaMinima)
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

    private void LateUpdate()
    {
        if (cargandoEscena || jugador == null)
            return;

        ActualizarSeleccion();
        ComprobarConfirmacion();
    }

    private void ComprobarConfirmacion()
    {
        if (nivelSeleccionado == null)
            return;

        if (accionConfirmar == null ||
            accionConfirmar.action == null)
            return;

        if (accionConfirmar.action.WasPerformedThisFrame())
        {
            cargandoEscena = nivelSeleccionado.ConfirmarNivel();
        }
    }
}
