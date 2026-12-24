using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScriptMovimiento : MonoBehaviour
{
    
    [SerializeField] private InputManagerSO inputManager;
    [SerializeField] private Rhythm_Manager rhythmManager;
    GameObject tileCurrentlyOn;
    ScriptDanceFloorController controller;
    
    // ScriptMusicBeat musicController;

    float moveCooldown = 0f;

    private void Awake()
    {
        controller = FindAnyObjectByType<ScriptDanceFloorController>();
        // musicController = FindAnyObjectByType<ScriptMusicBeat>();
        inputManager.OnMove += TryMove;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tileCurrentlyOn = controller.getAnyTile();
        
        // inputManager.OnAttackStar += Attack;
        // inputManager.OnDefenseStar += Defense;
        // inputManager.OnAgilityStar += Agility;
        if(tileCurrentlyOn == null)
        {

            //tileCurrentlyOn = controller.getAnyTile();
            MoveToTile(controller.getAnyTile());
        }
        
        //Debug.Log($"{gameObject.name} object go to {tileCurrentlyOn.name}");
    }

    // Update is called once per frame
    void Update()
    {
        moveCooldown -= Time.deltaTime;
    }


    private void MoveDirection(Vector2 direction)
    {
        GameObject nextTile = controller.getNextMoveTile(tileCurrentlyOn, direction);
        MoveToTile(nextTile);
    }


    private void TryMove(Vector2 direction)
    {
        Vector2 movementInput = direction;
        if (moveCooldown < 0)
        {
            movementInput = Mathf.Abs(movementInput.x) >= (Mathf.Abs(movementInput.y)) ? new Vector2((Mathf.Abs(movementInput.x) / movementInput.x), 0) : new Vector2(0, (Mathf.Abs(movementInput.y) / movementInput.y));
            MoveDirection(movementInput);
        }
        else
        {
            if (moveCooldown < 0)
            {
                moveCooldown = 60f / rhythmManager.getBPM() * 0.75f;
            }

        }
    }

    public void MoveDirection(Vector2 direction, Material material = null)
    {
        GameObject nextTile = controller.getNextMoveTile(tileCurrentlyOn, direction);
        if(tileCurrentlyOn == nextTile)
        {
            return;
        }
        MoveToTile(nextTile, material);


    }



    Coroutine saveMoveCoroutine;
    public void MoveToTile(GameObject tile, Material material = null)
    {
        tileCurrentlyOn = tile;
        Vector3 post = tile.transform.position;
        //transform.position = new Vector3(post.x, transform.position.y, post.z);
        if(saveMoveCoroutine!= null)
        {
            StopCoroutine(saveMoveCoroutine);
        }
        saveMoveCoroutine = StartCoroutine(MoveCoroutine(transform, new Vector3(post.x, transform.position.y, post.z)));

        //esto de aqui es para hacer una ola de efecto de tamaño y color, pero por ahora voy a bloquearño a tan solo el jugador
        if (gameObject.CompareTag("Player")) //estos ifs son temporales, hay que mover este comportamiento a cada respectivo script
        {
            ScriptFloorTile sft = tile.GetComponent<ScriptFloorTile>();
            float BPMratio = 60f / rhythmManager.getBPM();
            sft.changeColor(BPMratio/4f, 0f, material, tile, 100, false);
            sft.changeSize(BPMratio / 4f, 0f, 1f, tile, 100, false);
        }
        if (material != null)
        {
            ScriptFloorTile sft = tile.GetComponent<ScriptFloorTile>();
            float BPMratio = 60f / rhythmManager.getBPM();
            sft.changeColor(BPMratio, 0f, material, tile, 0, priority:1);
            sft.changeSize(BPMratio, 0f, 1f,tile, 0);
        }

    }
    IEnumerator MoveCoroutine(Transform tarjet, Vector3 endPos)
    {
        float endTime = (60f / rhythmManager.getBPM())/10f;
        float timermove = 0;
        Vector3 savePos = tarjet.transform.position;
        while(timermove< endTime)
        {
            yield return null;
            timermove += Time.deltaTime;
            tarjet.position = Vector3.Lerp(savePos, endPos, timermove/endTime);
        }
        saveMoveCoroutine = null;
    }

    public GameObject getTileCurrentlyOn()
    {
        return tileCurrentlyOn;
    }
    
}
