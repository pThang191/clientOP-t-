using DG.Tweening;

using UnityEngine;

public class MayBay : MonoBehaviour
{
    Tween tween;
    public Vector3 start;
    public Vector3 end;
  
    public float time;
    private Vector3 Start1;
    private Vector3 Final;
   private bool IsMoveRight;


    protected void OnEnable()
    {
        int x = Random.Range(0, 2);
        if (x == 0) { IsMoveRight = false; } else { IsMoveRight = true; }
        if (!IsMoveRight)
        {
            Final = start;
            Start1 = end;
            transform.position = Start1;
            tween = transform.DOLocalMoveX(Final.x, time).SetEase(Ease.Linear).OnComplete(() =>
            {
                tween.Kill();
                transform.position = Final;
                gameObject.SetActive(false);
                Invoke("UnHide", 1f);
            });
        }
        else
        {

            Final = end;
            Start1 = start;
            transform.position = Start1;
            tween = transform.DOLocalMoveX(Final.x, time).SetEase(Ease.Linear).OnComplete(() =>
            {
                tween.Kill();
                transform.position = Final;
                gameObject.SetActive(false);
                Invoke("UnHide", 1f);
            });
        }
    }

    protected  void OnDestroy()
    {
        tween.Kill();
    }
    public void UnHide()
    {
        gameObject.SetActive(true);
    }
}