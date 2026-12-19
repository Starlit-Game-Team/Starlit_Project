
using UnityEngine;
using UnityEngine.SceneManagement;

public class NivelSelector2D : MonoBehaviour
{
    [Header("Escena de destino")]
    [SerializeField] private string escenaDestino;

    [Header("Configuracion visual")]
    [SerializeField] private SpriteRenderer icono;
    [SerializeField] private Color colorSeleccionado = Color.yellow;

    private Color colorOriginal;

    private void Awake()
    {
        if (icono != null)
            colorOriginal = icono.color;
    }

    public void CambiarSeleccion(bool seleccionado)
    {
        if (icono == null)
            return;

        icono.color = seleccionado
            ? colorSeleccionado
            : colorOriginal;
    }

    public bool ConfirmarNivel()
    {
        if (string.IsNullOrWhiteSpace(escenaDestino))
        {
            Debug.LogWarning("No hay una escena asignada.", this);
            return false;
        }

        int indice = SceneUtility.GetBuildIndexByScenePath(escenaDestino);

        if (indice >= 0)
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
