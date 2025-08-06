using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using static UnityEngine.GraphicsBuffer;

public class CameraFollow : Singleton<CameraFollow> {
    public GameObject _target; 
    public float _speed;
    public float _smoothTime = 0.3f;
    private Vector3 _velocity = Vector3.zero;
    public float yChar; 
    public BoxCollider2D cameraBounds;
    private float camHeight, camWidth;
    private Camera cam;
    public Vector3 transformTarget;
    void Start()
    {
        cam = Camera.main;
        camHeight = cam.orthographicSize;
        camWidth = camHeight * cam.aspect; 
    }
    void Update()
    {
        if (GameController.Instance!= null && _target == null)
        {
            _target = GameController.Instance._mainCharacter?.gameObject;
        }
        if (cameraBounds == null) return;

        Bounds bounds = cameraBounds.bounds; 

       
        float minX = bounds.min.x + camWidth;
        float maxX = bounds.max.x - camWidth;
        float minY = bounds.min.y + camHeight;
        float maxY = bounds.max.y - camHeight;

        if (_target != null && _target.activeInHierarchy)
        {
            Vector3 targetPosition = _target.transform.position;
            targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
            targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);
            targetPosition.z = -10;
            transformTarget = new Vector3(targetPosition.x, targetPosition.y + 1.8f,targetPosition.z);
            transform.position = Vector3.SmoothDamp(transform.position, transformTarget, ref _velocity, _smoothTime);

        }

    }




}


