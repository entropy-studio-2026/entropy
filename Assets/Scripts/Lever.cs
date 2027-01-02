using UnityEngine;

public class Lever : Interactable
{
    [SerializeField, Min(1)] int leverNumber = 1;
    [SerializeField] LeverPuzzle puzzle;
    [SerializeField] Transform handle;
    [SerializeField] Vector3 pulledRotation = new Vector3(96f, 0f, 0f);

    [Header("Audio")]
    [SerializeField] AudioSource pullAudio;
    [SerializeField] AudioClip pullClip;

    Quaternion initialRotation;
    bool isPulled;

    public int Number => leverNumber;
    public LeverPuzzle Puzzle => puzzle;
    public override bool CanInteract => base.CanInteract && !isPulled
        && !puzzle.IsSolved;
    public override string Prompt => $"拉动 {leverNumber} 号拉杆";

    void Awake()
    {
        initialRotation = handle.localRotation;
    }

    public override void Interact(PlayerInteraction player)
    {
        if (!CanInteract)
            return;

        if (pullAudio != null && pullClip != null)
            pullAudio.PlayOneShot(pullClip);

        puzzle.TryPull(this, player);
    }

    public void SetPulled(bool pulled)
    {
        isPulled = pulled;
        handle.localRotation = initialRotation * Quaternion.Euler(pulled ? pulledRotation : Vector3.zero);
    }
}
