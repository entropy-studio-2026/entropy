using UnityEngine;

public class PlayerLantern : MonoBehaviour
{
    [Header("State")]
    [SerializeField] bool startsHeld = true;

    [Header("Visuals")]
    [Tooltip("Optional root for the held lantern model and its light.")]
    [SerializeField] GameObject heldLanternRoot;

    public bool IsHeld { get; private set; }

    void Awake()
    {
        SetHeld(startsHeld);
    }

    public void PickUp()
    {
        SetHeld(true);
    }

    public void SetHeld(bool held)
    {
        IsHeld = held;

        if (heldLanternRoot != null)
        {
            heldLanternRoot.SetActive(held);
        }
    }
}
