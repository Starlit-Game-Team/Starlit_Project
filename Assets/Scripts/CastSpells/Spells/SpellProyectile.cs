using System.Collections;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class SpellProyectile : MonoBehaviour
{
    [SerializeField] GameObject prefabProyectile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void castProyectile(GameObject[] orbs)
    {
        
        StartCoroutine(proyectileCoroutine(orbs)); //uso una coroutina porque habria que animar los orbes desapareciendo
    }
    IEnumerator proyectileCoroutine(GameObject[] orbs)
    {
        Vector3 castPosition = transform.position + new Vector3(0, 3, 0);
        foreach (GameObject orb in orbs) //esto luego lo cambiare a una animacion que dure un beat o asi
        {
            Destroy(orb);
        }
        yield return null; //debo hacer como minimo un yield return para mantener la coroutina
        Instantiate(prefabProyectile, castPosition, Quaternion.identity);

        
    }
}
