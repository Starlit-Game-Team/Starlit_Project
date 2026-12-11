using UnityEngine;
using Structures;

public class ScriptBoss : MonoBehaviour
{
    int fase = 0;
    int beatCounter = 0;
    [SerializeField] EnemyFase[] FacecInfo;


    private void Awake()
    {
        ScriptMusicBeat.halfBeat +=halfBeatDetected;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnDestroy()
    {
        ScriptMusicBeat.halfBeat -= halfBeatDetected;
    }

    private void halfBeatDetected()
    {
        beatCounter++;
        if(beatCounter >= FacecInfo[fase].beatPerSpawn)
        {
            beatCounter = 0;
            Instantiate(FacecInfo[fase].enemies[Random.Range(0, FacecInfo[fase].enemies.Length)]);
        }
    }

    public void damage(int damagePoints)
    {
        FacecInfo[fase].bosshp -= damagePoints;
        if(FacecInfo[fase].bosshp <= 0)
        {
            fase++;
            if(fase >= FacecInfo.Length)
            {
                //animacion de matar al boss
                Destroy(gameObject);
            }
        }
    }
}
