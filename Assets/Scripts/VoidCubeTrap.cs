using UnityEngine;

public class VoidCubeTrap : MonoBehaviour
{
    public CharacterController playerController;
    public Collider floorCollider;

    BoxCollider boxCollider;
    bool hasTriggered;

    void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();

        if (playerController == null)
        {
            PlayerControls playerControls = FindFirstObjectByType<PlayerControls>();
            if (playerControls != null)
                playerController = playerControls.GetComponent<CharacterController>();
        }

        if (floorCollider == null)
        {
            GameObject floorObject = GameObject.Find("Maze/Floor");
            if (floorObject == null)
                floorObject = GameObject.Find("Floor");

            if (floorObject != null)
                floorCollider = floorObject.GetComponent<Collider>();
        }

        if (playerController == null)
        {
            Debug.LogError("VoidCubeTrap: Player controller was not found.", this);
            enabled = false;
            return;
        }

        if (boxCollider == null)
        {
            Debug.LogError("VoidCubeTrap: BoxCollider is required for the trap area.", this);
            enabled = false;
            return;
        }

        if (floorCollider == null)
        {
            Debug.LogError("VoidCubeTrap: Floor collider was not found.", this);
            enabled = false;
        }
    }

    void Update()
    {
        if (hasTriggered)
            return;

        Vector3 localPlayerPosition = transform.InverseTransformPoint(playerController.transform.position);
        Vector3 trapCenter = boxCollider.center;
        Vector3 halfTrapSize = boxCollider.size * 0.5f;

        if (Mathf.Abs(localPlayerPosition.x - trapCenter.x) > halfTrapSize.x ||
            Mathf.Abs(localPlayerPosition.z - trapCenter.z) > halfTrapSize.z)
            return;

        hasTriggered = true;
        floorCollider.enabled = false;

        Debug.Log($"VoidCubeTrap: Player entered the trap area. Floor collider '{floorCollider.name}' has been disabled.", floorCollider);
    }

    public void ResetTrap()
    {
        hasTriggered = false;

        if (floorCollider != null)
            floorCollider.enabled = true;
    }
}
