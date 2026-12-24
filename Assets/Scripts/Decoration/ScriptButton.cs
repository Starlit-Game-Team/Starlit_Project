using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ScriptButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] float movement = 1f;
    [SerializeField] float moveTime = 1f;

    RectTransform recT;
    Vector2 savePos;
    bool mouseDetected = false;
    float timer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        recT = GetComponent<RectTransform>();
        savePos = recT.anchoredPosition;
    }

    // Update is called once per frame
    void Update()
    {
        timer = Mathf.Clamp01(mouseDetected ? timer+(Time.deltaTime/moveTime) : timer+(-Time.deltaTime/ moveTime));
        recT.anchoredPosition = Vector2.Lerp(savePos, savePos- new Vector2(movement, 0), timer);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseDetected = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        mouseDetected = false;
    }

    public void changeScene()
    {
        SceneManager.LoadScene(1);
    }

    public void quitGame()
    {
        Application.Quit();
    }
}
