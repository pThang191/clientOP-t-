using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UIScripts.SystemUI;
using Sirenix.OdinInspector;
using UnityEngine.UI;
using UIScripts.UIOverlay;
using Spine.Unity;
public class BoxLeaveMap : MonoBehaviour {
    [ShowInInspector,ReadOnly] private string _namemap;
    public TextMeshProUGUI _textMeshPro;  
    public RectTransform _canvas;  
    public Button _button;
    public GameObject player;
    float distanx;
    float distany;
    public bool isSpecial;
    public int pos;
    public SkeletonAnimation skeletonAnimation;
    public SkeletonDataAsset SkeletonDataAsset;

    private  void Update()
    {
        if (UIManager.Instance.Get<UILoading>(WindowType.UI_Loading).isOpen) return;
        if (player == null && GameController.HasInstance&& GameController.Instance?._mainCharacter !=null)
        {
            player = GameController.Instance?._mainCharacter.gameObject;
        }
        if(player!=null)
        {
            LeaveMap();
        }


    }

    private void Start()
    {
        _button.onClick.AddListener(() =>
        {
            float x = Mathf.Abs(transform.position.x - GameController.Instance._mainCharacter.transform.position.x);
            float y = Mathf.Abs(transform.position.y - GameController.Instance._mainCharacter.transform.position.y);
            Debug.Log("x" + x + "y" + y);
            if (x < 0.5f&& y<0.5f)
            {
                GameServer.gI().OnSendCharMove(1,transform.position,1);
                GameServer.gI().RequestChangeMap();
            }
        });
    }
    public void Onload(string name, int x) {
        _namemap = name;    
        _textMeshPro.text = name.ToUpper();
        pos = x;
    }

    public void LeaveMap()
    {
        if (player is null) return;
        float x = Mathf.Abs(player.transform.position.x - transform.position.x);
        float y = Mathf.Abs(player.transform.position.y - transform.position.y);
        if (x <= 2 && y <= 2)
        {
            switch (GameController.Instance._idMap)
            {
                case 96 or 97:
                    _button.gameObject.SetActive(false);
                    break;
                default:
                    _button.gameObject.SetActive(true);
                    break;
            }

        }
        else
        {
            _button.gameObject.SetActive(false);
        }
        if (isSpecial)
        {
            distanx = 10.4f;
            distany = 0.5f;
        }
        else
        {
            distanx = 0.5f;
            distany = 0.5f;
        }

        if (x <= distanx && y <= distany && player.activeInHierarchy)
        {
          
            if (player.activeInHierarchy)
            {
                player.SetActive(false);
                GameServer.gI().OnSendCharMove(1, transform.position, 1);
                GameServer.gI().RequestChangeMap();


                //Invoke("SendMap",2f);
            }
          



        }
        else return;
    }
}
