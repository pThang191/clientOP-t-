using Sirenix.OdinInspector;
using Spine.Unity;
using System;
using UIScripts.SystemUI;
using UnityEngine;
namespace CharacterScript.NPC
{
    public class NpcAnimation : MonoBehaviour
    {
        /// <summary>
        /// Tham chiếu đến nhân vật NPC tương ứng đang được điều khiển.
        /// </summary>
        [ShowInInspector]
        NpcCharacter _npcCharacter;

        /// <summary>
        /// Thành phần `SkeletonAnimation` dùng để hiển thị và điều khiển hoạt ảnh của nhân vật NPC (Spine).
        /// </summary>
        [ShowInInspector]
        SkeletonAnimation _skeletonAnimation;

        /// <summary>
        /// Dữ liệu hoạt ảnh của nhân vật NPC được tải từ Spine (chứa thông tin xương, skin, animation...).
        /// </summary>
        [ShowInInspector]
        SkeletonDataAsset _skeletonDataAsset;

        /// <summary>
        /// Trạng thái hoạt ảnh hiện tại đang được phát.
        /// Giá trị này sẽ được cập nhật mỗi khi gọi `PlayAnimation()`.
        /// </summary>
        [ShowInInspector, ReadOnly]
        public string _currentStatus;

        /// <summary>
        /// Tên hoạt ảnh đang chạy, dùng để đồng bộ hiển thị hoặc debug trong inspector.
        /// </summary>
        [ShowInInspector, ReadOnly]
        public string _animationName;

        /// <summary>
        /// Renderer của nhân vật dùng để điều chỉnh sorting layer, sorting order, v.v.
        /// </summary>
        public Renderer _renderer;

        /// <summary>
        /// Canvas gắn trên nhân vật NPC (dùng hiển thị UI như tên, thanh máu...).
        /// </summary>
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
        /// <summary>
        /// Tải và khởi tạo dữ liệu hoạt ảnh (SkeletonDataAsset) cho NPC từ Addressables.
        /// Thiết lập lại sorting order theo vị trí nhân vật, gán sự kiện hoạt ảnh và phát hoạt ảnh mặc định.
        /// </summary>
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
        /// <summary>
        /// Phát một hoạt ảnh cụ thể cho NPC thông qua Spine.
        /// </summary>
        /// <param name="playerAnimationState">Tên animation dưới dạng enum (ví dụ: NPC_Idle, NPC_Walk...).</param>
        /// <param name="loop">Có lặp lại animation không (default = false).</param>
        /// <param name="timescale">Tốc độ phát animation (default = 1f).</param>
        /// <param name="t">Track index để phát animation (default = 0).</param>
        public void PlayAnimation(NPCAnimationState playerAnimationState, bool loop = false, float timescale = 1f, int t = 0)
        {
            try
            {
                _animationName = playerAnimationState.ToString();
                _currentStatus = _animationName;
                if (_skeletonAnimation.skeleton.Data.FindAnimation(_animationName) != null)
                {
                    _skeletonAnimation.AnimationState.SetAnimation(t, _animationName, loop);
                    _skeletonAnimation.timeScale = timescale;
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
            
        }
    }
}


