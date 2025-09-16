using UnityEngine;
namespace CharacterScript.Enemy
{
    public class EnemyMove : MonoBehaviour
    {
        /// <summary>
        /// Tham chiếu đến component EnemyCharacter điều khiển logic quái.
        /// </summary>
        [SerializeField] private EnemyCharacter _Enemy;

        /// <summary>
        /// Tham chiếu đến component EnemyAnimation điều khiển hoạt ảnh quái.
        /// </summary>
        [SerializeField] private EnemyAnimation _enemyAnimation;

        /// <summary>
        /// GameObject chứa logic quay hướng của quái (có thể là root transform hoặc phần để xoay flipX).
        /// </summary>
        [SerializeField] private GameObject _EnemyRotate;

        /// <summary>
        /// Các điểm mà quái sẽ di chuyển đến khi tuần tra.
        /// </summary>
        [SerializeField] private Vector3[] _pointMove;

        /// <summary>
        /// Chỉ số điểm hiện tại mà quái đang di chuyển đến.
        /// </summary>
        public int _currentPoint;

        /// <summary>
        /// Quái có đang quay mặt về bên phải không.
        /// </summary>
        public bool _isRight;

        /// <summary>
        /// Thời gian tạm dừng lại tại mỗi điểm tuần tra.
        /// </summary>
        public float _timeStop;


        /// <summary>
        /// Đảo chiều hướng quay của quái (flip ngang).
        /// Phương thức này sẽ lật trục X của GameObject `_EnemyRotate` và cập nhật trạng thái `_isRight`.
        /// </summary>
        /// <param name="id">ID của quái (hiện tại không được sử dụng trong phương thức).</param>
        public void EnemyRorate(int id)
        {
            _isRight = !_isRight;
            Vector3 scale = _EnemyRotate.transform.localScale;
            scale.x *= -1;
            _EnemyRotate.transform.localScale = scale;
        }


        private void OnEnable()
        {
            _timeStop = 0;
           
        }
        /// <summary>
        /// Khởi tạo vị trí tuần tra cho enemy.
        /// Tạo 4 điểm di chuyển xung quanh vị trí hiện tại (trái, phải, trên, dưới),
        /// reset hướng quay về mặc định và chọn điểm bắt đầu ngẫu nhiên.
        /// </summary>
        public void OnsetMove()
        {
            _pointMove[0] = transform.position + new Vector3(0.5f, 0, 0);  // Điểm phải
            _pointMove[1] = transform.position - new Vector3(0.5f, 0, 0);  // Điểm trái
            _pointMove[2] = transform.position + new Vector3(0, 0.5f, 0);  // Điểm trên
            _pointMove[3] = transform.position - new Vector3(0, 0.5f, 0);  // Điểm dưới

            _EnemyRotate.transform.localScale = Vector3.one;            // Reset hướng xoay
            _isRight = false;                                           // Đánh dấu quay trái
            _currentPoint = Random.Range(0, _pointMove.Length);         // Chọn điểm ngẫu nhiên để bắt đầu
        }

        /// <summary>
        /// Cập nhật mỗi khung hình để xử lý hành vi di chuyển của quái và hiển thị thanh máu.
        /// - Nếu quái có thể di chuyển và không đang tấn công hoặc đỡ đòn, thì gọi <c>MonterMove</c> theo loại quái.
        /// - Kiểm tra khoảng cách đến nhân vật chính để ẩn/hiện thanh máu tương ứng.
        /// </summary>
        private void Update()
        {
            DoUpdate();
        }

        public void DoUpdate()
        {
            if (!_Enemy._enemyData._isDontMove && !_enemyAnimation._isAttack && !_enemyAnimation._isBlock)
            {
                MonterMove(_Enemy._enemyData._type);

            }
            /*if (GameController.Instance._mainCharacter != null)
            {
                float x = Vector2.Distance(GameController.Instance._mainCharacter.gameObject.transform.position, transform.position);

                if (x > 5)
                {
                    _Enemy._healthBar.gameObject.SetActive(false);
                }
                else
                {
                    _Enemy._healthBar.gameObject.SetActive(true);
                }
            }*/
        }
        /// <summary>
        /// Xoay hướng đối mặt của quái vật về phía nhân vật người chơi.
        /// Nếu vị trí hiện tại của quái nhỏ hơn vị trí người chơi theo trục X, quái sẽ xoay phải (nếu chưa phải).
        /// Ngược lại, nếu lớn hơn và đang xoay phải, quái sẽ xoay trái.
        /// </summary>
        public void TargetCharacter()
        {
            if (transform.position.x < _Enemy._player.transform.position.x)
            {
                if (!_isRight) { EnemyRorate(1); }
            }
            else
            {
                if (_isRight) { EnemyRorate(-1); }
            }
        }

        /// <summary>
        /// Điều khiển hành vi di chuyển tự động của quái vật giữa các điểm được định sẵn trong `_pointMove`.
        /// - Nếu chưa đến điểm đích hiện tại (`_currentPoint`), quái vật sẽ di chuyển về phía đó.
        /// - Khi đến nơi, quái vật sẽ đứng lại trong một khoảng thời gian (`_timeStop`) trước khi chọn điểm đích mới.
        /// - Trong quá trình di chuyển, quái vật tự động xoay mặt về hướng di chuyển.
        /// </summary>
        /// <param name="id">ID loại quái (hiện chưa sử dụng trong hàm nhưng có thể mở rộng).</param>
        public void MonterMove(int id)
        {
            if (transform.position != _pointMove[_currentPoint])
            {
                _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_move, true);

                if (transform.position.x < _pointMove[_currentPoint].x)
                {
                    if (!_isRight) { EnemyRorate(1); }
                }
                else
                {
                    if (_isRight) { EnemyRorate(-1); }
                }

                Vector3 targetPos = _pointMove[_currentPoint];
                transform.position = Vector3.MoveTowards(transform.position, targetPos, _Enemy._enemyData._speed * Time.deltaTime);
            }
            else
            {
                if (_timeStop < 1)
                {
                    _enemyAnimation.PlayAnimation(EnemyAnimationState.Enemy_idle, true);
                    _timeStop += Time.fixedUnscaledDeltaTime;
                }
                else
                {
                    _timeStop = 0;
                    _currentPoint = Random.Range(0, _pointMove.Length);
                }
            }
        }

        public void EnemyKnock()
        {
            _Enemy._enemyData._isDontMove = true;
            switch (_EnemyRotate.transform.localScale.x)
            {
                case > 0:
                    transform.position = new Vector2(transform.position.x - 0.5f, transform.position.y);
                    _Enemy._enemyData._isDontMove = false;

                    break;
                case < 0:
                    transform.position = new Vector2(transform.position.x + 0.5f, transform.position.y);
                    _Enemy._enemyData._isDontMove = false;
                    break;
            }
            if (transform.position.x > _pointMove[0].x)
            {
                transform.position = new Vector2(_pointMove[0].x - 3f, transform.position.y);
            }
            if (transform.position.x < _pointMove[1].x)
            {
                transform.position = new Vector2(_pointMove[1].x + 3f, transform.position.y);
            }
        }
    }
}

