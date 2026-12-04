using UnityEngine;
using UnityEngine.Events;

public class Rhythm_Manager : MonoBehaviour
{
    [SerializeField] private float bpm;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Intervals[] intervals;
    [SerializeField] private InputManagerSO inputManager;
    [SerializeField] private float threshold = 0.1f;
    [SerializeField] private float mainBeatDivision = 1.0f;

    public static Rhythm_Manager rm;
    
    private void OnEnable()
    {
        rm = this;
        inputManager.OnMove += CheckOnBeatMove;
        // inputManager.OnAttackStar += CheckOnBeat;
        // inputManager.OnDefenseStar += CheckOnBeat;
        // inputManager.OnAgilityStar += CheckOnBeat;
    }
    private void Update()
    {
        foreach (Intervals interval in intervals)
        {
            float sampledTime = audioSource.timeSamples / (audioSource.clip.frequency * interval.GetIntervalLength(bpm));
            interval.CheckNewInterval(sampledTime);
        }
    }
    
    private void CheckOnBeatMove()
    {
        Debug.Log("Checking on beat for Move action");
        foreach (Intervals interval in intervals)
        {
            if (interval.beatDivision == mainBeatDivision)
            {
                Debug.Log("Checking on beat for Move action with beat division: " + interval.beatDivision);
            }
        }
    }
    
    public void CheckOnBeat()
    {
        // float time = (float)rm.audioSource.timeSamples / rm.audioSource.clip.frequency;
        // float sampledTime = rm.audioSource.timeSamples /(rm.audioSource.clip.frequency * GetIntervalLength(rm.bpm));

        // float intervalLength = GetIntervalLength(bpm);
        // float intervalPos = time % intervalLength;
        // if (Mathf.Abs(intervalPos  - intervalLength) < threshold  || Mathf.Abs(intervalPos) < threshold)
        // {  
        //     // onCorrectBeat.Invoke();
        //     // songMode = true;
        //     if ((intervalLength - intervalPos) < intervalLength - threshold )
        //     {
        //         Debug.Log("Correct Beat");
        //         // newBeat = false;
        //     }
        // }
        // else
        // {
        //     // onWrongBeat.Invoke();
        // }
    }
}

[System.Serializable]
public class Intervals
{
    [SerializeField] public float beatDivision;
    [SerializeField] private UnityEvent onBeat;
    private int number;
    private bool catchUp = false;
    private bool songMode = false;
    private bool newBeat = false;
    private float threshold = 0.1f;
    public float threshold2 = 0.065f;
    private int lastInterval  = 0;
    private int currentIntervalId = 0;

    public float GetIntervalLength(float bpm)
    {
        return 60f / (bpm * beatDivision);
    }
    public void CheckNewInterval(float interval)
    {
        if(Mathf.FloorToInt(interval) != lastInterval)
        {
            if(!catchUp) {
                lastInterval = Mathf.FloorToInt(interval);
                if(beatDivision == 2.0f){
                    number = (number + 1) % 8;
                    Debug.Log("Beat Division: " + beatDivision + ", Number: " + number);
                }
                // if (songMode && newBeat && beatDivision == 0.25f){
                //     songModeEndEvent.Invoke();
                //     songMode = false;
                // }
                newBeat = true;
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
            if(beatDivision == 2.0f){
                number = (number + 1) % 8;
                Debug.Log("Beat Division: " + beatDivision + ", Number: " + number);
            }
            catchUp = true;
            newBeat = true;
            onBeat.Invoke();
        }
    }
}
    
