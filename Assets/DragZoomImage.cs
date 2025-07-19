using UnityEngine;
using UnityEngine.UI;

public class DragZoomImage : MonoBehaviour
{
    public RectTransform imageRect;
    public float zoomFactor = 0.5f;
    public float dragMoveSpeed = 1f;

    private bool zooming = false;
    private bool moving = false;
    private Vector2 lastMousePos;

    void Update()
    {
        // Zoom b?ng chu?t trái
        if (Input.GetMouseButtonDown(0))
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(imageRect, Input.mousePosition))
            {
                zooming = true;
                lastMousePos = Input.mousePosition;
            }
        }

        if (Input.GetMouseButton(0) && zooming)
        {
            Vector2 delta = (Vector2)Input.mousePosition - lastMousePos;
            float zoom = delta.y * zoomFactor * Time.deltaTime;

            Vector2 newSize = imageRect.sizeDelta + Vector2.one * zoom;
            newSize = new Vector2(
                Mathf.Clamp(newSize.x, 100, 1000),
                Mathf.Clamp(newSize.y, 100, 1000)
            );
            imageRect.sizeDelta = newSize;
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            zooming = false;
        }

        // Di chuy?n b?ng chu?t ph?i
        if (Input.GetMouseButtonDown(1))
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(imageRect, Input.mousePosition))
            {
                moving = true;
                lastMousePos = Input.mousePosition;
            }
        }

        if (Input.GetMouseButton(1) && moving)
        {
            Vector2 delta = (Vector2)Input.mousePosition - lastMousePos;
            imageRect.anchoredPosition += delta * dragMoveSpeed;
            lastMousePos = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(1))
        {
            moving = false;
        }
    }
}
