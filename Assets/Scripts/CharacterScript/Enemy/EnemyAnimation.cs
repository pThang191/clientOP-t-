using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using Spine.Unity;
using System;
using UIScripts.SystemUI;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UIElements;
namespace CharacterScript.Enemy
{
    public class EnemyAnimation : MonoBehaviour
    {
        [SerializeField] private EnemyCharacter _enemyCharacter;
        [ShowInInspector] SkeletonAnimation _skeletonAnimation;
        [ShowInInspector] MeshRenderer _meshRenderer;
        [ShowInInspector] SkeletonDataAsset _skeletonDataAsset;
        [ShowInInspector, ReadOnly] public string _currentStatus;
        [ShowInInspector, ReadOnly] public string _animationName;
        public Canvas _canvas;
        public bool _isAttack;
        public bool _isBlock;
        private void Start()
        {
            _skeletonAnimation = GetComponent<SkeletonAnimation>();
            _enemyCharacter = GetComponentInParent<EnemyCharacter>();
            _meshRenderer = GetComponent<MeshRenderer>();
        }
        private void Update()
        {
            int sorting = Mathf.RoundToInt(-transform.position.y * 100);
            if (GetSorting() != sorting)
            {
                ChangeSorting(sorting);
                _canvas.sortingOrder = sorting;
            }
        }
        public int GetSorting()
        {
            return _meshRenderer.sortingOrder;
        }
        public void ChangeSorting(int x)
        {
            _meshRenderer.sortingOrder = x;
        }
        public void DestroyEvent()
        {
            if (_skeletonDataAsset != null)
            {
                _skeletonAnimation.AnimationState.Event -= HandleSpineEvent;
                _skeletonAnimation.AnimationState.Complete -= HandleSpineComplete;
                _skeletonAnimation.AnimationState.Start -= HandleSpineStart;
                _skeletonDataAsset=null;
            }
        }
        public async void OnLoad()
        {
            if (_skeletonAnimation == null) { _skeletonAnimation = GetComponent<SkeletonAnimation>(); }
            int idToLoad = _enemyCharacter._enemyData._idEnemy;


            if (idToLoad == 3)
            {
                //idToLoad = 20;
            }

            var skeletonAsset = await AddressablesManager.Instance.LoadAssetAsync<SkeletonDataAsset>($"E{idToLoad}");

            if (skeletonAsset != null)
            {
                if (_skeletonDataAsset != null)
                {
                    _skeletonAnimation.AnimationState.Event -= HandleSpineEvent;
                    _skeletonAnimation.AnimationState.Complete -= HandleSpineComplete;
                    _skeletonAnimation.AnimationState.Start -= HandleSpineStart;
                }
                _skeletonAnimation.skeletonDataAsset = skeletonAsset;
                if(_meshRenderer is null)
                {
                    _meshRenderer = GetComponent<MeshRenderer>();
                }
                _meshRenderer.sortingLayerName = "Player";
                int sorting = Mathf.RoundToInt(-_enemyCharacter.transform.position.y * 100);
                _meshRenderer.sortingOrder= sorting;
                _canvas.sortingOrder = sorting;
                _skeletonAnimation.Initialize(true);
                _skeletonAnimation.AnimationState.Event += HandleSpineEvent;
                _skeletonAnimation.AnimationState.Complete += HandleSpineComplete;
                _skeletonAnimation.AnimationState.Start += HandleSpineStart;
            }
            else
            {
                MainLog.LogError($"Load skeleton asset Enemy {_enemyCharacter._enemyData._idEnemy} fail ", $" ", ReadColor.Red);
            }
        }
        #region Event
        private void HandleSpineStart(Spine.TrackEntry trackEntry)
        {
            string animName = trackEntry.Animation.Name;
            if (animName == EnemyAnimationState.Enemy_attack1.ToString() || animName == EnemyAnimationState.Enemy_attack2.ToString())
            {
                _isBlock = false;
                _isAttack = true;
                _enemyCharacter._enemyMove.TargetCharacter();
            }
            if (animName == EnemyAnimationState.Enemy_block.ToString())
            {
                _isBlock = true;
            }
        }
        private async void HandleSpineComplete(Spine.TrackEntry trackEntry)
        {
            string animName = trackEntry.Animation.Name;

            if (animName == EnemyAnimationState.Enemy_attack1.ToString() || animName == EnemyAnimationState.Enemy_attack2.ToString())
            {
                _isAttack = false;
                PlayAnimation(EnemyAnimationState.Enemy_idle);
            }
            if (animName == EnemyAnimationState.Enemy_block.ToString())
            {
                _isBlock = false;
                PlayAnimation(EnemyAnimationState.Enemy_idle);
            }
            if (animName == EnemyAnimationState.Enemy_die.ToString())
            {
                var skeleton = _skeletonAnimation.Skeleton;
                await DOTween
     .To(() => skeleton.A, x =>
     {
         skeleton.A = x;
         _skeletonAnimation.AnimationState.Apply(skeleton);
         _skeletonAnimation.Update(Time.deltaTime);
     }, 0f, 1f)
     .SetEase(Ease.Linear) 
     .AsyncWaitForCompletion(); 

                _enemyCharacter.gameObject.SetActive(false);
                skeleton.A = 1f;
                _skeletonAnimation.AnimationState.Apply(skeleton);
                _skeletonAnimation.Update(0f);

                _isAttack = false;
                _isBlock = false;
            }


        }
        private void HandleSpineEvent(Spine.TrackEntry trackEntry, Spine.Event e)
        {
          
            if (e.Data.Name == "EnemyEvent")
                switch (e.Int)
                {
                    case 0:

                        break;
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                    case 5:                     
                        _enemyCharacter.AttackAni();                       
                        break;


                }
        }
        #endregion
        #region PlayAnimation
        public void PlayAnimation(EnemyAnimationState playerAnimationState, bool loop = false, float timescale = 1f, int t = 0)
        {
            try
            {
                _animationName = playerAnimationState.ToString();
                if (_currentStatus != _animationName)
                {
                    _currentStatus = _animationName;
                    if (_skeletonAnimation.skeleton.Data.FindAnimation(_animationName) != null)
                    {
                        var entry = _skeletonAnimation.AnimationState.SetAnimation(t, _animationName, loop);
                        entry.MixDuration = 0f;
                        _skeletonAnimation.timeScale = timescale;
                    }
                }
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Play Animation{_animationName} thất bại", errorDetail, ReadColor.PastelGreen);
            }
        }
        #endregion
    }
}

