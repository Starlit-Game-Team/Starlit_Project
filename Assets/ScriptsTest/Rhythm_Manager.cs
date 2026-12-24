using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Rhythm_Manager : MonoBehaviour
{
    [SerializeField] private float bpm;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] public List<Intervals> intervals;
    [SerializeField] private InputManagerSO inputManager;
    [SerializeField] public float mainBeatDivision = 1.0f;
    
    [SerializeField] public float actionDivision = 2.0f;



    public static Rhythm_Manager rm;

    private void Awake()
    {
        rm = this;
    }

    private void OnEnable()
    {
        inputManager.OnMove += CheckOnBeatMove;
        inputManager.OnAttackStar += CheckOnBeatsequence;
        inputManager.OnDefenseStar += CheckOnBeatsequence;
        inputManager.OnAgilityStar += CheckOnBeatsequence;
    }

    private void OnDisable()
    {
        inputManager.OnMove -= CheckOnBeatMove;
        inputManager.OnAttackStar -= CheckOnBeatsequence;
        inputManager.OnDefenseStar -= CheckOnBeatsequence;
        inputManager.OnAgilityStar -= CheckOnBeatsequence;
    }

    private void Update()
    {
        foreach (Intervals interval in intervals)
        {
            float sampledTime = audioSource.timeSamples  / (audioSource.clip.frequency * interval.GetIntervalLength(bpm));
            interval.CheckNewInterval(sampledTime);
        }
    }
    private void CheckOnBeatMove(Vector2 direction)
    {
        Intervals interval = intervals.FirstOrDefault(i => i.beatDivision == mainBeatDivision);
        
        if (interval.beatDivision == mainBeatDivision)
        {
            float time = (float)rm.audioSource.timeSamples / rm.audioSource.clip.frequency;
            float intervalLength = interval.GetIntervalLength(bpm);
            float intervalPos = time % intervalLength;
            Debug.Log("Checking On Beat Move for interval with beatDivision: " + interval.beatDivision);
            interval.CheckOnBeat(intervalPos, intervalLength, -1);
        }
    }
    public float getBPM()
    {
        return bpm;
    }
    private void CheckOnBeatsequence(int orbId)
    {
        Intervals interval = intervals.FirstOrDefault(i => i.beatDivision == actionDivision);
        Debug.Log("Checking On Beat sequence orbId: " + orbId);
        if (interval.beatDivision == actionDivision)
        {
            float time = (float)rm.audioSource.timeSamples / rm.audioSource.clip.frequency;
            float intervalLength = interval.GetIntervalLength(bpm);
            float intervalPos = time % intervalLength;
            Debug.Log("Checking On Beat sequence for interval with beatDivision: " + interval.beatDivision);
            interval.CheckOnBeat(intervalPos, intervalLength, orbId);
        }
    }
}

[System.Serializable]
public class Intervals
{
    const float MINIMUM_BEAT = 2.0f;
    const int MAX_INTERVALS = 8;
    [SerializeField] public float beatDivision;
    [SerializeField] private UnityEvent onBeat;
    
    public UnityEvent onWrongBeat;
    public UnityEvent<int> onCorrectBeat;
    private int beatNumber = 0;
    private bool catchUp = false;
    // private bool songMode = false;
    private bool newBeat = false;
    [SerializeField] private float threshold = 0.05f;
    // private float actionThreshold = 0.05f;
    private int lastInterval  = 0;
    // private int currentIntervalId = 0;

    public float GetIntervalLength(float bpm)
    {
        return 60f / (bpm * beatDivision);
    }
    public void CheckNewInterval(float intervalId)
    {
        if(Mathf.FloorToInt(intervalId) != lastInterval)
        {
            if(!catchUp) {
                lastInterval = Mathf.FloorToInt(intervalId);
                if(beatDivision == MINIMUM_BEAT){
                    beatNumber = (beatNumber + 1) % MAX_INTERVALS;
                }
                newBeat = true;
                
            // if (beatDivision == 0.5f)
            // {
            //     Debug.Log("Main Beat Division: " + beatDivision + " New Beat: " + newBeat + " Number: " + intervalId);
            // }
                onBeat.Invoke();
            }
            catchUp = false;
        }
    }
    public void CheckInterval (float intervalId)
    {
        if(Mathf.FloorToInt(intervalId) != lastInterval)
        {
            lastInterval = Mathf.FloorToInt(intervalId);
            if(beatDivision == MINIMUM_BEAT){
                beatNumber = (beatNumber + 1) % MAX_INTERVALS;
            }
            catchUp = true;
            newBeat = true;
            onBeat.Invoke();
        }
    }
    public void CheckOnBeat(float intervalPos, float intervalLength, int orbId)
    {
        Debug.Log("Checking On Beat for interval with beatDivision: " + beatDivision + ", Interval Position: " + intervalPos + ", Interval Length: " + intervalLength);
        if (Mathf.Abs(intervalPos  - intervalLength) <  threshold  || Mathf.Abs(intervalPos) < threshold)
        {   
            onCorrectBeat.Invoke(orbId);
            if ((intervalLength - intervalPos) < intervalLength - threshold ){                
                Debug.Log("Correct Beat posterior: " + beatNumber + "in interval position: " + intervalPos);
            }
            else{
                Debug.Log("Correct Beat anterior: " + (beatNumber - 1) + "in interval position: " + intervalPos);
            }
        }
        else {
            Debug.Log("Wrong Beat: " + beatNumber + "in interval position: " + intervalPos);
            onWrongBeat.Invoke();
        }
    }
}
    
