
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Click : MonoBehaviour
{
    public void OnClick() {
    }

    public void SetTargeted(bool value) {
    }

    protected  void OnEnable()
    {
        Invoke("Hide", 0.5f);
    }
    void Hide()
    {
        gameObject.SetActive(false);
       
    }
}
