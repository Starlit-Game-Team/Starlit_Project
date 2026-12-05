using UnityEngine;
using UnityEngine.Events;

public class Rhythm_Manager : MonoBehaviour
{
    [SerializeField] private float bpm;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Intervals[] intervals;
    [SerializeField] private InputManagerSO inputManager;
    [SerializeField] private float mainBeatDivision = 1f;
    [SerializeField] private float movementDivision = 0.5f;
    

    public static Rhythm_Manager rm;

    private void Awake()
    {
        rm = this;
    }

    private void OnEnable()
    {
        inputManager.OnMove += CheckOnBeatMove;
        // inputManager.OnAttackStar += CheckOnBeat;
        // inputManager.OnDefenseStar += CheckOnBeat;
        // inputManager.OnAgilityStar += CheckOnBeat;
    }
    private void Update()
    {
        foreach (Intervals interval in intervals)
        {
            float sampledTime = audioSource.timeSamples  / (audioSource.clip.frequency * interval.GetIntervalLength(bpm));
            interval.CheckNewInterval(sampledTime);
        }
    }
    
    private void CheckOnBeatMove()
    {
        foreach (Intervals interval in intervals)
        {
            if (interval.beatDivision == mainBeatDivision)
            {
                float time = (float)rm.audioSource.timeSamples / rm.audioSource.clip.frequency;
                float intervalLength = interval.GetIntervalLength(bpm);
                float intervalPos = time % intervalLength;
                Debug.Log("Checking On Beat Move for interval with beatDivision: " + interval.beatDivision);
                interval.CheckOnBeat(intervalPos, intervalLength);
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
    const float FULL_MEASURE = 1.0f;
    const int MAX_INTERVALS = 8;
    [SerializeField] public float beatDivision;
    [SerializeField] private UnityEvent onBeat;
    
    [SerializeField] private UnityEvent onWrongBeat;
    [SerializeField] private UnityEvent onCorrectBeat;
    private int beatNumber = 0;
    private bool catchUp = false;
    // private bool songMode = false;
    private bool newBeat = false;
    private float movementThreshold = 0.1f;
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
                if(beatDivision == FULL_MEASURE){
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
            if(beatDivision == FULL_MEASURE){
                beatNumber = (beatNumber + 1) % MAX_INTERVALS;
            }
            catchUp = true;
            newBeat = true;
            onBeat.Invoke();
        }
    }
    public void CheckOnBeat(float intervalPos, float intervalLength)
    {
        Debug.Log("Checking On Beat for interval with beatDivision: " + beatDivision + ", Interval Position: " + intervalPos + ", Interval Length: " + intervalLength);
        if (Mathf.Abs(intervalPos  - intervalLength) <  movementThreshold  || Mathf.Abs(intervalPos) < movementThreshold)
        {   
            
            onCorrectBeat.Invoke();
            if ((intervalLength - intervalPos) < intervalLength - movementThreshold ){
                // rm.songModeArray[ beatNumber ] = true;
                Debug.Log("Correct Beat: " + beatNumber + "in interval position: " + intervalPos);

            }
            else{
                Debug.Log("Correct Beat: " + (beatNumber - 1) + "in interval position: " + intervalPos);

            // Beat_manager.instance.songModeArray[ beatNumber -1] = true;
            }
        }
        else {
            Debug.Log("Wrong Beat: " + beatNumber + "in interval position: " + intervalPos);
            onWrongBeat.Invoke();
        }
    }
}
    
