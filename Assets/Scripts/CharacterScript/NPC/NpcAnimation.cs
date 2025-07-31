using Sirenix.OdinInspector;
using Spine.Unity;
using System;
using UIScripts.SystemUI;
using UnityEngine;
namespace CharacterScript.NPC
{
    public class NpcAnimation : MonoBehaviour
    {
        [ShowInInspector] NpcCharacter _npcCharacter;
        [ShowInInspector] SkeletonAnimation _skeletonAnimation;
        [ShowInInspector] SkeletonDataAsset _skeletonDataAsset;
        [ShowInInspector, ReadOnly] public string _currentStatus;
        [ShowInInspector, ReadOnly] public string _animationName;
        public Renderer _renderer;
        public Canvas _canvas;
        private void Awake()
        {
            _skeletonAnimation = GetComponent<SkeletonAnimation>();
            _renderer = GetComponent<Renderer>();
        }
       
        private void Start()
        {
            _skeletonAnimation.GetComponent<SkeletonAnimation>();
            _npcCharacter = GetComponentInParent<NpcCharacter>();
        }
        public async void OnLoad()
        {
            if (_skeletonAnimation == null)
            {
                _skeletonAnimation = GetComponent<SkeletonAnimation>();
            }
            if (_npcCharacter == null) { _npcCharacter = GetComponentInParent<NpcCharacter>(); }
                
            var skeletonAsset = await AddressablesManager.Instance.LoadAssetAsync<SkeletonDataAsset>($"N{_npcCharacter._npcData._npcId}");

            if (skeletonAsset != null)
            {
                if (_skeletonAnimation.skeletonDataAsset != null)
                {
                    _skeletonAnimation.AnimationState.Event -= HandleSpineEvent;
                    _skeletonAnimation.AnimationState.Complete -= HandleSpineComplete;
                    _skeletonAnimation.AnimationState.Start -= HandleSpineStart;
                }
                _skeletonAnimation.skeletonDataAsset = skeletonAsset;
               
                int sorting = Mathf.RoundToInt(-_npcCharacter.transform.position.y * 100);
                _renderer.sortingLayerName = "Player";
                _renderer.sortingOrder = sorting;
                _canvas.sortingLayerName = "Player";
                _canvas.sortingOrder = sorting;
                _skeletonAnimation.Initialize(true);
                _skeletonAnimation.AnimationState.Event += HandleSpineEvent;
                _skeletonAnimation.AnimationState.Complete += HandleSpineComplete;
                _skeletonAnimation.AnimationState.Start += HandleSpineStart;
                PlayAnimation(NPCAnimationState.NPC_Idle, true);
            }
            else
            {
                MainLog.LogError($"Load skeleton asset NPC {_npcCharacter._npcData._npcId} fail ", $"{_npcCharacter._npcData._npcId}", ReadColor.Red);
            }
        }
        #region Event
        private void HandleSpineStart(Spine.TrackEntry trackEntry)
        {

        }
        private void HandleSpineComplete(Spine.TrackEntry trackEntry)
        {


        }
        private void HandleSpineEvent(Spine.TrackEntry trackEntry, Spine.Event e)
        {
            if (e.Data.Name == "NPCEvent")
                switch (e.Int)
                {
                    case 0:
                        break;

                }
        }
        #endregion
        #region PlayAnimation
        public void PlayAnimation(NPCAnimationState playerAnimationState, bool loop = false, float timescale = 1f, int t = 0)
        {
            try
            {
                _animationName = playerAnimationState.ToString();
                if (_currentStatus != _animationName)
                {
                    _currentStatus = _animationName;
                    if (_skeletonAnimation.skeleton.Data.FindAnimation(_animationName) != null)
                    {
                        _skeletonAnimation.AnimationState.SetAnimation(t, _animationName, loop);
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
        private async void OnDisable()
        {
             AddressablesManager.Instance.ReleaseAsset($"N{_npcCharacter._npcData._npcId}");
        }
    }
}


