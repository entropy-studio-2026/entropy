using UnityEngine;

[DisallowMultipleComponent]
public class FirstPersonViewSway : MonoBehaviour
{
    [Header("Viewmodel References")]
    [SerializeField] private Transform armsRoot;
    [SerializeField] private Transform lanternRoot;

    [Header("Idle Breathing")]
    [SerializeField, Min(0f)] private float idleBobHeight = 0.005f;
    [SerializeField, Min(0f)] private float idleSwayDegrees = 0.4f;
    [SerializeField, Range(0.05f, 1f)] private float idleFrequencyHz = 0.25f;

    [Header("Walking Sway")]
    [SerializeField, Min(0f)] private float walkBobHeight = 0.01f;
    [SerializeField, Min(0f)] private float walkSwayDegrees = 0.65f;
    [SerializeField, Range(0.1f, 4f)] private float walkFrequencyHz = 1.2f;
    [SerializeField, Min(0.1f)] private float moveSpeedForFullSway = 4f;
    [SerializeField, Min(0f)] private float moveBlendSpeed = 4f;

    private Matrix4x4 armsBaseLocal;
    private Matrix4x4 lanternBaseLocal;
    private Vector3 inverseCameraScale;
    private CharacterController characterController;
    private float walkPhase;
    private float moveBlend;
    private bool initialized;

    private void Awake()
    {
        if (armsRoot == null)
        {
            armsRoot = transform.Find("FirstPersonArms");
        }

        if (lanternRoot == null)
        {
            lanternRoot = transform.Find("HeldLantern");
        }

        if (armsRoot == null || lanternRoot == null ||
            armsRoot.parent != transform || lanternRoot.parent != transform)
        {
            Debug.LogWarning(
                "FirstPersonViewSway expects both FirstPersonArms and HeldLantern as direct children of its camera.",
                this);
            enabled = false;
            return;
        }

        armsBaseLocal = GetLocalMatrix(armsRoot);
        lanternBaseLocal = GetLocalMatrix(lanternRoot);
        characterController = GetComponentInParent<CharacterController>();

        Vector3 cameraScale = transform.lossyScale;
        inverseCameraScale = new Vector3(
            1f / Mathf.Max(Mathf.Abs(cameraScale.x), 0.0001f),
            1f / Mathf.Max(Mathf.Abs(cameraScale.y), 0.0001f),
            1f / Mathf.Max(Mathf.Abs(cameraScale.z), 0.0001f));
        initialized = true;
    }

    private void OnDisable()
    {
        RestoreBaseTransforms();
    }

    private void LateUpdate()
    {
        if (!initialized)
        {
            return;
        }

        float targetBlend = 0f;
        if (characterController != null && characterController.enabled && characterController.isGrounded)
        {
            Vector3 velocity = characterController.velocity;
            float planarSpeed = new Vector2(velocity.x, velocity.z).magnitude;
            targetBlend = Mathf.Clamp01(planarSpeed / Mathf.Max(0.01f, moveSpeedForFullSway));
        }

        moveBlend = Mathf.MoveTowards(moveBlend, targetBlend, Time.deltaTime * moveBlendSpeed);
        walkPhase += Time.deltaTime * walkFrequencyHz * Mathf.PI * 2f;

        float idlePhase = Time.time * idleFrequencyHz * Mathf.PI * 2f;
        float idleBob = Mathf.Sin(idlePhase) * idleBobHeight;
        float idleSide = Mathf.Sin(idlePhase * 0.5f) * idleBobHeight * 0.35f;
        float idlePitch = Mathf.Sin(idlePhase * 0.5f + 0.4f) * idleSwayDegrees * 0.25f;
        float idleYaw = Mathf.Sin(idlePhase * 0.5f + 0.2f) * idleSwayDegrees * 0.2f;
        float idleRoll = Mathf.Sin(idlePhase) * idleSwayDegrees * 0.5f;

        float walkBob = Mathf.Sin(walkPhase * 2f) * walkBobHeight * moveBlend;
        float walkSide = Mathf.Sin(walkPhase) * walkBobHeight * 0.5f * moveBlend;
        float walkPitch = Mathf.Sin(walkPhase * 2f + 0.5f) * walkSwayDegrees * 0.25f * moveBlend;
        float walkYaw = Mathf.Sin(walkPhase * 2f + 0.2f) * walkSwayDegrees * 0.15f * moveBlend;
        float walkRoll = Mathf.Sin(walkPhase) * walkSwayDegrees * moveBlend;

        Vector3 worldOffset = new Vector3(
            idleSide + walkSide,
            idleBob + walkBob,
            0f);
        Quaternion swayRotation = Quaternion.Euler(
            idlePitch + walkPitch,
            idleYaw + walkYaw,
            idleRoll + walkRoll);

        Vector3 localOffset = Vector3.Scale(worldOffset, inverseCameraScale);
        Matrix4x4 delta = Matrix4x4.TRS(localOffset, swayRotation, Vector3.one);

        ApplyDelta(armsRoot, armsBaseLocal, delta);
        ApplyDelta(lanternRoot, lanternBaseLocal, delta);
    }

    private void RestoreBaseTransforms()
    {
        if (!initialized)
        {
            return;
        }

        if (armsRoot != null)
        {
            ApplyLocalMatrix(armsRoot, armsBaseLocal);
        }

        if (lanternRoot != null)
        {
            ApplyLocalMatrix(lanternRoot, lanternBaseLocal);
        }
    }

    private static Matrix4x4 GetLocalMatrix(Transform target)
    {
        return Matrix4x4.TRS(target.localPosition, target.localRotation, target.localScale);
    }

    private static void ApplyDelta(Transform target, Matrix4x4 baseLocal, Matrix4x4 delta)
    {
        ApplyLocalMatrix(target, delta * baseLocal);
    }

    private static void ApplyLocalMatrix(Transform target, Matrix4x4 localMatrix)
    {
        target.localPosition = localMatrix.GetColumn(3);
        target.localRotation = localMatrix.rotation;
    }
}
