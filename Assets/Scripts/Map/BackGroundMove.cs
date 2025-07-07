using System.Collections.Generic;
using UnityEngine;

public class BackGroundMove : MonoBehaviour
{
    [SerializeField] private Camera _mainCamera;
    public Vector2 _rootPosCamera;  
    [System.Serializable]
    public struct ParallaxObject
    {
        public GameObject obj;       // Đối tượng cần di chuyển
        [HideInInspector] public Vector3 rootLayout;   // Vị trí ban đầu
        [HideInInspector] public Vector2 offsetCamera; // Offset theo camera
        [HideInInspector] public Vector3 offsetLayout; // Offset tính toán
        /*[Range(-5f, 5f)]*/ public float parallaxX;//paralaxX
        /*[Range(-5f, 5f)] */public float parallaxY;//paralaxY
    }

    public List<ParallaxObject> parallaxObjects = new List<ParallaxObject>();

    private void Awake()
    {
        _mainCamera = Camera.main;      
        for (int i = 0; i < parallaxObjects.Count; i++)
        {
            ParallaxObject obj = parallaxObjects[i];
            obj.rootLayout = obj.obj.transform.position;
            parallaxObjects[i] = obj;
        }
    }

    private void LateUpdate()
    {
        for (int i = 0; i < parallaxObjects.Count; i++)
        {
            ParallaxObject obj = parallaxObjects[i];          
            obj.offsetCamera = (Vector2)_mainCamera.transform.position - _rootPosCamera;
            obj.offsetLayout = new Vector3(
                obj.offsetCamera.x * Mathf.Abs(obj.parallaxX),
                obj.offsetCamera.y * Mathf.Abs(obj.parallaxY),
                obj.rootLayout.z
            );         
            obj.obj.transform.position = obj.offsetLayout + obj.rootLayout;            
            parallaxObjects[i] = obj;
        }
    }
}
