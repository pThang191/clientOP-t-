using UnityEngine;
namespace CharacterScript.Enemy
{
    public class EnemyMove : MonoBehaviour
    {
        [SerializeField] private EnemyCharacter _Enemy;
        [SerializeField] private EnemyAnimation _enemyAnimation;
        [SerializeField] private GameObject _EnemyRotate;
        [SerializeField] private Vector3[] _pointMove;
        public int _currentPoint;
        public bool _isRight;
        public float _timeStop;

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
        public void OnsetMove()
        {
            _pointMove[0] = transform.position + new Vector3(2, 0, 0);
            _pointMove[1] = transform.position - new Vector3(2, 0, 0);
            _pointMove[2] = transform.position + new Vector3(0, 2, 0);
            _EnemyRotate.transform.localScale = Vector3.one;
            _isRight = !(_Enemy._enemyData._idEnemy is 15 or 17 or 18 or 19 or 13);

            switch (_Enemy._enemyData._type)
            {
                case 1:
                    _currentPoint = Random.Range(0, 1);

                    break;
                case 0:
                    _currentPoint = Random.Range(0, _pointMove.Length);
                    break;
            }
        }
        private void Update()
        {
            if (!_Enemy._enemyData._isDontMove && !_enemyAnimation._isAttack && !_enemyAnimation._isBlock)
            {
                MonterMove(_Enemy._enemyData._type);

            }
            if (Input.GetKeyDown(KeyCode.M))
            {
                EnemyKnock();
            }
        }
        public void DoUpdate()
        {
            if (!_Enemy._enemyData._isDontMove && !_enemyAnimation._isAttack)
            {
                MonterMove(_Enemy._enemyData._type);

            }
        }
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
                    switch (id)
                    {
                        case 1:
                            _currentPoint = (_currentPoint == 1) ? 0 : 1;

                            break;
                        case 0:
                            _currentPoint = Random.Range(0, _pointMove.Length);

                            break;
                    }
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

