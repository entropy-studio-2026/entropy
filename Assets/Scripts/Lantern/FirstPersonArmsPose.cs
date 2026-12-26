using UnityEngine;

public class FirstPersonArmsPose : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject armatureRoot;
    [SerializeField] private AnimationClip poseClip;

    [Header("Pose")]
    [SerializeField, Range(0f, 1f)] private float normalizedTime = 0.5f;

    public void ApplyPose()
    {
        if (armatureRoot == null || poseClip == null)
        {
            return;
        }

        float sampleTime = Mathf.Clamp01(normalizedTime) * poseClip.length;
        poseClip.SampleAnimation(armatureRoot, sampleTime);
    }

    private void OnEnable()
    {
        ApplyPose();
    }

    private void Start()
    {
        ApplyPose();
    }
}
