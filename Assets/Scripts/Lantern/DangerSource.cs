using UnityEngine;

public class DangerSource : MonoBehaviour
{
    [Header("Danger Area")]
    [Tooltip("Local-space box used to measure danger. Defaults to this object's BoxCollider.")]
    [SerializeField] private BoxCollider dangerArea;

    [Header("Distance")]
    [Tooltip("Danger starts rising at this distance from the danger area.")]
    [SerializeField, Min(0f)] private float warningDistance = 6f;

    [Tooltip("Danger reaches full intensity at this distance from the danger area.")]
    [SerializeField, Min(0f)] private float fullDangerDistance = 1.5f;

    [Header("Shape")]
    [Tooltip("When enabled, only horizontal (XZ) distance is measured. Use this for floor traps.")]
    [SerializeField] private bool horizontalOnly = true;

    private void Awake()
    {
        if (dangerArea == null)
        {
            dangerArea = GetComponent<BoxCollider>();
        }

        if (dangerArea == null)
        {
            Debug.LogError("DangerSource: a BoxCollider is required.", this);
            enabled = false;
        }
    }

    private void OnValidate()
    {
        warningDistance = Mathf.Max(0f, warningDistance);
        fullDangerDistance = Mathf.Clamp(fullDangerDistance, 0f, warningDistance);
    }

    public bool TryGetClosestPoint(Vector3 from, out Vector3 point, out float distance)
    {
        if (dangerArea == null)
        {
            point = from;
            distance = 0f;
            return false;
        }

        Transform areaTransform = dangerArea.transform;
        Vector3 local = areaTransform.InverseTransformPoint(from);
        Vector3 center = dangerArea.center;
        Vector3 halfSize = dangerArea.size * 0.5f;

        float x = Mathf.Clamp(local.x, center.x - halfSize.x, center.x + halfSize.x);
        float y = horizontalOnly
            ? local.y
            : Mathf.Clamp(local.y, center.y - halfSize.y, center.y + halfSize.y);
        float z = Mathf.Clamp(local.z, center.z - halfSize.z, center.z + halfSize.z);

        point = areaTransform.TransformPoint(new Vector3(x, y, z));
        if (horizontalOnly)
        {
            point.y = from.y;
        }

        distance = Vector3.Distance(from, point);
        return true;
    }

    public float EvaluateDanger(float distance)
    {
        if (warningDistance <= fullDangerDistance)
        {
            return distance <= fullDangerDistance ? 1f : 0f;
        }

        float t = Mathf.InverseLerp(warningDistance, fullDangerDistance, distance);
        return Mathf.SmoothStep(0f, 1f, t);
    }
}
