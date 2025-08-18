using Sirenix.OdinInspector;
using Spine.Unity;
using System.Collections.Generic;
using UnityEngine;
using UIScripts.SystemUI;
using System;
using Spine;
namespace CharacterScript.Player
{
    public class CharacterAnimation : MonoBehaviour
    {
        #region Spine Components

        [Header("Spine Components")]

        /// <summary>
        /// Spine SkeletonAnimation component – điều khiển hoạt ảnh nhân vật bằng Spine.
        /// </summary>
        [SerializeField] private SkeletonAnimation _skeletonAnimation;

        /// <summary>
        /// Renderer tương ứng với nhân vật – dùng để thay đổi sorting layer, visibility...
        /// </summary>
        public Renderer _renderer;

        #endregion

        #region Components

        [Header("Components")]

        /// <summary>
        /// Tham chiếu đến đối tượng nhân vật (CharacterPlayer) chứa component này.
        /// Dùng để kết nối logic animation và gameplay.
        /// </summary>
        [SerializeField] private CharacterPlayer _characterPlayer;

        #endregion

        #region Spine Configuration

        [Header("Spine Configuration")]

        /// <summary>
        /// SkeletonDataAsset mặc định được sử dụng cho Spine (dữ liệu cấu trúc khung xương và animation).
        /// </summary>
        public SkeletonDataAsset _defaultSkeletonDataAsset;

        #endregion

        #region BoolValue

        [Header("BoolValue")]

        /// <summary>
        /// Cờ đánh dấu nhân vật đang trong trạng thái thi triển kỹ năng.
        /// Dùng để kiểm soát animation chuyển động.
        /// </summary>
        public bool _isSkill;

        /// <summary>
        /// ID kỹ năng hiện đang được thi triển (nếu có).
        /// </summary>
        public int _skillid;
        public int _ps;

        #endregion

        #region String Value

        [Header("String Value")]

        /// <summary>
        /// Tên trạng thái animation hiện tại (ví dụ: "Idle", "Run", "Attack1"...).
        /// Chỉ đọc trong Inspector để debug.
        /// </summary>
        [ShowInInspector, ReadOnly]
        public string _currentStatus;

        /// <summary>
        /// Tên animation hiện tại đang phát (ẩn trong Inspector, sử dụng nội bộ).
        /// </summary>
        private string animationName = string.Empty;

        #endregion

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                _isSkill = true;
                SetPlaySkill(13, 1);
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                _isSkill = true;
                SetPlaySkill(13, 2);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                _isSkill = true;
                SetPlaySkill(13, 3);
            }
            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                _isSkill = true;
                SetPlaySkill(13, 4);
            }
            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                _isSkill = true;
                SetPlaySkill(13, 5);
            }

        }
        private void Start()
        {
           
        }

        /// <summary>
        /// Gọi khi đối tượng bị hủy. Hủy đăng ký sự kiện Spine để tránh lỗi rò rỉ bộ nhớ.
        /// </summary>
        void OnDestroy()
        {
            if (_skeletonAnimation != null && _skeletonAnimation.AnimationState != null)
            {
                _skeletonAnimation.AnimationState.Event -= HandleSpineEvent;
            }
        }

        /// <summary>
        /// Khởi tạo các thành phần Spine và Renderer.
        /// Gọi khi bắt đầu load nhân vật.
        /// </summary>
        public void Init()
        {
            _skeletonAnimation = GetComponent<SkeletonAnimation>();
            _renderer = GetComponent<Renderer>();
            _skeletonAnimation.AnimationState.Event += HandleSpineEvent;
            _skeletonAnimation.AnimationState.Complete += HandleSpineComplete;
            _skeletonAnimation.AnimationState.Start += HandleSpineStart;
            // Có thể gọi thêm hàm đổi skin ở đây nếu cần
            // ChangeSkinFull(3, 2, 1);
        }

        #region Event

        /// <summary>
        /// Sự kiện được gọi khi một animation bắt đầu phát.
        /// Nếu là animation kỹ năng, đặt cờ `_isSkill = true`.
        /// </summary>
        private void HandleSpineStart(TrackEntry trackEntry)
        {
            string animName = trackEntry.Animation.Name;
            if (animName == GetSkill(_skillid))
            {
                _isSkill = true;
            }
        }

        /// <summary>
        /// Sự kiện được gọi khi animation kết thúc.
        /// Nếu là animation kỹ năng, đặt lại cờ `_isSkill = false`.
        /// </summary>
        private void HandleSpineComplete(TrackEntry trackEntry)
        {
            string animName = trackEntry.Animation.Name;
            if (animName == GetSkill(_skillid))
            {
                _isSkill = false;
            }
        }

        /// <summary>
        /// Xử lý sự kiện Spine `EventActive`, thường dùng để kích hoạt kỹ năng trong animation.
        /// Gọi hàm `ActionSkill` với ID sự kiện từ Spine.
        /// </summary>
        private void HandleSpineEvent(TrackEntry trackEntry, Spine.Event e)
        {             
            if (e.Data.Name == "EventAction")
                _characterPlayer._ActionSkill.ActionSkill(e.Int);
        }

        #endregion
        public void SetPlaySkill(int idskill, int ps=-1)
        {
            _isSkill = true;
            _skillid = idskill;
            _ps = ps;
            PlayAnimation(PlayerAnimationState.PlayerSkill);
        }
        #region PlayAnimation      
        /// <summary>
        /// Phát animation tương ứng với trạng thái của nhân vật.
        /// Có thể phát lặp hoặc một lần, tùy vào tham số truyền vào.
        /// </summary>
        /// <param name="playerAnimationState">Trạng thái nhân vật (Idle, Jump, Skill...)</param>
        /// <param name="loop">Có lặp animation không.</param>
        /// <param name="timescale">Tốc độ phát animation.</param>
        /// <param name="t">Track index để phát animation (mặc định là 0).</param>
        public void PlayAnimation(PlayerAnimationState playerAnimationState, bool loop = false, float timescale = 1f, int t = 0)
        {
            try
            {
                // Xác định tên animation dựa trên trạng thái
                switch (playerAnimationState)
                {
                    case PlayerAnimationState.PlayerSkill:
                        animationName = GetSkill(_skillid,_ps); // Trả về tên animation kỹ năng
                        break;

                    default:
                        animationName = $"Base/Base{_characterPlayer._CharData._class}/{playerAnimationState.ToString()}";
                        break;
                }

                // Kiểm tra animation có tồn tại không
                var anim = _skeletonAnimation.skeleton.Data.FindAnimation(animationName);
                if (anim != null)
                {
                    // Tránh phát lại animation nếu đang phát cùng một cái
                    if (_currentStatus != animationName)
                    {
                        _currentStatus = animationName;
                        var entry = _skeletonAnimation.AnimationState.SetAnimation(t, animationName, loop);
                        entry.MixDuration = 0f;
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
                MainLog.LogError($"Play Animation {animationName} thất bại", errorDetail, ReadColor.PastelGreen);
            }
        }

        #endregion
        /// <summary>
        /// Trả về tên animation kỹ năng dựa trên ID kỹ năng.
        /// </summary>
        /// <param name="id">ID kỹ năng.</param>
        public string GetSkill(int id, int ps=-1)
        {
            if (ps != -1)
            {
                return $"Skill/{PlayerAnimationState.PlayerSkill}{id}/{ps}";
            }
            return string.Empty;
        }

        /// <summary>
        /// Tải skin cơ bản mặc định (chưa cài logic).
        /// </summary>
        public void LoadSkin()
        {
            // TODO: Thêm logic nếu cần
        }
        /// <summary>
        /// Trả về giá trị `sortingOrder` hiện tại của renderer nhân vật.
        /// </summary>
        /// <summary>
        /// Thay đổi `sortingOrder` của renderer nhân vật.
        /// </summary>
        /// <param name="x">Giá trị sorting mới.</param>
        public void ChangeSorting(int x)
        {
            _renderer.sortingOrder = x;
        }
        
        /// <summary>
        /// Trả về tên base skin mặc định (thường dùng để khởi tạo lại setup pose).
        /// </summary>
        public string LoadBase()
        {
            return "base";
        }
        /// <summary>
        /// Trả về giá trị `sortingOrder` hiện tại của renderer nhân vật.
        /// </summary>
        public int GetSorting()
        {
            return _renderer.sortingOrder;
        }
        /// <summary>
        /// Trả về tên skin dựa trên class và vũ khí của nhân vật.
        /// Dạng: "Class/Weapon"
        /// </summary>
        public string GetSkinName()
        {
            string skinName = _characterPlayer._CharData._class.ToString() + "/" + _characterPlayer._CharData.Findweapon().ToString();
            return skinName;
        }
        /// <summary>
        /// Đảo chiều nhân vật theo trục X (flip).
        /// </summary>
        /// <param name="isFlip">True để lật trái, False để hướng phải.</param>
        public void SetFlipX(bool isFlip)
        {
            float currentScaleX = _skeletonAnimation.Skeleton.ScaleX;
            _skeletonAnimation.Skeleton.ScaleX = Mathf.Abs(currentScaleX) * (isFlip ? -1 : 1);
        }
        #region Change 
        /// <summary>
        /// Thay đổi skin của nhân vật sang skin mới nếu tồn tại trong dữ liệu.
        /// </summary>
        /// <param name="skinName">Tên skin cần thay đổi.</param>
        public void ChangeSkin(string skinName)
        {
            if (_skeletonAnimation.skeleton.Data.FindSkin(skinName) != null)
            {
                _skeletonAnimation.skeleton.SetSkin(skinName);
                _skeletonAnimation.skeleton.SetSlotsToSetupPose();
            }
        }

        /// <summary>
        /// Thay đổi `SkeletonDataAsset` (bộ xương + dữ liệu animation) của nhân vật.
        /// Gỡ và đăng ký lại các sự kiện Spine để đảm bảo hoạt động đúng.
        /// </summary>
        /// <param name="skeletonDataAsset">Skeleton mới cần thay thế.</param>
        public void ChangeSkeletonData(SkeletonDataAsset skeletonDataAsset)
        {
            if (skeletonDataAsset == null) return;

            if (_skeletonAnimation != null)
            {
                // Gỡ các sự kiện cũ
                _skeletonAnimation.AnimationState.Event -= HandleSpineEvent;
                _skeletonAnimation.AnimationState.Complete -= HandleSpineComplete;
                _skeletonAnimation.AnimationState.Start -= HandleSpineStart;
            }

            // Gán skeleton mới
            _skeletonAnimation.skeletonDataAsset = skeletonDataAsset;
            _skeletonAnimation.Initialize(true);

            // Đăng ký lại sự kiện
            _skeletonAnimation.AnimationState.Event += HandleSpineEvent;
            _skeletonAnimation.AnimationState.Complete += HandleSpineComplete;
            _skeletonAnimation.AnimationState.Start += HandleSpineStart;
        }
        #endregion
        /// <summary>
        /// Thiết lập tốc độ phát animation (timeScale).
        /// </summary>
        /// <param name="timeScale">Tốc độ mong muốn. Phải ≥ 0.</param>
        public void SetTimeScale(float timeScale)
        {
            _skeletonAnimation.timeScale = Mathf.Max(0, timeScale);
        }
        /// <summary>
        /// Thay đổi sorting layer và order của nhân vật.
        /// </summary>
        /// <param name="sortingLayerID">ID của layer mới.</param>
        /// <param name="orderInLayer">Thứ tự vẽ trong layer.</param>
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
        /// <summary>
        /// Thay đổi attachment của các slot.
        /// Thường dùng để thay quần áo, vũ khí, hiệu ứng.
        /// </summary>
        /// <param name="slotName">Tên slot chứa attachment.</param>
        /// <param name="attachmentName">Tên attachment tương ứng để gán.</param>
        public void ChangeAttachment(string[] slotName, string[] attachmentName)
        {
            for (int i = 0; i < slotName.Length; i++)
            {
                Slot slot = _skeletonAnimation.skeleton.FindSlot(slotName[i]);
                if (slot != null)
                {
                    Attachment attachment = _skeletonAnimation.skeleton.GetAttachment(slotName[i], attachmentName[i]);
                    if (attachment != null)
                    {
                        slot.Attachment = attachment;
                    }
                    else
                    {
                        MainLog.LogError("Attachment không tồn tại: ", attachmentName.ToString(), ReadColor.Red);
                    }
                }
                else
                {
                    MainLog.LogError("Slot không tồn tại: ", slotName.ToString(), ReadColor.Red);
                }
            }
        }


        #region LoadSkinFull

        /// <summary>
        /// Thay đổi toàn bộ skin của nhân vật bằng cách kết hợp nhiều skin thành phần:
        /// - Form (dạng cơ thể)
        /// - Base (cơ bản, như mặt/mắt/tóc…)
        /// - Vũ khí (dựa trên loại và cấp độ vũ khí)
        /// - Balo (nếu có)
        /// - Phụ kiện bổ sung (danh sách tùy ý)
        /// </summary>
        /// <param name="formIndex">Chỉ số form (hình dáng cơ thể).</param>
        /// <param name="weaponIndex">Chỉ số loại vũ khí.</param>
        /// <param name="weaponLevel">Cấp độ vũ khí (để chọn skin theo level).</param>
        /// <param name="packbackIndex">Chỉ số balo (nếu < 0 thì không có balo).</param>
        /// <param name="extraAccessories">Danh sách phụ kiện bổ sung, ví dụ: "hat_1", "glasses_2"…</param>
        /// <param name="includeDefault">Có thêm skin mặc định không (ví dụ: base).</param>
        public void ChangeSkinFull(int formIndex, int weaponIndex, int weaponLevel, int packbackIndex = -1, List<string> extraAccessories = null, bool includeDefault = true)
        {
            List<string> skinList = new List<string>();

            // Thêm các phần skin chính
            skinList.Add($"form/Form{formIndex}");
            skinList.Add("base");
            skinList.Add($"weapon/weapon{weaponIndex}/Skin{weaponLevel}");

            // Balo nếu có
            if (packbackIndex >= 0)
            {
                skinList.Add($"packback_{packbackIndex}");
            }

            // Phụ kiện mở rộng nếu có
            if (extraAccessories != null)
            {
                skinList.AddRange(extraAccessories);
            }

            // Gọi hàm kết hợp skin
            ChangeMultipleSkins(skinList, includeDefault);
        }

        /// <summary>
        /// Kết hợp nhiều skin thành một skin duy nhất và gán cho nhân vật.
        /// Các skin sẽ được tìm và merge theo thứ tự trong danh sách.
        /// </summary>
        /// <param name="skinNames">Danh sách tên skin cần kết hợp.</param>
        /// <param name="includeDefault">Có kết hợp với skin mặc định hay không.</param>
        public void ChangeMultipleSkins(List<string> skinNames, bool includeDefault = false)
        {
            if (_skeletonAnimation == null || _skeletonAnimation.skeleton == null)
                return;

            Spine.Skeleton skeleton = _skeletonAnimation.skeleton;
            Spine.Skin combinedSkin = new Spine.Skin("CombinedSkin");

            // Thêm skin mặc định nếu được yêu cầu
            if (includeDefault)
            {
                Spine.Skin defaultSkin = skeleton.Data.FindSkin(LoadBase());
                if (defaultSkin != null)
                {
                    combinedSkin.AddSkin(defaultSkin);
                }
            }

            // Kết hợp tất cả skin trong danh sách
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

            // Áp dụng skin kết hợp vào nhân vật
            skeleton.SetSkin(combinedSkin);
            skeleton.SetSlotsToSetupPose();
            _skeletonAnimation.AnimationState.Apply(skeleton);
        }

        #endregion


    }
}

