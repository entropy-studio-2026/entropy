using UnityEngine;
using UnityEngine.UI;

public class DangerVignetteView : MonoBehaviour
{
    [SerializeField] private Image vignetteImage;
    [SerializeField, Range(0f, 1f)] private float maxIntensity = 1f;

    private static readonly int IntensityId = Shader.PropertyToID("_Intensity");
    private Material materialInstance;

    private void Awake()
    {
        if (vignetteImage == null)
        {
            vignetteImage = GetComponent<Image>();
        }

        if (vignetteImage == null)
        {
            Debug.LogWarning("DangerVignetteView: Image reference is missing.", this);
            return;
        }

        vignetteImage.raycastTarget = false;

        if (vignetteImage.material == null)
        {
            return;
        }

        materialInstance = new Material(vignetteImage.material);
        vignetteImage.material = materialInstance;

        if (!materialInstance.HasProperty(IntensityId))
        {
            Debug.LogWarning("DangerVignetteView: material has no _Intensity property.", this);
        }

        materialInstance.SetFloat(IntensityId, 0f);
    }

    private void OnDestroy()
    {
        if (materialInstance != null)
        {
            Destroy(materialInstance);
        }
    }

    public void SetDanger(float danger)
    {
        if (materialInstance == null)
        {
            return;
        }

        materialInstance.SetFloat(IntensityId, Mathf.Clamp01(danger) * maxIntensity);
    }
}
