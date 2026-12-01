using System.Collections;
using UnityEngine;

public class SpellShield : MonoBehaviour
{
    [SerializeField] GameObject shield;
    [SerializeField] int durationInBeats = 12;

    ScriptMusicBeat musicController;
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
        
    }

    Coroutine saveShieldCoroutine = null;

    public void castShield(GameObject[] orbs)
    {
        if (saveShieldCoroutine != null)
        {
            StopCoroutine(saveShieldCoroutine);
        }
        saveShieldCoroutine = StartCoroutine(shiledCoroutine(orbs));
    }
    IEnumerator shiledCoroutine(GameObject[] orbs)
    {
        foreach (GameObject orb in orbs) //esto luego lo cambiare a una animacion que dure un beat o asi
        {
            Destroy(orb);
        }
        //reset de los orbes
        shield.SetActive(true);
        int numberOfBeatsDuration = 12;
        yield return new WaitForSeconds((float)numberOfBeatsDuration * (60f / musicController.getBPM()));
        shield.SetActive(false);
        saveShieldCoroutine = null;
    }
}
