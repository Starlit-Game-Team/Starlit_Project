using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.InputSystem;

public class ScriptCastSpells : MonoBehaviour
{
    const int ATTACK_ORB = 0, DEFENSE_ORB = 1, AGILITY_ORB = 2;
    [SerializeField] InputManagerSO castInput;
    [SerializeField] GameObject[] prefabOrbsUDLR;
    [SerializeField] List<CastLinkSpell> spells;
    [SerializeField] Rhythm_Manager rhythmManager;

    [SerializeField] private int maxAbilities = 3;
    public List<Ability> abilityPile { get; private set; }

    List<GameObject> orbsAlive = new List<GameObject>(); 
    // ScriptMusicBeat musicController;
    
    List<Direction> cast = new List<Direction>();


    float rotation = 0f;
    private void Awake()
    {
        
        // musicController = FindAnyObjectByType<ScriptMusicBeat>();
        abilityPile = new List<Ability>();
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
        Debug.Log("ScriptCastSpells OnEnable: " + rhythmManager.intervals.Count);
        if (rhythmManager.intervals != null )
        {
            Intervals actionInterval = rhythmManager.intervals.FirstOrDefault(i => i.beatDivision == rhythmManager.actionDivision);
            actionInterval.onCorrectBeat.AddListener(CastOrb);
            actionInterval.onWrongBeat.AddListener(OnWrongBeatAction);
        }
    }
    private void OnDisable()
    {
        if (rhythmManager.intervals != null)
        {
            Intervals actionInterval = rhythmManager.intervals.FirstOrDefault(i => i.beatDivision == rhythmManager.actionDivision);
            actionInterval.onCorrectBeat.RemoveListener(CastOrb);
            actionInterval.onWrongBeat.RemoveListener(OnWrongBeatAction);
        }
    }

    private void CastAttackOrb() => CastOrb(ATTACK_ORB);
    private void CastDefenseOrb() => CastOrb(DEFENSE_ORB);
    private void CastAgilityOrb() => CastOrb(AGILITY_ORB);

    private void CastOrb(int orbType)
    {
        Debug.Log("Casting orb of type: " + orbType);
        addOrb(orbType);
    }
    private void OnWrongBeatAction()
    {
        ResetOrbs(true);
    }

    private void addOrb(int orbType)
    {
        Debug.Log("Adding orb of type: " + orbType);
        // cast.Add(OrbDir);
        // orbsAlive.Add(Instantiate(prefabOrbsUDLR[Utilities.fromDirectionToInt(OrbDir)], transform));
        // bool anymatch = false;

        // foreach(CastLinkSpell spell in spells)
        // {
        //     if (matchCast(spell.spellData.castSequence, cast))
        //     {
        //         anymatch = true;
        //         if(spell.spellData.castSequence.Length == cast.Count)
        //         {
        //             spell.onCastSpell?.Invoke(orbsAlive.ToArray());
        //             ResetOrbs(false);
        //             return;
        //         }
        //     }
        // }
        // if (!anymatch)
        // {
        //     ResetOrbs(true);
        // }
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
    public void newAbility(Ability ability)
    {
        if (abilityPile == null)
        {
            Debug.LogWarning("Ability pile is null. Initializing a new list.");
            abilityPile = new List<Ability>();
        }
        if (abilityPile.Count >= maxAbilities)
        {
            Debug.LogWarning("Ability pile is full. Cannot add new ability.");
            abilityPile.RemoveAt(abilityPile.Count - 1);
        }
        abilityPile.Insert(0, ability);
    }
    public void executeAbility()
    {
        if (abilityPile == null)
        {
            Debug.Log("Ability pile is null. Executing regular attack.");
            return;
        }
        Debug.Log("Executing abilities in the pile:" + abilityPile[0].name);
        abilityPile.RemoveAt(0);
    }
}
