using UnityEngine;
using System.Linq;
using System.Collections.Generic;


public class PlayerRhythm : MonoBehaviour
{
    
    [SerializeField] private InputManagerSO inputManager;
    [SerializeField] private Rhythm_Manager rhythmManager;
    [SerializeField] private AudioClip onWrongBeatAudio;
    [SerializeField] private AudioClip onCorrectBeatAudio;
    [SerializeField] private AudioClip onWrongBeatActionAudio;
    [SerializeField] private AudioClip onCorrectBeatActionAudio;
    private AudioSource audioSource;
    private ScriptMovimiento scriptMovimiento;

    void OnEnable()
    {
        if (rhythmManager.intervals != null )
        {
            Intervals movementInterval = rhythmManager.intervals.FirstOrDefault(i => i.beatDivision == rhythmManager.mainBeatDivision);
            Debug.Log("PlayerRhythm OnEnable" + movementInterval.beatDivision);
            movementInterval.onCorrectBeat.AddListener(OnCorrectBeatMove);
            movementInterval.onWrongBeat.AddListener(OnWrongBeatMove);
            Intervals actionInterval = rhythmManager.intervals.FirstOrDefault(i => i.beatDivision == rhythmManager.actionDivision);
            actionInterval.onCorrectBeat.AddListener(OnCorrectBeatAction);
            actionInterval.onWrongBeat.AddListener(OnWrongBeatAction);
        }
        audioSource = GetComponent<AudioSource>();
        scriptMovimiento = GetComponent<ScriptMovimiento>();
        
    }

    void OnDisable()
    {
        // if (rhythmManager.intervals[0] != null)
        // {
        //     Debug.Log("PlayerRhythm OnDisable " + rhythmManager.intervals.Length);
        //     Debug.Log("Removing listeners from rhythmManager.intervals[0]");
        //     rhythmManager.intervals[0].onCorrectBeat.RemoveListener(OnCorrectBeat);
        //     rhythmManager.intervals[0].onWrongBeat.RemoveListener(OnWrongBeat);
        // }
    }
    void Start()
    {
        
    }
    
    void Update()
    {
        
    }

    public void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
    public void OnCorrectBeatMove()
    {
        Debug.Log("PlayerTest: Correct Beat!");
        if (onCorrectBeatAudio != null)
        {
            PlaySound(onCorrectBeatAudio);
        }
    }
    public void OnWrongBeatMove()
    {
        Debug.Log("PlayerTest: Wrong Beat!");
        if (onWrongBeatAudio != null)
        {
            PlaySound(onWrongBeatAudio);
        }
    }
    public void OnCorrectBeatAction()
    {
        Debug.Log("PlayerTest: Correct Beat Action!");
        if (onCorrectBeatActionAudio != null)
        {
            PlaySound(onCorrectBeatActionAudio);
        }
    }
    public void OnWrongBeatAction()
    {
        Debug.Log("PlayerTest: Wrong Beat Action!");
        if (onWrongBeatActionAudio != null)
        {
            PlaySound(onWrongBeatActionAudio);
        }
    }
}
