using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScriptTimeOutMeter : MonoBehaviour
{
    TextMeshProUGUI textCount;
    ScriptMusicBeat musicController;
    Image image;
    private void Awake()
    {
        textCount = GetComponentInChildren<TextMeshProUGUI>();
        image = GetComponentInChildren<Image>();

        musicController = FindAnyObjectByType<ScriptMusicBeat>();
        
        if (textCount == null)
        {
            Debug.LogError("TimeOutMeter: no child has a text component");
        }
        if(musicController == null)
        {
            Debug.LogError("TimeOutMeter: no music controller detected");
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    int countDown = 6;
    float timer;
    // Update is called once per frame
    void Update()
    {
        timer -= Time.unscaledDeltaTime;
        if(countDown > 0 && timer <=0)
        {
            countDown--;
            timer = 1f;
            textCount.text = countDown.ToString();
        }
        image.fillAmount = Mathf.Clamp01(timer);
        if (countDown <= 0)
        {
            Time.timeScale = 1f;
            musicController.GetComponent<AudioSource>().Play();
            gameObject.SetActive(false);
        }


    }
    private void OnEnable()
    {
        countDown = 6;
        timer = 0f; //no creo que sea realmente necesario pero por si acaso
        Time.timeScale = 0f;
        musicController.GetComponent<AudioSource>().Pause();
    }
}
