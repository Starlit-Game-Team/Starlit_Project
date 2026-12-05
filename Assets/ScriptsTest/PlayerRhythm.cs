using UnityEngine;


public class PlayerRhythm : MonoBehaviour
{
    
    [SerializeField] private InputManagerSO inputManager;
    [SerializeField] private Rhythm_Manager rhythmManager;
    [SerializeField] private AudioClip onWrongBeatAudio;
    [SerializeField] private AudioClip onCorrectBeatAudio;
    private AudioSource audioSource;
    private ScriptMovimiento scriptMovimiento;

    void OnEnable()
    {
        // if (rhythmManager.intervals[0] != null)
        // {
        //     Debug.Log("PlayerRhythm OnEnable" + rhythmManager.intervals[0].beatDivision);
        //     rhythmManager.intervals[0].onCorrectBeat.AddListener(OnCorrectBeat);
        //     rhythmManager.intervals[0].onWrongBeat.AddListener(OnWrongBeat);
        // }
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
    public void OnCorrectBeat()
    {
        Debug.Log("PlayerTest: Correct Beat!");
        if (onCorrectBeatAudio != null)
        {
            PlaySound(onCorrectBeatAudio);
        }
    }
    public void OnWrongBeat()
    {
        Debug.Log("PlayerTest: Wrong Beat!");
        if (onWrongBeatAudio != null)
        {
            PlaySound(onWrongBeatAudio);
        }
    }
}
