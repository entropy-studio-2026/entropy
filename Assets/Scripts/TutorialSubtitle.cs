using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class TutorialSubtitle : MonoBehaviour
{
    [SerializeField] CanvasGroup tutorialCanvasGroup;
    [SerializeField] TutorialSubtitle nextSubtitle;
    [SerializeField] float fadeDuration = 1.5f;
    [SerializeField] float dismissDelay = 1f;
    [SerializeField] bool dismissOnAnyKey;
    [SerializeField] KeyCode[] dismissKeys;

    bool isFading;
    float dismissTime;

    void Awake()
    {
        if (tutorialCanvasGroup == null)
            tutorialCanvasGroup = GetComponent<CanvasGroup>();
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

            if (nextCanvasGroup != null)
                nextCanvasGroup.alpha = 1f;

            nextSubtitle.gameObject.SetActive(true);
        }

        gameObject.SetActive(false);
    }
}
