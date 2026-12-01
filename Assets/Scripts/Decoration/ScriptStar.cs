using System.Collections;
using UnityEngine;

public class ScriptStar : MonoBehaviour
{
    [Range(0.1f, 2f)]
    [SerializeField] float waitTime = 1f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(jumpRotationCoroutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator jumpRotationCoroutine()
    {
        yield return new WaitForSeconds(Random.Range(0f, waitTime));
        Vector3 r = new Vector3(0, 0, 45f);
        while (true)
        {
            transform.Rotate(r);
            yield return new WaitForSeconds(waitTime);
            transform.Rotate(-r);
            yield return new WaitForSeconds(waitTime);
        }
    }
}
