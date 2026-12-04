using System;
using System.Collections;
using System.Linq;
using TreeEditor;
using UnityEngine;

[RequireComponent(typeof(ScriptMovimiento))]
public class ScriptMeteorite : MonoBehaviour
{
    [SerializeField] int damage = 1;
    [SerializeField] int beatTimer = 3;
    
    [SerializeField] Material tileMaterial;
    ScriptMovimiento movementController;
    ScriptMovimiento player;
    ScriptMusicBeat musicController;

    ScriptFloorTile currentTile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        movementController = GetComponent<ScriptMovimiento>();
        player = FindAnyObjectByType<ScriptPlayerController>().GetComponent<ScriptMovimiento>();


        ScriptMusicBeat.halfBeat += halfBeatDetected;
        musicController = FindAnyObjectByType<ScriptMusicBeat>();

        movementController.moveToTile(FindAnyObjectByType<ScriptDanceFloorController>().getAnyTile());

        currentTile = movementController.getTileCurrentlyOn().GetComponent<ScriptFloorTile>();
        float duration = (60f/musicController.getBPM()) * ((float)beatTimer + 1f);
        currentTile.changeColor(duration, 0, tileMaterial, currentTile.gameObject, priority: 2);
        currentTile.changeSize(duration, 0, 3, currentTile.gameObject, priority: 2);
        foreach (GameObject tile in currentTile.getAllNeigbours())
        {
            if(tile != null)
            {
                ScriptFloorTile tileS = tile.GetComponent<ScriptFloorTile>();
                tileS.changeColor(duration, 0, tileMaterial, currentTile.gameObject, priority: 2);
                tileS.changeSize(duration, 0, 2, currentTile.gameObject, priority: 2);
            }
        }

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
        beatTimer--;
        if (beatTimer ==0)
        {
            StartCoroutine(animationCoroutine());
        }
    }
    IEnumerator animationCoroutine()
    {
        float BPM = 60f/musicController.getBPM();
        float timer = BPM;
        Vector3 savePos = transform.position;
        Vector3 endPos = new Vector3(savePos.x, currentTile.transform.position.y, savePos.z);

        Vector3 saveScale = transform.localScale;

        while (timer> 0)
        {
            yield return null;
            timer -= Time.deltaTime;
            transform.position = Vector3.Lerp(endPos, savePos, timer / BPM);
            
        }
        GameObject playerCurrentTile = player.getTileCurrentlyOn();

        if(playerCurrentTile == currentTile.gameObject || (currentTile.getAllNeigbours().Contains(playerCurrentTile))){
            hurtPlayer();
        }
        timer = BPM / 4f;
        

        currentTile.changeColor(BPM/4f, 0, tileMaterial, currentTile.gameObject,4, true, priority: 2);
        currentTile.changeSize(BPM / 4f, 0, 4, currentTile.gameObject, 4, true, priority: 2);
        while (timer > 0)
        {
            yield return null;
            timer -= Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.zero, saveScale, timer / (BPM / 4f));

        }

        Destroy(gameObject);

    }

    private void hurtPlayer()
    {
        ScriptLive sL = FindAnyObjectByType<ScriptLive>();
        if (sL != null)
        {
            sL.addLive(damage * -1);
        }
    }
}
