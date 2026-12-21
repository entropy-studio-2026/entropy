using System.Collections;
using UnityEngine;

public class TutorialSubtitle : MonoBehaviour
{
    public CanvasGroup tutorialCanvasGroup;
    public TutorialSubtitle nextSubtitle;
    public float fadeDuration = 1.5f;
    public float dismissDelay = 1f;
    public bool dismissOnAnyKey;
    public KeyCode[] dismissKeys = { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };

    bool isFading;
    float dismissTime;

    void Awake()
    {
        if (tutorialCanvasGroup == null)
            tutorialCanvasGroup = GetComponent<CanvasGroup>();

        if (tutorialCanvasGroup == null)
            tutorialCanvasGroup = GetComponentInParent<CanvasGroup>(true);
    }

    void Start()
    {
        dismissTime = Time.unscaledTime + dismissDelay;
    }

    void Update()
    {
        if (isFading || Time.unscaledTime < dismissTime)
            return;

        if (dismissOnAnyKey)
        {
            if (Input.anyKeyDown)
                StartFade();
            return;
        }

        foreach (KeyCode key in dismissKeys)
        {
            if (Input.GetKeyDown(key))
            {
                StartFade();
                return;
            }
        }
    }

    void StartFade()
    {
        isFading = true;
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeOut()
    {
        float duration = Mathf.Max(0.01f, fadeDuration);
        float startAlpha = tutorialCanvasGroup.alpha;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            tutorialCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, elapsed / duration);
            yield return null;
        }

        tutorialCanvasGroup.alpha = 0f;

        if (nextSubtitle != null)
        {
            CanvasGroup nextCanvasGroup = nextSubtitle.tutorialCanvasGroup;

            if (nextCanvasGroup == null)
                nextCanvasGroup = nextSubtitle.GetComponent<CanvasGroup>();

            if (nextCanvasGroup == null)
                nextCanvasGroup = nextSubtitle.GetComponentInParent<CanvasGroup>(true);

            if (nextCanvasGroup != null)
                nextCanvasGroup.alpha = 1f;

            Canvas nextCanvas = nextSubtitle.GetComponentInParent<Canvas>(true);

            if (nextCanvas != null)
                nextCanvas.gameObject.SetActive(true);

            nextSubtitle.gameObject.SetActive(true);
        }

        gameObject.SetActive(false);
    }
}