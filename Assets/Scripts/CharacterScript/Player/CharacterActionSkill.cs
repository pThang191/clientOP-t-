using CharacterScript.Base;
using CharacterScript.Enemy;
using Cysharp.Threading.Tasks;
using Data;
using DG.Tweening;
using Spine;
using Spine.Unity;
using System.Collections.Generic;
using UIScripts.SystemUI;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SocialPlatforms;
using UnityEngine.Timeline;
using UnityEngine.UIElements;
namespace CharacterScript.Player
{
    public class CharacterActionSkill : MonoBehaviour
    {
        [Header("Instance")] 
        GameController gameController=>GameController.Instance;
        UIManager uiManager=>UIManager.Instance;

        PoolingContronller _poolingContronller=>PoolingContronller.Instance;

        [SerializeField] private CharacterPlayer player;
        public Character _character;
        public int typeTarget;
        public CharacterTarger _characterTarger;
        public List<byte> _bytes=new List<byte>();   
        public Vector2 _position;
        Tween moveTween;
        [Header("SKillid4")]
        [SerializeField] private Transform posSkill4;
        [Header("SKillid3")]
        [SerializeField] SkeletonAnimation skeletonAnimationSkill3;
        private void TargetMob()
        {
            if (_character != null)
            {
                player._Movment.HandleDirection(player.GetposX() > _character.GetposX() ? -1 : 1);
            }
        }
        public void Attack(CharacterTarger characterTarger)
        {
            _characterTarger=null;
            _character=null;
            if (characterTarger == null) return;
            if (characterTarger._charid == player._CharData._playerId)
            {
                _characterTarger= characterTarger;
                List<byte> bytes = new List<byte>();
                if (characterTarger._mobDatas != null)
                {
                    for (int i = 0; i < characterTarger._mobDatas.Count; i++)
                    {
                        bytes.Add((byte)characterTarger._mobDatas[i]._indexEnemy);
                    }
                    _character = gameController.FindEnemyInMap(characterTarger._mobDatas[0]._indexEnemy);
                }
              
                _bytes= bytes;            
                switch (characterTarger._idSkill)
                {
                    case 13 or 1:
                       
                        if (_character != null)
                        {
                            player._Animation.SetPlaySkill(characterTarger._idSkill, characterTarger.countp);
                            if (player._isMain)
                            {
                                GameServer.gI().AttackEnemy(
                                (short)characterTarger._idSkill, bytes);
                                uiManager._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                            }

                        }

                        break;
                    case 5:
                        if (_character != null)
                        {
                            TargetMob();
                            player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                            if (player._Animation.transform.localScale.x > 0)
                            {
                                skeletonAnimationSkill3.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
                            }
                            else
                            {
                                skeletonAnimationSkill3.transform.localScale = new Vector3(-1.5f, 1.5f, 1.5f);
                            }
                                skeletonAnimationSkill3.gameObject.SetActive(true);
                            var anim = skeletonAnimationSkill3.skeleton.Data.FindAnimation($"PlayerSkill3_VFX/1");
                            if (anim != null)
                            {
                                var entry = skeletonAnimationSkill3.AnimationState.SetAnimation(0, anim, false);
                                entry.MixDuration = 0f;
                                skeletonAnimationSkill3.timeScale = 1;
                            }

                        }
                        
                        break;
                    case 3:
                        {
                            if(_characterTarger.action is 0)
                            {
                                if (_character != null)
                                {
                                    player._Animation.SetPlaySkill(characterTarger._idSkill, 1);

                                }
                            }
                            else
                            {
                                for(int i = 0; i < _characterTarger._mobDatas.Count; i++)
                                {
                                    GameServer.gI().AttackEnemy((short)_characterTarger._idSkill, bytes);
                                }
                                player._Animation._isSkill = false;

                            }
                        }
                        break;
                    case 7:
                        {
                            if (_character != null)
                            {
                                player._Animation.SetPlaySkill(characterTarger._idSkill, characterTarger.countp);


                            }
                        }
                        break;
                    case 2 or 10:
                        if (_character != null)
                        {
                            player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                            
                        }
                            break;
                    case 4:
                        player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                        break;
                    case 14:
                       
                        if (_character != null)
                        {
                            _position= new Vector2(player.GetposX(), player.GetposY());
                            TargetMob();
                            player.transform.position = new Vector2(_character.GetposX()-0.3f, _character.GetposY() + 1f);
                            player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                            player._Animation.transform.rotation = Quaternion.Euler(0f, 0f, 20f);
                            GameServer.gI().AttackEnemy((short)characterTarger._idSkill, bytes);
                            uiManager._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                            int sorting = Mathf.RoundToInt(-transform.position.y-500 * 100);
                            if (player._Animation.GetSorting() != sorting)
                            {
                                player._Animation.ChangeSorting(sorting);
                                player._Canvas.sortingOrder = sorting;
                            }
                        }
                        break;
                    case 15:
                        player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                        if (player._isMain)
                        {
                            
                            uiManager._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                        }
                        break;
                    case  16:
                        player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                        if (player._isMain) { 
                            GameServer.gI().AttackEnemy((short)characterTarger._idSkill, bytes);
                            uiManager._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                        }
                        break;
                    case 17:
                        player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                        break;
                    case 18:
                        player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                        if (player._isMain)
                        {                          
                            uiManager._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                        }
                        break;
                    case 6 or 8 or 9 or 11 or 12:
                        {
                            if(_characterTarger._type is 1)
                            {
                                player._Animation.SetPlaySkill(characterTarger._idSkill, 1);
                                if (player._isMain)
                                {
                                    uiManager._UIPlayerHUD.SetCoolDownSkill(characterTarger._idSkill);
                                }
                            }
                            
                           
                        }
                        break;
                }
            }
        }
        public bool IsGroundedLeft()
        {
            Vector2 checkPos = (Vector2)player._Movment.col.bounds.center + Vector2.left * 2f;
            Collider2D hit = Physics2D.OverlapPoint(checkPos, player._Movment.groundLayer);
            return hit != null && (hit.CompareTag("GroundA") || hit.CompareTag("GroundC"));
        }
        public bool IsGroundedRight()
        {
            Vector2 checkPos = (Vector2)player._Movment.col.bounds.center + Vector2.right * 2f;
            Collider2D hit = Physics2D.OverlapPoint(checkPos, player._Movment.groundLayer);
            return hit != null && (hit.CompareTag("GroundA") || hit.CompareTag("GroundC"));
        }

        public void ActionSkill(int id)
        {
            if (player._isBoss)
            {
                ActionSkillBoss(id);
            }
            else
            {
                ActionSkillPlayer(id);
            }
        }
        private async void ActionSkillPlayer(int id)
        {
            switch (id)
            {
                case 13001 or 15001 or 16001 or 17001 or 1000 or 2001  or 3001 or 7001 or 8001 or 10001:
                    {
                        TargetMob();
                    }
                    
                    break;
                case 11002:
                    {
                        if (player._isMain)
                        {
                            GameServer.gI().SendEff((short)_characterTarger._idSkill, 1);
                            uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);
                        }
                    }
                    break;
                case 10002:
                    {
                        GameObject game = await AddressablesManager.Instance.LoadAssetAsync<GameObject>($"BulletSkill10");
                        var bullet = Instantiate(game, _character.transform.position,Quaternion.identity);
                        Destroy(bullet, 1.4f);
                        if (player._isMain)
                        {
                            GameServer.gI().AttackEnemy((short)_characterTarger._idSkill, _bytes);
                            uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);

                        }
                    }
                    break;
                case 9002:
                    {
                        if (player._isMain)
                        {
                            GameServer.gI().SendEff((short)_characterTarger._idSkill, 1);
                            uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);
                        }
                    }
                    break;
                case 8002:
                    {
                       
                       Vector2 start = player.transform.position;
                        Vector2 end=new Vector2();
                        bool canmove = false;
                        if (player._ActionSkill.transform.localScale.x > 0)
                        {
                            end = new Vector2(start.x + 2f, start.y);
                            canmove=IsGroundedRight();
                        }
                        else
                        {
                            end = new Vector2(start.x - 2f, start.y);
                            canmove=IsGroundedLeft();
                        }
                        if (canmove)
                        {
                            moveTween = player.transform.DOMove(end, 0.2f).SetEase(Ease.OutQuad).OnComplete(() =>
                            {
                                player._Animation.SetPlaySkill(_characterTarger._idSkill, 3);
                            });
                        }
                        else
                        {
                            player._Animation.SetPlaySkill(_characterTarger._idSkill, 3);
                        }
                       
                       
                        if (player._isMain)
                        {
                            uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);
                        }
                    }
                    break;
             
                case 4001:
                    {
                        if(_characterTarger._type is 1)
                        {
                            GameObject game = await AddressablesManager.Instance.LoadAssetAsync<GameObject>($"BulletSkill4");
                            var bullet = Instantiate(game, player._Animation.transform);
                            bullet.transform.position = new Vector2(player.GetposX(), player.GetposY()+0.6f);
                            Destroy(bullet, 4f);
                            if (player._isMain)
                            {
                                uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);
                                //UIDelaySystem.Repeat(0.5f,GameServer.gI().)
                            }
                        }
                        
                    }
                    break;
                case 3002:
                    {
                        TargetMob();

                        GameObject game = await AddressablesManager.Instance.LoadAssetAsync<GameObject>($"BulletSkill5");
                        game.SetActive(false);
                        var bullet = Instantiate(game, gameController._MainDataGame.transform);
                        bullet.transform.position = posSkill4.transform.position;
                        float scale = player.GetLocalScaleAnimation() > 0 ? -1 : 1;
                        bullet.transform.localScale =new Vector3(scale* bullet.transform.localScale.x, bullet.transform.localScale.y*scale, bullet.transform.localScale.z);
                        BulletSkill3 bulletBase = bullet.GetComponent<BulletSkill3>();
                        if (bulletBase != null)
                        {
                            bulletBase.Init(_character, _character.transform.position, 0, false);
                            bulletBase._characterTarger = _characterTarger;
                            if (player._isMain) { bulletBase.isSend = true; }                         
                            await UIDelaySystem.Delay(0.1f, this);
                            bullet.SetActive(true);
                        }
                        if (player._isMain)
                        {
                            uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);
                        }
                    }
                    break;
                case 5002:
                    {
                        TargetMob();
                        player._Animation.SetPlaySkill(_characterTarger._idSkill, 2);
                        var anim = skeletonAnimationSkill3.skeleton.Data.FindAnimation($"PlayerSkill3_VFX/2");
                        if (anim != null)
                        {
                            var entry = skeletonAnimationSkill3.AnimationState.SetAnimation(0, anim, false);
                            entry.MixDuration = 0f;
                            skeletonAnimationSkill3.timeScale = 1;
                        }
                        float x = player.GetposX() < _character.GetposX()? _character.GetposX() - 0.5f: _character.GetposX() + 0.5f;                      
                        moveTween = player.transform.DOMove(new Vector2(x, _character.GetposY()), 0.2f)
                                    .SetEase(Ease.Linear).OnComplete(() => {
                                        TargetMob();
                                        player._Animation.SetPlaySkill(_characterTarger._idSkill, 3);
                                        var anim = skeletonAnimationSkill3.skeleton.Data.FindAnimation($"PlayerSkill3_VFX/3");
                                        if (anim != null)
                                        {
                                            var entry = skeletonAnimationSkill3.AnimationState.SetAnimation(0, anim, false);
                                            entry.MixDuration = 0f;
                                            skeletonAnimationSkill3.timeScale = 1;
                                        }
                                        if (player._isMain)
                                        {
                                            
                                            GameServer.gI().AttackEnemy((short)_characterTarger._idSkill, _bytes);
                                            uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);                                    

                                        }
                                    });
                    }


                    break;
                case 2002:
                    {
                        
                        player._Animation.SetPlaySkill(_characterTarger._idSkill, 2);
                       
                        float x = player.GetposX() < _character.GetposX() ? _character.GetposX() - 0.5f: x = _character.GetposX() + 0.5f;                    
                        moveTween = player.transform.DOMove(new Vector2(x, _character.GetposY()), 0.2f)
                                    .SetEase(Ease.Linear).OnComplete(() => {
                                        TargetMob();
                                        if (player._isMain)
                                        {                                         
                                            GameServer.gI().AttackEnemy((short)_characterTarger._idSkill, _bytes);
                                            uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);
                                            
                                        }
                                    });
                    }
                    break;
                
                                    
                case 14002:
                    {
                        player._Animation.PlayAnimation(PlayerAnimationState.PlayerFall);                                                                
                        moveTween = player.transform.DOMove(_position, 0.2f)
                                    .SetEase(Ease.Linear);
                        await UIDelaySystem.WaitUntil(
                        () => ((Vector2)player.transform.position - _position).sqrMagnitude <= 0.01f * 0.01f,
                        () => {
                            player._Animation.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                            player._Animation._isSkill = false; }, this);
                    }
                   

                    break;
                case 7002:
                    {

                        var bullet = _poolingContronller.Spawn(PrefabManager.Instance.GetPrefab(KeyPrefab.BulletSkill7.ToString()), Vector2.zero);                                            
                        bullet.transform.position = posSkill4.transform.position;
                        float scale = player.GetLocalScaleAnimation() > 0 ? -1 : 1;
                        bullet.transform.localScale = new Vector3(scale * bullet.transform.localScale.x, bullet.transform.localScale.y * scale, bullet.transform.localScale.z);
                        BulletSkill7 bulletBase = bullet.GetComponent<BulletSkill7>();
                        if (bulletBase != null)
                        {
                            bulletBase.Init(_character, _character.transform.position, 0, false);
                            bulletBase._characterTarger = _characterTarger;
                            if (player._isMain) { bulletBase.isSend = true; }
                            await UIDelaySystem.Delay(0.1f, this);
                            bullet.SetActive(true);
                        }
                        if (player._isMain)
                        {
                            uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);
                        }
                    }
                    break;
                case 13002 or 15003 or 16002 or 17004 or 18001 or 1001 or 2003 or 4002 or  3003 or 6001 or 7003 or 8004 or 9003 or 10003 or 11003 :
                    {
                        player._Animation._isSkill = false;
                        skeletonAnimationSkill3.gameObject.SetActive(false);
                    }
                   
                    break;
                case 12001:
                    {
                         await UIDelaySystem.Delay(1f,this);
                        player._Animation._isSkill = false;
                    }
                    break;
                case 5004:
                    {
                        player._Animation._isSkill = false;
                        await UIDelaySystem.Delay(0.3f,this);
                        skeletonAnimationSkill3.gameObject.SetActive(false);
                    }
                    break;
                case 15002:
                    {
                        if (player._isMain) GameServer.gI().AttackEnemy((short)_characterTarger._idSkill, _bytes);

                    }
                    break;
                case 17002:
                    {
                        player._Animation.SetPlaySkill(_characterTarger._idSkill, 2);
                        if (_character != null)
                        {
                            player.transform.position = new Vector2(_character.GetposX(), _character.GetposY() + 2f);

                        }
                    }
                   
                    break;
                case 17003:
                    {
                        if (_character != null)
                        {
                            player.transform.position = new Vector2(_character.GetposX(), _character.GetposY());
                            player._Animation.SetPlaySkill(_characterTarger._idSkill, 3);
                            if (player._isMain)
                            {
                                GameServer.gI().AttackEnemy((short)_characterTarger._idSkill, _bytes);
                                uiManager._UIPlayerHUD.SetCoolDownSkill(_characterTarger._idSkill);
                            }

                        }
                    }
                                    
                    break;

            }
        }
        private void ActionSkillBoss(int id)
        {

        }

       
    }
    public class CharacterTarger
    {
        public int _charid;
        public int _idSkill;
        public int _skillid;
        public int _type;
        public List<MobData> _mobDatas;
        public List<CharData> _charDatas;
        public int countp;
        public int action;
    }
}


