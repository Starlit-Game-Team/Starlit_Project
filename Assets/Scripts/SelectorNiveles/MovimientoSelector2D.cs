
using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoSelector2D : MonoBehaviour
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
        Vector3 movimiento = new Vector3(direccion.x, direccion.y, 0f);
        transform.position += movimiento * velocidad * Time.deltaTime;
    }
}
