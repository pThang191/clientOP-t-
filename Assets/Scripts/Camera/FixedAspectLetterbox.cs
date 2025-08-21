using UnityEngine;

[ExecuteAlways]
[DisallowMultipleComponent]
public class FixedAspectLetterbox : MonoBehaviour
{
    [Tooltip("Tỷ lệ mong muốn, ví dụ 16:9 = 1.777...")]
    public float targetAspect = 16f / 9f;

    Camera cam;
    int lastW, lastH;

    void OnEnable()
    {
        cam = GetComponent<Camera>();
        if (!cam) cam = Camera.main;
        Apply();
    }

    void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH)
            Apply();
    }

    void Apply()
    {
        lastW = Screen.width;
        lastH = Screen.height;

        if (!cam) return;

        float windowAspect = (float)Screen.width / Screen.height;
        float scale = windowAspect / targetAspect;

        // Quan trọng: để viền đen là Solid Color đen
        cam.clearFlags = CameraClearFlags.SolidColor;

        if (scale < 1f)
        {
            // Hẹp hơn: letterbox (viền đen trên/dưới)
            float height = scale;
            cam.rect = new Rect(0f, (1f - height) * 0.5f, 1f, height);
        }
        else
        {
            // Rộng hơn: pillarbox (viền đen trái/phải)
            float width = 1f / scale;
            cam.rect = new Rect((1f - width) * 0.5f, 0f, width, 1f);
        }
    }
}
