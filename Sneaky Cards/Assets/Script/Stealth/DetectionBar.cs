
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class DetectionBar : MonoBehaviour
{
    public GuardVision[] guardVisions;

    private Image fillImage;

    private void Awake()
    {
        fillImage = GetComponent<Image>();
    }

    private void Update()
    {
        if (fillImage == null)
            return;

        float highestDetection = 0f;

        if (guardVisions != null)
        {
            foreach (GuardVision guard in guardVisions)
            {
                if (guard == null || guard.detectionThreshold <= 0f)
                    continue;

                float detectionLevel =
                    guard.detection / guard.detectionThreshold;

                highestDetection = Mathf.Max(
                    highestDetection,
                    detectionLevel
                );
            }
        }

        fillImage.fillAmount = Mathf.Clamp01(highestDetection);
    }
}
