using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScriptCastSpells : MonoBehaviour
{
    [SerializeField] InputActionReference castInput;
    [SerializeField] GameObject[] prefabOrbsUDLR;
    [SerializeField] List<CastLinkSpell> spells;

    List<GameObject> orbsAlive = new List<GameObject>(); 
    ScriptMusicBeat musicController;
    List<Direction> cast = new List<Direction>();


    float rotation = 0f;
    private void Awake()
    {
        
        musicController = FindAnyObjectByType<ScriptMusicBeat>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rotation += Time.deltaTime* 360f;
        rotation %= 360f;
        //Debug.Log(rotation);
        int numberOfOrbs = orbsAlive.Count;
        for(int i = 0; i < numberOfOrbs; i++)
        {
            orbsAlive[i].transform.rotation  = Quaternion.Euler(0, rotation +(360f* ((float)i/numberOfOrbs)), 0);
        }
    }
    private void OnEnable()
    {
        castInput.action.started += castOrb;
    }
    private void OnDisable()
    {
        castInput.action.started += castOrb;
    }

    private void castOrb(InputAction.CallbackContext context) //TODO: esto se va a tener que cambiar si vamos a hacer que detecte si es a tiempo y a contratiempo
    {
        if (musicController.onTempo()) 
        {
            addOrb(Utilities.formVector2ToDirection(context.ReadValue<Vector2>()));
        }
        else
        {
            ResetOrbs(true);
        }

    }

    private void addOrb(Direction OrbDir)
    {
        cast.Add(OrbDir);
        Debug.Log($"orb number {Utilities.fromDirectionToInt(OrbDir)} casted");
        orbsAlive.Add(Instantiate(prefabOrbsUDLR[Utilities.fromDirectionToInt(OrbDir)], transform));
        bool anymatch = false;

        foreach(CastLinkSpell spell in spells)
        {
            if (matchCast(spell.spellData.castSequence, cast))
            {
                anymatch = true;
                if(spell.spellData.castSequence.Length == cast.Count)
                {
                    spell.onCastSpell?.Invoke(orbsAlive.ToArray());
                    ResetOrbs(false);
                    return;
                }
            }
        }
        if (!anymatch)
        {
            ResetOrbs(true);
        }
        


    }

    private bool matchCast(Direction[] finalCast, List<Direction>directionCast)
    {
        if(finalCast.Length < directionCast.Count)
        {
            return false;
        }
        
        for (int i = 0; i < directionCast.Count; i++)
        {
            if (finalCast[i] != directionCast[i])
            {
                return false;
            }
        }
        return true;
    }

    private void ResetOrbs(bool destroyOrbs)
    {
        if (destroyOrbs)
        {
            foreach (GameObject orb in orbsAlive)
            {
                Destroy(orb);
            }
        }
        
        orbsAlive.Clear();
        cast.Clear();
    }

    
}
