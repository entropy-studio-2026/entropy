using UnityEngine;

public class FirstPersonArmsPose : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject armatureRoot;
    [SerializeField] AnimationClip poseClip;

    [Header("Pose")]
    [SerializeField, Range(0f, 1f)] float normalizedTime = 0.5f;

    public void ApplyPose()
    {
        if (armatureRoot == null || poseClip == null)
        {
            return;
        }

        float sampleTime = Mathf.Clamp01(normalizedTime) * poseClip.length;
        poseClip.SampleAnimation(armatureRoot, sampleTime);
    }

    void OnEnable()
    {
        ApplyPose();
    }

    void Start()
    {
        ApplyPose();
    }
}
