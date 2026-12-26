using UnityEngine;

[RequireComponent(typeof(PlayerLantern))]
public class LanternDangerSensor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerLantern lantern;
    [SerializeField] DangerVignetteView vignetteView;
    [SerializeField] Transform viewOrigin;

    [Header("Detection")]
    [Tooltip("Colliders in these layers can block line of sight to a danger source.")]
    [SerializeField] LayerMask occluderMask = ~0;
    [SerializeField, Min(0.01f)] float smoothTime = 0.2f;

    DangerSource[] dangerSources = new DangerSource[0];
    float currentDanger;
    float dangerVelocity;

    public float CurrentDanger => currentDanger;

    void Start()
    {
        if (vignetteView == null)
        {
            vignetteView = FindFirstObjectByType<DangerVignetteView>();
        }

        RefreshSources();

        if (lantern == null)
        {
            Debug.LogWarning("LanternDangerSensor: PlayerLantern reference is missing.", this);
        }

        if (vignetteView == null)
        {
            Debug.LogWarning("LanternDangerSensor: DangerVignetteView reference is missing.", this);
        }
        else
        {
            vignetteView.SetDanger(0f);
        }
    }

    void Update()
    {
        float targetDanger = CalculateTargetDanger();
        currentDanger = Mathf.SmoothDamp(
            currentDanger,
            targetDanger,
            ref dangerVelocity,
            smoothTime,
            Mathf.Infinity,
            Time.unscaledDeltaTime);

        if (vignetteView != null)
        {
            vignetteView.SetDanger(currentDanger);
        }
    }

    void OnDisable()
    {
        if (vignetteView != null)
        {
            vignetteView.SetDanger(0f);
        }
    }

    public void RefreshSources()
    {
        dangerSources = FindObjectsByType<DangerSource>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None);
    }

    float CalculateTargetDanger()
    {
        if (lantern == null || !lantern.IsHeld || viewOrigin == null)
        {
            return 0f;
        }

        Vector3 origin = viewOrigin.position;
        float bestDanger = 0f;

        foreach (DangerSource source in dangerSources)
        {
            if (source == null || !source.isActiveAndEnabled)
            {
                continue;
            }

            if (!source.TryGetClosestPoint(origin, out Vector3 point, out float distance))
            {
                continue;
            }

            float danger = source.EvaluateDanger(distance);
            if (danger > bestDanger && HasLineOfSight(origin, point, source))
            {
                bestDanger = danger;
            }
        }

        return bestDanger;
    }

    bool HasLineOfSight(Vector3 origin, Vector3 point, DangerSource source)
    {
        Vector3 delta = point - origin;
        float distance = delta.magnitude;
        if (distance <= 0.001f)
        {
            return true;
        }

        RaycastHit[] hits = Physics.RaycastAll(
            origin,
            delta / distance,
            distance,
            occluderMask,
            QueryTriggerInteraction.Ignore);

        Transform playerRoot = transform.root;
        for (int i = 0; i < hits.Length; i++)
        {
            Collider hitCollider = hits[i].collider;
            if (hitCollider == null)
            {
                continue;
            }

            Transform hitTransform = hitCollider.transform;
            if (hitTransform.IsChildOf(playerRoot) || hitTransform.IsChildOf(source.transform))
            {
                continue;
            }

            if (hitCollider.GetComponentInParent<DangerSource>() != null)
            {
                continue;
            }

            return false;
        }

        return true;
    }
}
