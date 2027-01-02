using System.Collections;
using UnityEngine;

public class PuzzleDoor : MonoBehaviour
{
    [SerializeField] Transform doorLeft;
    [SerializeField] float openAngle = 90f;
    [SerializeField, Min(0.01f)] float openDuration = 0.8f;

    bool opened;

    public void Open()
    {
        if (opened)
            return;

        opened = true;
        StartCoroutine(OpenDoor());
    }

    IEnumerator OpenDoor()
    {
        Quaternion startRotation = doorLeft.localRotation;
        Quaternion targetRotation = startRotation * Quaternion.Euler(0f, openAngle, 0f);
        float duration = Mathf.Max(0.01f, openDuration);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            doorLeft.localRotation = Quaternion.Slerp(startRotation, targetRotation, progress);
            yield return null;
        }

        doorLeft.localRotation = targetRotation;
    }
}
