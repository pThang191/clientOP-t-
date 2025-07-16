using Sirenix.OdinInspector;
using Spine.Unity;
using System.Collections.Generic;
using UnityEngine;
using UIScripts.SystemUI;
using System;
using Unity.VisualScripting;
using UnityEngine.UIElements;
namespace CharacterScript.Player
{
    public class CharacterAnimation : MonoBehaviour
    {
        #region  Spine Components
        [Header("Spine Components")]
      
        [SerializeField]private SkeletonAnimation _skeletonAnimation;
        public Renderer _renderer;
        #endregion
        #region Components
        [Header("Components")]
        
        [SerializeField]private CharacterPlayer _characterPlayer;
        #endregion
        #region  Spine Configuration
        [Header("Spine Configuration")]
        public SkeletonDataAsset _defaultSkeletonDataAsset;
        #endregion
        #region  BoolValue
        [Header("BoolValue")]
        [ShowInInspector, ReadOnly]
        public bool _isSkill;
        #endregion
        #region String Value
        [Header("String Value")]
        [ShowInInspector, ReadOnly]
        public string _currentStatus;
        private string animationName = string.Empty;
        #endregion
       
        
        void OnDestroy()
        {
            if (_skeletonAnimation != null && _skeletonAnimation.AnimationState != null)
            {
                _skeletonAnimation.AnimationState.Event -= HandleSpineEvent;
            }
        }
        private void Start()
        {
           
        }
        public void Init()
        {
            _skeletonAnimation = GetComponent<SkeletonAnimation>();
            _renderer = GetComponent<Renderer>();
          // ChangeSkinFull(3, 2, 1);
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
            if (e.Data.Name == "EventActive")
                switch (e.Int)
                {
                    case 0:
                        break;

                }
        }
        #endregion
        #region PlayAnimation
        public void PlayAnimation(PlayerAnimationState playerAnimationState, bool loop = false, int id=0,  float timescale = 1f, int t = 0)
        {
            try
            {
                switch (id)
                {
                    case 0:
                        if (playerAnimationState == PlayerAnimationState.PlayerDoubleJump)
                        {
                            animationName = "Default/" + playerAnimationState.ToString()+"1";
                        }
                        else
                        {
                            //animationName = "Default/" + playerAnimationState.ToString();
                            animationName = "Default/" + playerAnimationState.ToString();
                            //animationName =  playerAnimationState.ToString();
                            //animationName = "base/" + playerAnimationState.ToString();
                        }
                        if (playerAnimationState == PlayerAnimationState.PlayerRun)
                        {
                            animationName = "Default/" + playerAnimationState.ToString();
                        }
                        break;
                    case 1:
                       // animationName = "Default/" + playerAnimationState.ToString();
                        animationName = "Default/" + playerAnimationState.ToString();
                        //animationName = "base/" + playerAnimationState.ToString();
                        //animationName = playerAnimationState.ToString();
                        break;
                }

                var anim = _skeletonAnimation.skeleton.Data.FindAnimation(animationName);
                if (anim != null)
                {
                    if (_currentStatus != animationName)
                    {
                        _currentStatus = animationName;
                        var entry = _skeletonAnimation.AnimationState.SetAnimation(t, animationName, loop);
                        //entry.MixDuration = 0f;
                        _skeletonAnimation.timeScale = timescale;
                       
                       
                    }
                }
                else
                {
                    MainLog.LogError($"Không tìm thấy animation {animationName}", "Animation not found", ReadColor.PastelGreen);
                }
            }
            catch (Exception ex)
            {
                string errorDetail = $"Exception: {ex.GetType().Name}\nMessage: {ex.Message}\nStackTrace:\n{ex.StackTrace}";
                MainLog.LogError($"Play Animation{animationName} thất bại", errorDetail, ReadColor.PastelGreen);
            }
           

        }
        #endregion
        public void LoadSkin()
        {

        }
        public int GetSorting()
        {
            return _renderer.sortingOrder;
        }
        public void ChangeSorting(int x)
        {
            _renderer.sortingOrder = x;
        }
        public string LoadBase()
        {
            return "base";
        }
       
        public string GetSkinName()
        {
            string skinName = _characterPlayer._CharData._class.ToString() + "/" + _characterPlayer._CharData.Findweapon().ToString();
            return skinName;
        }
        public void SetFlipX(bool isFlip)
        {
            float currentScaleX = _skeletonAnimation.Skeleton.ScaleX;
            _skeletonAnimation.Skeleton.ScaleX = Mathf.Abs(currentScaleX) * (isFlip ? -1 : 1);
        }
        #region Change 
        public void ChangeSkin(string skinName)
        {
            if (_skeletonAnimation.skeleton.Data.FindSkin(skinName) != null)
            {
                _skeletonAnimation.skeleton.SetSkin(skinName);
                _skeletonAnimation.skeleton.SetSlotsToSetupPose();
            }
        }

        public void ChangeSkeletonData(SkeletonDataAsset skeletonDataAsset)
        {
            if (skeletonDataAsset == null)
            {
                return;
            }
            if (_skeletonAnimation != null)
            {
                _skeletonAnimation.AnimationState.Event -= HandleSpineEvent;
                _skeletonAnimation.AnimationState.Complete -= HandleSpineComplete;
                _skeletonAnimation.AnimationState.Start -= HandleSpineStart;
            }
           
            _skeletonAnimation.skeletonDataAsset = skeletonDataAsset;
            _skeletonAnimation.Initialize(true);
            _skeletonAnimation.AnimationState.Event += HandleSpineEvent;
            _skeletonAnimation.AnimationState.Complete += HandleSpineComplete;
            _skeletonAnimation.AnimationState.Start += HandleSpineStart;
        }
        #endregion
        public void SetTimeScale(float timeScale)
        {
            _skeletonAnimation.timeScale = Mathf.Max(0, timeScale);
        }
        public void SetSortingLayerAndOrder(int sortingLayerID, int orderInLayer)
        {
            Renderer renderer = _skeletonAnimation.GetComponent<Renderer>();
            if (renderer != null)
            {
                string sortingLayerName = SortingLayer.IDToName(sortingLayerID);
                renderer.sortingLayerName = sortingLayerName;
                renderer.sortingOrder = orderInLayer;
            }
        }
        public void ChangeAttachment(string[] slotName, string[] attachmentName)
        {
            for (int i = 0; i < slotName.Length; i++)
            {
                Spine.Slot slot = _skeletonAnimation.skeleton.FindSlot(slotName[i]);
                if (slot != null)
                {
                    Spine.Attachment attachment = _skeletonAnimation.skeleton.GetAttachment(slotName[i], attachmentName[i]);
                    if (attachment != null)
                    {
                        slot.Attachment = attachment;
                    }
                    else
                    {
                        MainLog.LogError("Attachment không tồn tại: ", attachmentName.ToString(),ReadColor.Red);
                    }
                }
                else
                {                  
                    MainLog.LogError("Slot không tồn tại: ", slotName.ToString(), ReadColor.Red);
                }
            }

        }

        #region LoadSkinFUll
        public void ChangeSkinFull(int formIndex, int weaponIndex, int weaponLevel, int packbackIndex = -1, List<string> extraAccessories = null, bool includeDefault = true)
        {
            List<string> skinList = new List<string>();
            skinList.Add($"form/Form{formIndex}");           
            skinList.Add($"base");
            skinList.Add($"weapon/weapon{weaponIndex}/Skin{weaponLevel}");           
            if (packbackIndex >= 0)
            {
                skinList.Add($"packback_{packbackIndex}");
            }           
            if (extraAccessories != null)
            {
                skinList.AddRange(extraAccessories);
            }         
            ChangeMultipleSkins(skinList, includeDefault);
        }
        public void ChangeMultipleSkins(List<string> skinNames, bool includeDefault = false)
        {
           
            if (_skeletonAnimation == null || _skeletonAnimation.skeleton == null)
            {              
                return;
            }

            Spine.Skeleton skeleton = _skeletonAnimation.skeleton;
            Spine.Skin combinedSkin = new Spine.Skin("CombinedSkin");           
            if (includeDefault)
            {
                Spine.Skin defaultSkin = skeleton.Data.FindSkin(LoadBase());
                if (defaultSkin != null)
                {
                    combinedSkin.AddSkin(defaultSkin);
                }
            }         
            foreach (string skinName in skinNames)
            {
                Spine.Skin partSkin = skeleton.Data.FindSkin(skinName);
                if (partSkin != null)
                {
                    combinedSkin.AddSkin(partSkin);
                }
                else
                {
                    MainLog.LogError("Không tìm thấy skin: ", skinName.ToString(), ReadColor.Red);                  
                }
            }
         
            skeleton.SetSkin(combinedSkin);
            skeleton.SetSlotsToSetupPose();
            _skeletonAnimation.AnimationState.Apply(skeleton); 
        }
        #endregion

    }
}

