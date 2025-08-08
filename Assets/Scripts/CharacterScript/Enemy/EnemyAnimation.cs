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
        /// <summary>
        /// Đối tượng quái vật được liên kết (điều khiển hoạt ảnh, trạng thái...).
        /// </summary>
        [SerializeField] private EnemyCharacter _enemyCharacter;

        /// <summary>
        /// Thành phần hoạt ảnh chính của Spine (được dùng để phát animation).
        /// </summary>
        [ShowInInspector] SkeletonAnimation _skeletonAnimation;

        /// <summary>
        /// Renderer hiển thị mesh từ Spine (dùng để thay đổi layer, sorting, material...).
        /// </summary>
        [ShowInInspector] MeshRenderer _meshRenderer;

        /// <summary>
        /// Tài nguyên dữ liệu animation của Spine (chứa các animation, skin...).
        /// </summary>
        [ShowInInspector] SkeletonDataAsset _skeletonDataAsset;

        /// <summary>
        /// Trạng thái hiện tại của quái vật (Idle, Attack, Dead...).
        /// </summary>
        [ShowInInspector, ReadOnly] public string _currentStatus;

        /// <summary>
        /// Tên animation đang phát hiện tại (ví dụ: "attack_01").
        /// </summary>
        [ShowInInspector, ReadOnly] public string _animationName;

        /// <summary>
        /// Canvas UI đi kèm với quái (thường chứa máu, hiệu ứng số...).
        /// </summary>
        public Canvas _canvas;

        /// <summary>
        /// Quái vật có đang trong trạng thái tấn công không.
        /// </summary>
        public bool _isAttack;

        /// <summary>
        /// Quái vật có đang chặn đòn (block/parry) không.
        /// </summary>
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
        /// <summary>
        /// Tải dữ liệu hoạt ảnh của quái vật từ Addressables và khởi tạo Spine.
        /// </summary>
        /// <remarks>
        /// - Lấy ID quái từ <c>_enemyCharacter._enemyData._idEnemy</c>.
        /// - Tải <see cref="SkeletonDataAsset"/> từ Addressables theo ID.
        /// - Nếu đã từng load dữ liệu trước đó, gỡ sự kiện cũ để tránh lỗi trùng đăng ký.
        /// - Gán lại dữ liệu mới vào <c>_skeletonAnimation</c>, thiết lập sorting layer và order.
        /// - Đăng ký lại các sự kiện Spine: <c>Start</c>, <c>Event</c>, <c>Complete</c>.
        /// - Nếu không load được dữ liệu → log lỗi.
        /// </remarks>
        public async void OnLoad()
        {
            if (_skeletonAnimation == null)
            {
                _skeletonAnimation = GetComponent<SkeletonAnimation>();
            }

            int idToLoad = _enemyCharacter._enemyData._idEnemy;

            // Tải dữ liệu Spine từ Addressables
            var skeletonAsset = await AddressablesManager.Instance.LoadAssetAsync<SkeletonDataAsset>($"E{idToLoad}");

            if (skeletonAsset != null)
            {
                // Nếu đã có asset cũ thì hủy đăng ký event cũ
                if (_skeletonDataAsset != null)
                {
                    _skeletonAnimation.AnimationState.Event -= HandleSpineEvent;
                    _skeletonAnimation.AnimationState.Complete -= HandleSpineComplete;
                    _skeletonAnimation.AnimationState.Start -= HandleSpineStart;
                }

                // Gán dữ liệu Spine mới
                _skeletonAnimation.skeletonDataAsset = skeletonAsset;

                if (_meshRenderer is null)
                {
                    _meshRenderer = GetComponent<MeshRenderer>();
                }

                // Thiết lập sorting để hiển thị đúng theo chiều sâu (Y position)
                _meshRenderer.sortingLayerName = "Player";
                int sorting = Mathf.RoundToInt(-_enemyCharacter.transform.position.y * 100);
                _meshRenderer.sortingOrder = sorting;
                _canvas.sortingOrder = sorting;

                // Khởi tạo lại Spine và gán sự kiện mới
                _skeletonAnimation.Initialize(true);
                _skeletonAnimation.AnimationState.Event += HandleSpineEvent;
                _skeletonAnimation.AnimationState.Complete += HandleSpineComplete;
                _skeletonAnimation.AnimationState.Start += HandleSpineStart;
            }
            else
            {
                MainLog.LogError($"Load skeleton asset Enemy {_enemyCharacter._enemyData._idEnemy} fail", $" ", ReadColor.Red);
            }
        }

        #region Event
        /// <summary>
        /// Xử lý khi một animation bắt đầu phát trong Spine.
        /// </summary>
        /// <param name="trackEntry">Thông tin về animation đang phát.</param>
        /// <remarks>
        /// - Nếu animation là <c>Enemy_attack1</c> hoặc <c>Enemy_attack2</c>:
        ///     - Đánh dấu enemy đang tấn công và gọi <see cref="_enemyCharacter._enemyMove.TargetCharacter"/>.
        /// - Nếu animation là <c>Enemy_block</c>:
        ///     - Đánh dấu enemy đang block.
        /// </remarks>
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

        /// <summary>
        /// Xử lý khi một animation kết thúc trong Spine.
        /// </summary>
        /// <param name="trackEntry">Thông tin animation vừa hoàn thành.</param>
        /// <remarks>
        /// - Nếu là animation tấn công hoặc block → quay về <c>Enemy_idle</c>.
        /// - Nếu là animation chết (<c>Enemy_die</c>):
        ///     - Làm hiệu ứng fade-out bằng DOTween lên alpha của skeleton.
        ///     - Tắt gameObject và reset alpha để có thể tái sử dụng.
        /// </remarks>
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

                // Fade-out skeleton alpha từ 1 -> 0
                await DOTween.To(() => skeleton.A, x =>
                {
                    skeleton.A = x;
                    _skeletonAnimation.AnimationState.Apply(skeleton);
                    _skeletonAnimation.Update(Time.deltaTime);
                }, 0f, 1f)
                .SetEase(Ease.Linear)
                .AsyncWaitForCompletion();

                _enemyCharacter.gameObject.SetActive(false);

                // Reset skeleton sau khi bị tắt
                skeleton.A = 1f;
                _skeletonAnimation.AnimationState.Apply(skeleton);
                _skeletonAnimation.Update(0f);

                _isAttack = false;
                _isBlock = false;
            }
        }

        /// <summary>
        /// Xử lý các event được gắn trong Spine animation.
        /// </summary>
        /// <param name="trackEntry">Thông tin animation đang phát.</param>
        /// <param name="e">Sự kiện được gửi từ Spine.</param>
        /// <remarks>
        /// - Event name phải là "EnemyEvent".
        /// - Nếu <c>e.Int == 5</c> → gọi hàm <see cref="_enemyCharacter.AttackAni"/>.
        /// - Các case khác có thể được dùng để mở rộng sau.
        /// </remarks>
        private void HandleSpineEvent(Spine.TrackEntry trackEntry, Spine.Event e)
        {
            if (e.Data.Name == "EnemyEvent")
                switch (e.Int)
                {
                    case 0:
                    case 1:
                    case 2:
                    case 3:
                    case 4:
                        break;

                    case 5:
                        _enemyCharacter.AttackAni();
                        break;
                }
        }

        #endregion
        #region PlayAnimation
        /// <summary>
        /// Phát một animation cho enemy sử dụng Spine, với tùy chọn vòng lặp, tốc độ và track.
        /// </summary>
        /// <param name="playerAnimationState">Trạng thái animation (enum) cần phát.</param>
        /// <param name="loop">Có lặp lại animation hay không.</param>
        /// <param name="timescale">Tốc độ phát animation (1 = bình thường).</param>
        /// <param name="t">Track index của Spine (mặc định là 0).</param>
        /// <remarks>
        /// - Nếu animation đang phát khác với animation mới → cập nhật.
        /// - Kiểm tra animation có tồn tại trong dữ liệu Spine không trước khi gọi <c>SetAnimation</c>.
        /// - Ghi nhận tên animation hiện tại vào <c>_animationName</c> và <c>_currentStatus</c>.
        /// - Log lỗi chi tiết nếu xảy ra exception.
        /// </remarks>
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
                MainLog.LogError($"Play Animation {_animationName} thất bại", errorDetail, ReadColor.PastelGreen);
            }
        }

        #endregion
    }
}

