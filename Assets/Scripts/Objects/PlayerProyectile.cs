using System.Collections;
using UnityEngine;

public class PlayerProyectile : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] AnimationCurve sizeCurve;
    [SerializeField] AnimationCurve moveCurve;

    Transform boss;
    ScriptMusicBeat musicController;
    float secondsBPM = 1f;
    private void Awake()
    {
        musicController = FindAnyObjectByType<ScriptMusicBeat>();
        if(musicController != null)
        {
            secondsBPM = 60f/musicController.getBPM();
        }
        else
        {
            Debug.LogError("PlayerProyectile: No musciController detected");
        }
        
        GameObject bossGO = GameObject.FindGameObjectWithTag("Boss");
        if (bossGO == null)
        {
            Debug.LogError("PlayerProyectile: No Boss detected (no GameObject with tag boss)");
            bossGO = gameObject; //por hora lo sustituyo por si mismo para que al menos el juego continue aunque sea raro
        }
        boss = bossGO.transform;
        StartCoroutine(animationCoroutine()); 
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
    float timer = 0;
    IEnumerator animationCoroutine()
    {
        Vector3 savePos = transform.position;
        Vector3 saveScale = transform.localScale;
        transform.localScale = savePos;
        while (timer < secondsBPM)
        {
            yield return null;
            timer += Time.deltaTime;
            transform.localScale =Vector3.LerpUnclamped(Vector3.zero, saveScale, sizeCurve.Evaluate(timer / (secondsBPM)));

        }
        timer = 0;
        while (timer < secondsBPM)
        {
            yield return null;
            timer += Time.deltaTime;
            transform.position = Vector3.LerpUnclamped(savePos,boss.position , moveCurve.Evaluate(timer / (secondsBPM)));

        }
        //TODO: el efecto que le queramos hacer al enemigo
        ScriptBoss bossScript = boss.GetComponent<ScriptBoss>();
        if(bossScript != null)
        {
            bossScript.damage(1);
        }
        Destroy(gameObject);
    }
}
