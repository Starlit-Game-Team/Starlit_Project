using System;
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
        
        // inputManager.OnMove += Move;
        // inputManager.OnAttackStar += Attack;
        // inputManager.OnDefenseStar += Defense;
        // inputManager.OnAgilityStar += Agility;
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

    private void MoveToTile(GameObject tile)
    {
        tileCurrentlyOn = tile;
        Vector3 post = tile.transform.position;
        transform.position = new Vector3(post.x, transform.position.y, post.z);
        ScriptFloorTile sft = tile.GetComponent<ScriptFloorTile>();
        float BPMratio = 60f / rhythmManager.getBPM();
        sft.changeColor(BPMratio/4f, 0f, null, tile, true);
        sft.changeSize(BPMratio/4f, 0f, tile, true);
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
}
