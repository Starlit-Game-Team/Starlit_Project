
using UnityEngine;
using UnityEngine.SceneManagement;

public class NivelSelector3D : MonoBehaviour
{
    [Header("Configuracion visual")]
    [SerializeField] private SpriteRenderer anillo;
    [SerializeField] private Color colorSeleccionado = Color.yellow;

    [Header("Interaccion")]
    [SerializeField, Min(0.01f)] private float radioSeleccion = 3f;

    [Header("Escena de destino")]
    [SerializeField] private string escenaDestino;

    private Color colorOriginal;

    public float RadioSeleccion => radioSeleccion;

    private void Awake()
    {
        if (anillo != null)
            colorOriginal = anillo.color;
    }

    public void CambiarSeleccion(bool seleccionado)
    {
        if (anillo == null)
            return;

        anillo.color = seleccionado ? colorSeleccionado : colorOriginal;
    }

    public bool ConfirmarNivel()
    {
        if (string.IsNullOrWhiteSpace(escenaDestino))
        {
            Debug.LogWarning("No hay una escena asignada.", this);
            return false;
        }

        int indice = SceneUtility.GetBuildIndexByScenePath(escenaDestino);

        if (indice >= 0 && Application.CanStreamedLevelBeLoaded(indice))
        {
            return SceneManager.LoadSceneAsync(indice) != null;
        }

#if UNITY_EDITOR
        if (UnityEditor.AssetDatabase.LoadAssetAtPath
            <UnityEditor.SceneAsset>(escenaDestino) != null)
        {
            return UnityEditor.SceneManagement.EditorSceneManager
                .LoadSceneAsyncInPlayMode(
                    escenaDestino,
                    new LoadSceneParameters(LoadSceneMode.Single)
                ) != null;
        }
#endif

        Debug.LogError("No se puede cargar: " + escenaDestino, this);
        return false;
    }
}
