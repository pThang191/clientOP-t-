
using CharacterScript.Base;
using CharacterScript.Enemy;
using CharacterScript.Interface;
using CharacterScript.NPC;
using CharacterScript.Player;
using System.Collections.Generic;
using System.Linq;
using UIScripts.SystemUI;
using UIScripts.UIWindow;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;


public class TargetController : Singleton<TargetController>
{
    [Header("Player")]
    public Character _targetNow;
    public Character _target2;
    public int point, currentIndexPlayer;

    private void Update()
    {
        if (_targetNow != null)
        {
            if (InputUI.Instance.keyDown is KeyCode.Return or KeyCode.KeypadEnter && !UIManager.Instance.IsOpenUI)
            {
                if (_targetNow is NpcCharacter)
                {
                    float distance = Vector2.Distance(_targetNow.transform.localPosition, GameController.Instance._mainCharacter.transform.localPosition);
                    if (distance < 3)
                    {
                        NpcCharacter character = (NpcCharacter)_targetNow;
                        character.Selectobject();
                    }

                }
            }
            if (!IsInView(Camera.main, _targetNow.gameObject))
            {
                TarGetNow(null);
            }

        }
        if (_target2 != null)
        {

            if (!IsInView(Camera.main, _target2.gameObject))
            {
                Target2(null);
            }
        }
        if (InputUI.Instance.keyDown is KeyCode.Tab)
        {
            TarGetNow(FindTargetInMap());
        }
    }
    public void TarGetNow(Character target)
    {
        if (_target2 != null)
        {
            ISelect select = _target2.GetComponent<ISelect>();
            if (select != null)
            {
                select.ActiveArow(false);
                _target2 = null;
            }
        }
        if (_targetNow != null)
        {
            ISelect select = _targetNow.GetComponent<ISelect>();
            if (select != null)
            {
                select.ActiveArow(false);
                _targetNow = null;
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

    public void Target2(Character character)
    {
        if (_targetNow != null) return;
        if (_target2 != null)
        {
            ISelect select = _target2.GetComponent<ISelect>();
            if (select != null)
            {
                select.ActiveArow(false);
                _target2 = null;
            }
        }
        _target2 = character;
        if (_target2 != null)
        {
            ISelect select = _target2.GetComponent<ISelect>();
            if (select != null)
            {
                select.ActiveArow(true);

            }
        }
    }
    private bool IsInView(Camera camera, GameObject obj)
    {
        Vector3 screenPoint = camera.WorldToViewportPoint(obj.transform.position);
        return screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 && screenPoint.y > 0 && screenPoint.y < 1;
    }
    public Character FindTargetInMap()
    {


        var otherInMap = new List<Character>();
        var cam = Camera.main;

        // Player in map (loại main character và không hiển thị ra ngoài view)
        foreach (var kvp in GameController.Instance._characterPlayers)
        {
            if (kvp == null) continue;
            var character = kvp.GetComponent<CharacterPlayer>();
            if (character != null && character._CharData._playerId != -1 && !character._isMain && IsInView(cam, kvp.gameObject))
                otherInMap.Add(character);
        }

        otherInMap.Sort((a, b) =>
            a.GetComponent<CharacterPlayer>()._CharData._playerId.CompareTo(b.GetComponent<CharacterPlayer>()._CharData._playerId));

        // Enemy
        foreach (var enemyGO in GameController.Instance._enemyCharacters)
        {
            var enemy = enemyGO.GetComponent<EnemyCharacter>();

            if (IsInView(cam, enemyGO.gameObject) && enemy._enemyData._hpEnemy > 0)
                otherInMap.Add(enemyGO);
        }

        // NPC + Item
        otherInMap.AddRange(GameController.Instance._npcCharacters.Where(npc => IsInView(cam, npc.gameObject)));
        otherInMap.AddRange(GameController.Instance._listItemMap.Where(item => IsInView(cam, item.gameObject)));

        if (otherInMap.Count == 0) return null;

        if (currentIndexPlayer >= otherInMap.Count)
            currentIndexPlayer = 0;

        var result = otherInMap[currentIndexPlayer];
        currentIndexPlayer = (currentIndexPlayer + 1) % otherInMap.Count;
        return result;
    }

}
