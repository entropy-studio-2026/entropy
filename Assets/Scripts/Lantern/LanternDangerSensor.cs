using UnityEngine;

public class LanternDangerSensor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerLantern lantern;
    [SerializeField] private DangerVignetteView vignetteView;
    [SerializeField] private Transform viewOrigin;

    [Header("Detection")]
    [Tooltip("Colliders in these layers can block line of sight to a danger source.")]
    [SerializeField] private LayerMask occluderMask = ~0;
    [SerializeField, Min(0.01f)] private float smoothTime = 0.2f;

    private DangerSource[] dangerSources = new DangerSource[0];
    private float currentDanger;
    private float dangerVelocity;

    public float CurrentDanger => currentDanger;

    private void Awake()
    {
        if (lantern == null)
        {
            lantern = GetComponent<PlayerLantern>();
        }

        if (viewOrigin == null)
        {
            Camera mainCamera = Camera.main;
            viewOrigin = mainCamera != null ? mainCamera.transform : transform;
        }
    }

    private void Start()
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

    private void Update()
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

    private void OnDisable()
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

    private float CalculateTargetDanger()
    {
        if (lantern == null || !lantern.IsHeld || viewOrigin == null)
        {
            return 0f;
        }

        Vector3 origin = viewOrigin.position;
        float bestDanger = 0f;

        for (int i = 0; i < dangerSources.Length; i++)
        {
            DangerSource source = dangerSources[i];
            if (source == null || !source.isActiveAndEnabled)
            {
                continue;
            }

            if (!source.TryGetClosestPoint(origin, out Vector3 point, out float distance))
            {
                continue;
            }

            float danger = source.EvaluateDanger(distance);
            if (danger <= bestDanger)
            {
                continue;
            }

            if (HasLineOfSight(origin, point, source))
            {
                bestDanger = danger;
            }
        }

        return bestDanger;
    }

    private bool HasLineOfSight(Vector3 origin, Vector3 point, DangerSource source)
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
