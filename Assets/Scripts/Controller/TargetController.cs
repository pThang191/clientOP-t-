
using CharacterScript.Base;
using CharacterScript.Interface;
using UIScripts.SystemUI;
using UnityEngine;

public class TargetController : Singleton<TargetController>
{
    [Header("Player")]
    public Character _targetNow;
   


    public void TarGetNow(Character target)
    {

        if (_targetNow != null)
        {
            ISelect select = _targetNow.GetComponent<ISelect>();
            if (select != null)
            {
                select.ActiveArow(false);
                _targetNow=null;
            }
        }
        _targetNow = target;
        if (_targetNow != null)
        {
            ISelect select = _targetNow.GetComponent<ISelect>();
            if (select != null)
            {
                select.ActiveArow(true);
              
            }
        }
        //GameEvent.Instance.Trigger(ListEvent.UPdateOther.ToString());
    }
   

}
