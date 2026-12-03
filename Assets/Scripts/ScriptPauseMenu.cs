using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ScriptPauseMenu : MonoBehaviour
{


    //si veis este codigo es bastante enrevesado es porque quiero que de cara al inspector todo sea mas facil de manejar

    [SerializeField] private InputActionReference activateMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject[] listOfMenus;

    [SerializeField] ScriptTimeOutMeter timeOutMeter;


    AudioSource musicController;
    private void Awake()
    {

        ScriptMusicBeat scriptMusicController = FindAnyObjectByType<ScriptMusicBeat>();
        if(scriptMusicController == null)
        {
            Debug.LogError("PauseMenu: musicController not detected");
            return;
        }
        musicController = scriptMusicController.GetComponent<AudioSource>();



    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (listOfMenus == null)
        {
            Debug.LogError("PauseMenu: no submenus entries detected");
            return;
        }

        showSubMenu(listOfMenus[0]);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        activateMenu.action.started += showHidePauseMenu;
    }
    private void OnDisable()
    {
        activateMenu.action.started -= showHidePauseMenu;
    }


    private void showHidePauseMenu(InputAction.CallbackContext ctx)
    {
        bool objective = !pauseMenu.activeSelf;
        Time.timeScale = objective ? 0: 1;
        if(timeOutMeter != null && !objective)
        {
            timeOutMeter.gameObject.SetActive(true);
        }
        else if(musicController != null)
        {
            if (objective)
            {
                musicController.Pause();
            }
            else
            {
                musicController.Play();
            }
        }

        pauseMenu.SetActive(objective);
    }


    public void showSubMenu(GameObject subMenuGO)
    {
        
        if (subMenuGO == null)
        {
            Debug.LogError("PauseMenu: The subMenu is null");
        }
        foreach (GameObject smgo in listOfMenus)
        {
            smgo.SetActive(smgo == subMenuGO);
        }
        
    }
}
