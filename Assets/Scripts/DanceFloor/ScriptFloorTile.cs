using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class ScriptFloorTile : MonoBehaviour
{
    [SerializeField]
    Material[] Materials = new Material[2];
    ScriptDanceFloorController controller;
    [SerializeField]
    AnimationCurve sizeCurve;
    [SerializeField] GameObject[] NeighbourTiles = new GameObject[4];
    /*
     * 0 --> Front
     * 1 --> Right
     * 2 --> Back
     * 3 --> Left
     */
    [SerializeField] GameObject[] DiagonalNeighbourTiles = new GameObject[4];
    /*
     * 0 --> UpperLeft
     * 1 --> UpperRight
     * 2 --> DownLeft
     * 3 --> DownRight
     */



    Vector3 saveSize;
    MeshRenderer renderer;
    private void Awake()
    {
        renderer = GetComponent<MeshRenderer>();
        saveSize = transform.localScale;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        changeColor(0.05f, 0f, Materials[1], gameObject, 100);
    }

    #region neigbour setting

    public void setNeigbours(GameObject[] neighbours, GameObject[] diagonalNeighbours)
    {
        if( neighbours.Length != 4)
        {
            Debug.LogError($"Invalid array length. Expected: 4; Received: {neighbours.Length}");
        }
        if (diagonalNeighbours.Length != 4)
        {
            Debug.LogError($"Invalid array length. Expected: 4; Received: {diagonalNeighbours.Length}");
        }
        for (int i =0; i< neighbours.Length; i++)
        {
            if (neighbours[i] != null)
            {
                if (neighbours[i].GetComponent<ScriptFloorTile>() != null)
                {
                    NeighbourTiles[i] = neighbours[i];
                }
                else
                {
                    Debug.LogError("Invalid action: Tried to assign a gameobject without the floorTile script as a neighbour");
                }
                
            }
            if (diagonalNeighbours[i] != null)
            {
                if (diagonalNeighbours[i].GetComponent<ScriptFloorTile>() != null)
                {
                    DiagonalNeighbourTiles[i] = diagonalNeighbours[i];
                }
                else
                {
                    Debug.LogError("Invalid action: Tried to assign a gameobject without the floorTile script as a neighbour");
                }

            }
        }
    }
    public void setController(ScriptDanceFloorController controller)
    {
        this.controller = controller;
    }

    public GameObject getNeigbour(int index)
    {
        return NeighbourTiles[index];
    }
    public GameObject[] getAllNeigbours()
    {
        return NeighbourTiles.Concat(DiagonalNeighbourTiles).ToArray();
    }

    #endregion


    #region effects
    #region color
    int colorLock = -1;
    Coroutine ChangeColorCoroutineSaver;
    public void changeColor(float time, float delay, Material material, GameObject originN, int distance = 0, bool squared = false, int priority = -1)
    {
        if (colorLock>priority)
        {
            return;
        }
        if(material == null)
        {
            material = Materials[1];
        }
        /*if (ChangeColorCoroutineSaver == null)
        {
            ChangeColorCoroutineSaver = StartCoroutine(ChangeColorCoroutine(time, delay, material, originN, repeatWave));
        }*/

        if(ChangeColorCoroutineSaver != null )
        {
            StopCoroutine(ChangeColorCoroutineSaver);
        }
        if (squared)
        {
            ChangeColorCoroutineSaver = StartCoroutine(ChangeColorSquaredCoroutine(time, delay, material, originN, distance, priority));
        }
        else
        {
            ChangeColorCoroutineSaver = StartCoroutine(ChangeColorCoroutine(time, delay, material, originN, distance, priority));
        }


    }
    IEnumerator ChangeColorCoroutine(float time, float delay, Material material, GameObject originN, int distance, int priority = 0)
    {
        colorLock = priority;
        yield return new WaitForSeconds(delay);
        ChangeMaterial(material);
        yield return new WaitForSeconds(time);
        ChangeMaterial(Materials[0]);
        if (distance>0)
        {
            if (originN != null)
            {
                Vector3 normalVectorFromOrigin = (transform.position - originN.transform.position).normalized;
                
                //esta parte del codigo es para que los tiles con un eje en comun lideren la onda hacia el exterior (eje de las y)
                if (normalVectorFromOrigin.x == 0) //el origen esta en la misma linea horizontal
                {
                    if (normalVectorFromOrigin.z >= 0) // el origen esta atras
                    {
                        if (NeighbourTiles[0] != null)
                        {
                            NeighbourTiles[0].GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance, priority:priority);
                        }
                        
                    }
                    if (normalVectorFromOrigin.z <= 0) // el origen esta delante
                    {
                        if (NeighbourTiles[2] != null)
                        {
                            NeighbourTiles[2].GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance, priority: priority);
                        }
                    }
                }

                //esta parte es para repetir la expansion sobre el eje de las x
                //para que te hagas una idea esto solo hace una onda expansiba en horizontal
                if (normalVectorFromOrigin.x >= 0)
                {
                    if (NeighbourTiles[1] != null)
                    {
                        NeighbourTiles[1].GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance, priority: priority);
                    }
                }
                if (normalVectorFromOrigin.x <= 0)
                {
                    if (NeighbourTiles[3] != null)
                    {
                        NeighbourTiles[3].GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance, priority: priority);
                    }
                }

            }
            else
            {
                Debug.LogError("Invalid action: neighbor is null while repeatWave is true ");
            }

        }
        colorLock = -1;
        ChangeColorCoroutineSaver = null;
    }
    IEnumerator ChangeColorSquaredCoroutine(float time, float delay, Material material, GameObject originN, int distance, int priority = 0)
    {
        colorLock = priority;
        yield return new WaitForSeconds(delay);
        ChangeMaterial(material);
        yield return new WaitForSeconds(time);
        ChangeMaterial(Materials[0]);
        if (distance > 0)
        {
            if (originN != null)
            {
                Vector3 saveVector3Normalized = (transform.position - originN.transform.position).normalized;
                Vector2 normalVectorFromOrigin = new Vector2(saveVector3Normalized.x, saveVector3Normalized.z);

                //esta parte del codigo sirve para que los tiles en diagonales perfectas expandan la onda
                if (Mathf.Approximately( Mathf.Abs(normalVectorFromOrigin.x) , Mathf.Abs(normalVectorFromOrigin.y)))
                {
                    if(originN == gameObject)
                    {
                        foreach (GameObject n in DiagonalNeighbourTiles)
                        {
                            if (n != null)
                            {
                                n.GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance - 1, true, priority);
                            }
                        }
                    }
                    else
                    {
                        int index = 0;
                        index += normalVectorFromOrigin.y > 0 ? 0 : 2;
                        index += normalVectorFromOrigin.x > 0 ? 1 : 0;
                        if(DiagonalNeighbourTiles[index]!= null)
                        {
                            DiagonalNeighbourTiles[index].GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance - 1, true, priority);
                        }
                        
                    }
                }

                //en esta parte las tiles se expanden hacia la direccion mas pronunciada que tienen de distancia al nodo de origen
                //(si esta mas arriba que izquierda, derecha o abajo, llamara al nodo de enfrente)
                
                if (Mathf.Abs(normalVectorFromOrigin.x) > Mathf.Abs(normalVectorFromOrigin.y) || Mathf.Approximately(Mathf.Abs(normalVectorFromOrigin.x) , Mathf.Abs(normalVectorFromOrigin.y)))
                {
                    if (normalVectorFromOrigin.x >= 0)
                    {
                        if (NeighbourTiles[1] != null)
                        {
                            NeighbourTiles[1].GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance - 1, true, priority);
                        }
                    }
                    if (normalVectorFromOrigin.x <= 0)
                    {
                        if (NeighbourTiles[3] != null)
                        {
                            NeighbourTiles[3].GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance - 1, true, priority);
                        }
                    }
                }
                if (Mathf.Abs(normalVectorFromOrigin.x) < Mathf.Abs(normalVectorFromOrigin.y) || Mathf.Approximately(Mathf.Abs(normalVectorFromOrigin.x), Mathf.Abs(normalVectorFromOrigin.y)))
                {
                    if (normalVectorFromOrigin.y >= 0)
                    {
                        if (NeighbourTiles[0] != null)
                        {
                            NeighbourTiles[0].GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance - 1, true, priority);
                        }
                    }
                    if (normalVectorFromOrigin.y <= 0)
                    {
                        if (NeighbourTiles[2] != null)
                        {
                            NeighbourTiles[2].GetComponent<ScriptFloorTile>().changeColor(time, delay, material, originN, distance - 1, true, priority);
                        }
                    }
                }

            }
            else
            {
                Debug.LogError("Invalid action: neighbor is null while repeatWave is true ");
            }

        }
        colorLock = -1;
        ChangeColorCoroutineSaver = null;
    }

    #endregion

    #region Size
    int sizeLock = -1;
    Coroutine ChangeSizeCoroutineSaver;
    public void changeSize(float time, float delay, float sizeMultiplier, GameObject originN, int distance = 0, bool squared = false, int priority = -1)
    {
        if (sizeLock > priority)
        {
            return;
        }
        /*if (ChangeSizeCoroutineSaver == null)
        {
            ChangeSizeCoroutineSaver = StartCoroutine(ChangeSizeCoroutine(time, delay, originN, repeatWave));
        }*/
        if (ChangeSizeCoroutineSaver != null)
        {
            StopCoroutine(ChangeSizeCoroutineSaver);
        }
        if (squared)
        {
            ChangeSizeCoroutineSaver = StartCoroutine(ChangeSizeSquaredCoroutine(time, delay, sizeMultiplier, originN, distance, priority));
        }
        else
        {
            ChangeSizeCoroutineSaver = StartCoroutine(ChangeSizeCoroutine(time, delay, sizeMultiplier, originN, distance, priority));
        }
    }
    IEnumerator ChangeSizeCoroutine(float time, float delay, float sizeMultiplier, GameObject originN, int distance, int priority)
    {
        sizeLock = priority;
        yield return new WaitForSeconds(delay);
        float timer = 0;
        while(timer < time)
        {
            transform.localScale = new Vector3(saveSize.x, saveSize.y * (sizeCurve.Evaluate(timer / time)* sizeMultiplier), saveSize.z);
            timer += Time.deltaTime;
            yield return null;
        }
        transform.localScale = saveSize;

        if (distance > 0)
        {
            if (originN != null)
            {
                Vector3 normalVectorFromOrigin = (transform.position - originN.transform.position).normalized;

                //esta parte del codigo es para que los tiles con un eje en comun lideren la onda hacia el exterior (eje de las y)
                if (normalVectorFromOrigin.x == 0) //el origen esta en la misma linea horizontal
                {
                    if (normalVectorFromOrigin.z >= 0) // el origen esta atras
                    {
                        if (NeighbourTiles[0] != null)
                        {
                            NeighbourTiles[0].GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier, originN, distance-1, priority:priority);
                        }

                    }
                    if (normalVectorFromOrigin.z <= 0) // el orifen esta delante
                    {
                        if (NeighbourTiles[2] != null)
                        {
                            NeighbourTiles[2].GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier, originN, distance-1, priority: priority);
                        }
                    }
                }

                //esta parte es para repetir la expansion sobre el eje de las x
                //para que te hagas una idea esto solo hace una onda expansiba en horizontal
                if (normalVectorFromOrigin.x >= 0)
                {
                    if (NeighbourTiles[1] != null)
                    {
                        NeighbourTiles[1].GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier, originN, distance - 1, priority: priority);
                    }
                }
                if (normalVectorFromOrigin.x <= 0)
                {
                    if (NeighbourTiles[3] != null)
                    {
                        NeighbourTiles[3].GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier, originN, distance - 1, priority: priority);
                    }
                }

            }
            else
            {
                Debug.LogError("Invalid action: neighbor is null while repeatWave is true ");
            }

        }
        sizeLock = -1;
        ChangeSizeCoroutineSaver = null;
    }
    IEnumerator ChangeSizeSquaredCoroutine(float time, float delay, float sizeMultiplier, GameObject originN, int distance, int priority)
    {
        sizeLock = priority;
        yield return new WaitForSeconds(delay);
        float timer = 0;
        while (timer < time)
        {
            transform.localScale = new Vector3(saveSize.x, saveSize.y * (sizeCurve.Evaluate(timer / time)* sizeMultiplier), saveSize.z);
            timer += Time.deltaTime;
            yield return null;
        }
        transform.localScale = saveSize;

        if (distance > 0)
        {
            if (originN != null)
            {
                Vector3 saveVector3Normalized = (transform.position - originN.transform.position).normalized;
                Vector2 normalVectorFromOrigin = new Vector2(saveVector3Normalized.x, saveVector3Normalized.z);

                //esta parte del codigo sirve para que los tiles en diagonales perfectas expandan la onda
                if (Mathf.Approximately(Mathf.Abs(normalVectorFromOrigin.x), Mathf.Abs(normalVectorFromOrigin.y)))
                {
                    if (originN == gameObject)
                    {
                        foreach (GameObject n in DiagonalNeighbourTiles)
                        {
                            if (n != null)
                            {
                                n.GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier, originN, distance - 1, true, priority);
                            }
                        }
                    }
                    else
                    {
                        int index = 0;
                        index += normalVectorFromOrigin.y > 0 ? 0 : 2;
                        index += normalVectorFromOrigin.x > 0 ? 1 : 0;
                        if (DiagonalNeighbourTiles[index] != null)
                        {
                            DiagonalNeighbourTiles[index].GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier, originN, distance - 1, true, priority);
                        }

                    }
                }

                //en esta parte las tiles se expanden hacia la direccion mas pronunciada que tienen de distancia al nodo de origen
                //(si esta mas arriba que izquierda, derecha o abajo, llamara al nodo de enfrente)

                if (Mathf.Abs(normalVectorFromOrigin.x) > Mathf.Abs(normalVectorFromOrigin.y) || Mathf.Approximately(Mathf.Abs(normalVectorFromOrigin.x), Mathf.Abs(normalVectorFromOrigin.y)))
                {
                    if (normalVectorFromOrigin.x >= 0)
                    {
                        if (NeighbourTiles[1] != null)
                        {
                            NeighbourTiles[1].GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier, originN, distance - 1, true, priority);
                        }
                    }
                    if (normalVectorFromOrigin.x <= 0)
                    {
                        if (NeighbourTiles[3] != null)
                        {
                            NeighbourTiles[3].GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier,originN, distance - 1, true, priority);
                        }
                    }
                }
                if (Mathf.Abs(normalVectorFromOrigin.x) < Mathf.Abs(normalVectorFromOrigin.y) || Mathf.Approximately(Mathf.Abs(normalVectorFromOrigin.x), Mathf.Abs(normalVectorFromOrigin.y)))
                {
                    if (normalVectorFromOrigin.y >= 0)
                    {
                        if (NeighbourTiles[0] != null)
                        {
                            NeighbourTiles[0].GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier, originN, distance - 1, true, priority);
                        }
                    }
                    if (normalVectorFromOrigin.y <= 0)
                    {
                        if (NeighbourTiles[2] != null)
                        {
                            NeighbourTiles[2].GetComponent<ScriptFloorTile>().changeSize(time, delay, sizeMultiplier, originN, distance - 1, true, priority);
                        }
                    }
                }

            }
            else
            {
                Debug.LogError("Invalid action: neighbor is null while repeatWave is true ");
            }

        }
        sizeLock = -1;
        ChangeSizeCoroutineSaver = null;
    }


    #endregion

    void ChangeMaterial(Material material)
    {
        Material materialOld = renderer.material;
        renderer.material = material;
        Destroy(materialOld);
    }
    #endregion
}
