using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class DangerVignetteView : MonoBehaviour
{
    [SerializeField] Image vignetteImage;
    [SerializeField, Range(0f, 1f)] float maxIntensity = 1f;

    static readonly int IntensityId = Shader.PropertyToID("_Intensity");
    Material materialInstance;

    void Awake()
    {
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

    void OnDestroy()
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
