using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas), typeof(CanvasGroup))]
public class PauseMenu : MonoBehaviour
{
    [SerializeField] Canvas pauseCanvas;
    [SerializeField] Button returnButton;
    [SerializeField] PlayerControls playerControls;
    [SerializeField] PlayerInteraction playerInteraction;
    [SerializeField] RunningAduio runningAudio;
    [SerializeField] KeyCode pauseKey = KeyCode.Escape;

    CanvasGroup pauseCanvasGroup;
    bool isPaused;
    float previousTimeScale;

    void Awake()
    {
        if (pauseCanvas == null || returnButton == null)
        {
            enabled = false;
            return;
        }

        pauseCanvasGroup = pauseCanvas.GetComponent<CanvasGroup>();

        returnButton.onClick.AddListener(() => SetPaused(false));

        SetPauseMenuVisible(false);
    }

    void Update()
    {
        if (!Input.GetKeyDown(pauseKey))
            return;

        SetPaused(!isPaused);
    }

    void SetPaused(bool paused)
    {
        if (isPaused == paused)
            return;

        isPaused = paused;
        if (paused)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            if (playerControls != null)
                playerControls.enabled = false;
        }
        else
        {
            Time.timeScale = previousTimeScale;
            if (playerControls != null)
                StartCoroutine(EnablePlayerControlsAfterFrame());
        }

        if (playerInteraction != null)
            playerInteraction.enabled = !paused;

        if (runningAudio != null)
            runningAudio.enabled = !paused;

        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;

        SetPauseMenuVisible(paused);
    }

    void SetPauseMenuVisible(bool visible)
    {
        pauseCanvasGroup.alpha = visible ? 1f : 0f;
        pauseCanvasGroup.interactable = visible;
        pauseCanvasGroup.blocksRaycasts = visible;
    }

    IEnumerator EnablePlayerControlsAfterFrame()
    {
        yield return null;
        playerControls.enabled = true;
    }
}
