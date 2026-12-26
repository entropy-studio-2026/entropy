using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public Canvas pauseCanvas;
    public Button returnButton;
    public PlayerControls playerControls;
    public PlayerInteraction playerInteraction;
    public RunningAduio runningAudio;

    CanvasGroup pauseCanvasGroup;
    bool isPaused;
    float previousTimeScale;

    void Awake()
    {
        if (pauseCanvas == null)
            pauseCanvas = GetComponent<Canvas>();

        if (pauseCanvas == null)
        {
            GameObject pauseCanvasObject = GameObject.Find("PauseCanvas");
            if (pauseCanvasObject != null)
                pauseCanvas = pauseCanvasObject.GetComponent<Canvas>();
        }

        if (pauseCanvas == null)
        {
            enabled = false;
            return;
        }

        pauseCanvasGroup = pauseCanvas.GetComponent<CanvasGroup>();
        if (pauseCanvasGroup == null)
            pauseCanvasGroup = pauseCanvas.gameObject.AddComponent<CanvasGroup>();

        if (returnButton == null)
            returnButton = FindReturnButton(pauseCanvas);

        if (returnButton != null)
            returnButton.onClick.AddListener(ResumeGame);

        if (playerControls == null)
            playerControls = FindFirstObjectByType<PlayerControls>();

        if (playerInteraction == null)
            playerInteraction = FindFirstObjectByType<PlayerInteraction>();

        if (runningAudio == null)
            runningAudio = FindFirstObjectByType<RunningAduio>();

        HidePauseMenu();
    }

    Button FindReturnButton(Canvas targetCanvas)
    {
        Button[] buttons = targetCanvas.GetComponentsInChildren<Button>(true);

        foreach (Button button in buttons)
        {
            if (button.name == "BackToGame")
                return button;
        }

        return null;
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (isPaused)
            return;

        isPaused = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        if (playerControls != null)
            playerControls.enabled = false;

        if (playerInteraction != null)
            playerInteraction.enabled = false;

        if (runningAudio != null)
            runningAudio.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        pauseCanvasGroup.alpha = 1f;
        pauseCanvasGroup.interactable = true;
        pauseCanvasGroup.blocksRaycasts = true;
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;
        Time.timeScale = previousTimeScale;

        if (playerInteraction != null)
            playerInteraction.enabled = true;

        if (runningAudio != null)
            runningAudio.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        HidePauseMenu();

        if (playerControls != null)
            StartCoroutine(EnablePlayerControlsAfterFrame());
    }

    void HidePauseMenu()
    {
        pauseCanvasGroup.alpha = 0f;
        pauseCanvasGroup.interactable = false;
        pauseCanvasGroup.blocksRaycasts = false;
    }

    IEnumerator EnablePlayerControlsAfterFrame()
    {
        yield return null;
        playerControls.enabled = true;
    }
}
