
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoSelector3D : MonoBehaviour
{
    [Header("Configuracion del movimiento")]
    [SerializeField, Min(0f)] private float velocidad = 5f;

    [Header("Input System")]
    [SerializeField] private InputActionReference accionMover;

    private void Update()
    {
        if (accionMover == null || accionMover.action == null)
            return;

        Vector2 direccion = accionMover.action.ReadValue<Vector2>();
        direccion = Vector2.ClampMagnitude(direccion, 1f);

        Vector3 movimiento = new Vector3(direccion.x, 0f, direccion.y);

        transform.position += movimiento * velocidad * Time.deltaTime;
    }
}
