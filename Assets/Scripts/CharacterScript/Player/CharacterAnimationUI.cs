using Sirenix.OdinInspector;
using Spine;
using Spine.Unity;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace CharacterScript.Player
{
    public class CharacterAnimationUI : MonoBehaviour
    {
        #region Spine UI Components
        [Header("Spine UI Components")]     
        public SkeletonGraphic _skeletonGraphic;
        #endregion

        #region Configuration
        [Header("Spine Configuration")]
        public SkeletonDataAsset _defaultSkeletonDataAsset;
        #endregion

        #region Animation Info
        [Header("Animation Info")]
        [ShowInInspector, ReadOnly]
        public string _currentStatus;
        public bool _isSkill;
        #endregion

        void Awake()
        {
          
        }

        void Start()
        {
            _skeletonGraphic = GetComponentInChildren<SkeletonGraphic>();
            if (_skeletonGraphic == null)
                Debug.LogError("SkeletonGraphic not found on GameObject.");
            ChangeSkinFull(3, 2, 1);
            PlayAnimation(PlayerAnimationState.PlayerIdle.ToString(), true);
        }

        void OnDestroy()
        {
            if (_skeletonGraphic?.AnimationState != null)
            {
                _skeletonGraphic.AnimationState.Event -= HandleSpineEvent;
            }
        }

        #region Animation Play
        public void PlayAnimation(string animationName, bool loop = true, float timeScale = 1f, int trackIndex = 0)
        {
            try
            {
                var anim = _skeletonGraphic.Skeleton.Data.FindAnimation(animationName);
                if (anim != null)
                {
                    if (_currentStatus != animationName)
                    {
                        _currentStatus = animationName;
                        var entry = _skeletonGraphic.AnimationState.SetAnimation(trackIndex, animationName, loop);
                        entry.MixDuration = 0f;
                        _skeletonGraphic.timeScale = timeScale;
                    }
                }
                else
                {
                    Debug.LogWarning($"Không tìm thấy animation: {animationName}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Play Animation thất bại: {animationName} \n{ex}");
            }
        }
        #endregion

        #region Skin Management
        public void ChangeSkin(string skinName)
        {
            if (_skeletonGraphic.Skeleton.Data.FindSkin(skinName) != null)
            {
                _skeletonGraphic.Skeleton.SetSkin(skinName);
                _skeletonGraphic.Skeleton.SetSlotsToSetupPose();
                _skeletonGraphic.AnimationState.Apply(_skeletonGraphic.Skeleton);
            }
            else
            {
                Debug.LogWarning($"Không tìm thấy skin: {skinName}");
            }
        }

        public void ChangeSkinFull(int formIndex, int weaponIndex, int weaponLevel, int packbackIndex = -1, List<string> accessories = null, bool includeDefault = true)
        {
            List<string> skinList = new List<string>
            {
                $"form/Form{formIndex}",
                $"base",
                $"weapon/weapon{weaponIndex}/Skin{weaponLevel}"
            };

            if (packbackIndex >= 0)
                skinList.Add($"packback_{packbackIndex}");

            if (accessories != null)
                skinList.AddRange(accessories);

            ApplyCombinedSkin(skinList, includeDefault);
        }

        public void ApplyCombinedSkin(List<string> skinNames, bool includeDefault)
        {
            var skeleton = _skeletonGraphic.Skeleton;
            if (skeleton == null)
                return;

            var combinedSkin = new Spine.Skin("CombinedSkin");

            if (includeDefault)
            {
                var defaultSkin = skeleton.Data.FindSkin("base");
                if (defaultSkin != null)
                    combinedSkin.AddSkin(defaultSkin);
            }

            foreach (var skinName in skinNames)
            {
                var skin = skeleton.Data.FindSkin(skinName);
                if (skin != null)
                    combinedSkin.AddSkin(skin);
                else
                    Debug.LogWarning($"Không tìm thấy skin: {skinName}");
            }

            skeleton.SetSkin(combinedSkin);
            skeleton.SetSlotsToSetupPose();
            _skeletonGraphic.AnimationState.Apply(skeleton);
        }
        #endregion

        #region Event Handling
        private void HandleSpineEvent(TrackEntry trackEntry, Spine.Event e)
        {
            if (e.Data.Name == "EventActive")
            {
                switch (e.Int)
                {
                    case 0:
                        Debug.Log("EventActive 0 triggered.");
                        break;
                }
            }
        }
        #endregion

        #region Utility
        public void SetFlipX(bool isFlip)
        {
            _skeletonGraphic.Skeleton.ScaleX = Mathf.Abs(_skeletonGraphic.Skeleton.ScaleX) * (isFlip ? -1 : 1);
        }

        public void SetTimeScale(float timeScale)
        {
            _skeletonGraphic.timeScale = Mathf.Max(0, timeScale);
        }

        public void ChangeSkeletonData(SkeletonDataAsset newData)
        {
            if (newData == null) return;

            if (_skeletonGraphic != null)
            {
                _skeletonGraphic.AnimationState.Event -= HandleSpineEvent;
            }

            _skeletonGraphic.skeletonDataAsset = newData;
            _skeletonGraphic.Initialize(true);
            _skeletonGraphic.AnimationState.Event += HandleSpineEvent;
        }
        #endregion
    }
}
