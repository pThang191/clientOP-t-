using UnityEngine;

public class SetAlpha : MonoBehaviour
{
    public float fadedAlpha = 0.6f;
    public float normalAlpha = 1f;
    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var c = sr.color;
        c.a = fadedAlpha;
        sr.color = c;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var c = sr.color;
        c.a = normalAlpha;
        sr.color = c;
    }
}
