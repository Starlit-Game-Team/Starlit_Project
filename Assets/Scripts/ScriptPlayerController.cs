using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
[RequireComponent(typeof(ScriptMovimiento))]
public class ScriptPlayerController : MonoBehaviour
{

    [SerializeField] InputActionReference move;




    ScriptMusicBeat musicController;

    ScriptMovimiento moveScript;

    private void Awake()
    {
        moveScript = GetComponent<ScriptMovimiento>();

        musicController = FindAnyObjectByType<ScriptMusicBeat>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // moveCooldown -= Time.deltaTime;
    }

    private void OnEnable()
    {
        // move.action.started += tryMove;
        //move.action.performed += Move;
        //move.action.canceled += Move;
    }

    private void OnDisable()
    {
        // move.action.started -= tryMove;
        //move.action.performed -= Move;
        //move.action.canceled -= Move;
    }
}
