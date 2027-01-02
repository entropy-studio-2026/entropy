using UnityEngine;

public class EscTutorial : TutorialSubtitle
{
    public KeyCode dismissKey = KeyCode.Escape;

    protected override bool TryInstantDismiss()
    {
        if (!Input.GetKeyDown(dismissKey))
            return false;

        DismissImmediately();
        return true;
    }
}
