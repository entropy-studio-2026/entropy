using System.Collections;
using UnityEngine;

public class OpenDoor : Interactable
{
    public Transform hinge;
    public float openAngle = 90f;
    public float openDuration = 0.8f;
    public AudioSource openSound;

    bool opened;
    bool opening;

    public override bool CanInteract => base.CanInteract && !opened && !opening;
    public override string Prompt => "开门";

    public override void Interact(PlayerInteraction player)
    {
        if (!CanInteract)
            return;

        if (hinge == null)
        {
            player.ShowMessage("门未配置 Hinge");
            return;
        }

        opening = true;

        if (openSound != null)
            openSound.Play();

        StartCoroutine(OpenDoorRoutine());
    }

    IEnumerator OpenDoorRoutine()
    {
        Quaternion start = hinge.localRotation;
        Quaternion end = start * Quaternion.Euler(0f, openAngle, 0f);
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, openDuration);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            hinge.localRotation = Quaternion.Slerp(start, end,
                Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration)));
            yield return null;
        }

        hinge.localRotation = end;
        opened = true;
        opening = false;
    }
}
