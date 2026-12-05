using UnityEngine;


public class PlayerTest : MonoBehaviour
{
    
    [SerializeField] private InputManagerSO inputManager;
    [SerializeField] private Rhythm_Manager rhythmManager;
    [SerializeField] private AudioClip onWrongBeatAudio;
    [SerializeField] private AudioClip onCorrectBeatAudio;
    private AudioSource audioSource;

    void OnEnable()
    {
        // inputManager.OnMove += Move;
        // inputManager.OnAttackStar += Attack;
        // inputManager.OnDefenseStar += Defense;
        // inputManager.OnAgilityStar += Agility;
        audioSource = GetComponent<AudioSource>();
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
