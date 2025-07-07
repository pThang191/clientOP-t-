using UnityEngine;

public  class Wind : MonoBehaviour
{
    public static Vector3 WindDirection = Vector3.zero;
    public Vector2 _random;
    void Start()
    {

        InvokeRepeating(nameof(ChangeWind), 0f, 1f);
    }
    void ChangeWind()
    {
        float x = Random.Range(_random.x, _random.y);
        switch (x)
        {
            case 0:
                WindDirection = new Vector3(5, 0, 0);
                break;
            case 1:
                WindDirection = new Vector3(-5, 0, 0);
                break;
        }
        
    }
}
