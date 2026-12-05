using UnityEngine;

public class LevelController : MonoBehaviour
{
    [SerializeField] private InputManagerSO inputManager;
    
    [SerializeField] private Rhythm_Manager rhythmManager;
    void OnEnable()
    {
        Debug.Log("LevelController OnEnable");
        inputManager.OnDebug += startRhythmManager;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void startRhythmManager()
    {
        Debug.Log("LevelController startRhythmManager");
        rhythmManager.enabled = true;
    }
}
