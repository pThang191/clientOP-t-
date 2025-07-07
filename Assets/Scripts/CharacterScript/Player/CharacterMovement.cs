using UnityEngine;
using System.Collections;
using Sirenix.OdinInspector;
using UIScripts.SystemUI;
namespace CharacterScript.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class CharacterMovement : MonoBehaviour
    {
        #region Configurable Parameters
        [Header("Movement")]
        public float moveSpeed = 5f;

        [Header("Jump")]
        public float jumpForce = 12f;
        public int maxJumpCount = 1; // 1 = single jump, 2 = double jump
        private InputController _inputController => InputController.Instance;
        [Header("Burrow")]
        public float burrowDuration = 0.5f;
        public float burrowCooldown = 3.0f;
        public bool canBurrow = true;
        public bool canSendIdle = true;
        public GameObject _parentAnimation;
        #endregion

        #region Components
        public Rigidbody2D rb;
        private Collider2D col;
        [SerializeField] private CharacterPlayer _characterPlayer;
        #endregion
        #region State
        [SerializeField] private int jumpCount;
        [ShowInInspector, ReadOnly] private bool isGrounded;
        private bool isBurrowing;
        private float lastBurrowTime;
        #endregion

        #region Ground Check
        [Header("Ground Check")]
        public Transform groundCheckPoint;
        public float groundCheckRadius = 0.2f;
        public LayerMask groundLayer;
        #endregion
        #region Configurable Parameters
        public float moveSmoothSpeed = 10f;
        #endregion
        #region Components & State   
        [SerializeField] private Vector2 targetPosition;
        private short currentDir;
        public float time;
        private bool hasTargetPosition = false;
        #endregion

        #region Unity Lifecycle
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            hasTargetPosition = true;
        }
        #endregion
       
        public void DoUpdate()
        {
            GroundCheck();
            if (_characterPlayer._isMain)
            {
                Sendata();
                if(_characterPlayer._CharData._isDie|| UIManager.Instance.IsOpenUI)return;
                MainMove();
            }
            else
            {
                OtherMove();
            }
        }
        #region OtherMove
        private void OtherMove()
        {
            if (_characterPlayer._CharData._playerId > 0)
            {
                targetPosition = new Vector2(_characterPlayer._CharData._x, _characterPlayer._CharData._y);
                currentDir = (short)_characterPlayer._CharData._z;
            }
            if (hasTargetPosition)
            {
                var x = RoundToStep(targetPosition.x,0.2f);
                var y = RoundToStep(targetPosition.y, 0.2f);
                var x1 = RoundToStep(transform.position.x, 0.2f); 
                var y1 = RoundToStep(transform.position.y, 0.2f); 
                HandleDirection(currentDir);
                if (y > y1)
                {
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);
                    Vector2 newPos = Vector2.Lerp(transform.position, targetPosition, moveSmoothSpeed * Time.unscaledDeltaTime);
                    rb.MovePosition(newPos);
                    return;
                }

                if (y < y1)
                {
                   /* if (!isGrounded)
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);
                    else
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle, true);*/


                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);
                    Vector2 newPos = Vector2.Lerp(transform.position, targetPosition, moveSmoothSpeed * Time.unscaledDeltaTime);
                    rb.MovePosition(newPos);
                    return;
                }
                if (y == y1)
                {
                    if (x != x1 )
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                        Vector2 newPos = Vector2.Lerp(transform.position, targetPosition, moveSmoothSpeed * Time.unscaledDeltaTime);
                        rb.MovePosition(newPos);
                        return;
                    }
                    
                    if (x == x1 ) 
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle, true);
                        return;
                    }

                }
               
               


            }
            return;
        }
        #endregion

        #region SendataMove
        public void Sendata()
        {
            if (_characterPlayer._Animation._currentStatus == "base/" + PlayerAnimationState.PlayerIdle.ToString())
            {
                if (canSendIdle)
                {
                    float x = _parentAnimation.transform.localScale.x >= 0 ? 1f : -1f;
                    GameServer.gI().OnSendCharMove(1, transform.position, (short)x);
                    canSendIdle = false;                
                }
                return;
            }
            else
            {
                canSendIdle = true;
            }
            if (time >= 0.2f)
            {
                float x = _parentAnimation.transform.localScale.x >= 0 ? 1f : -1f;
                GameServer.gI().OnSendCharMove(1, transform.position, (short)x);
                time = 0;
            }
            else
            {
                time += Time.fixedUnscaledDeltaTime;
            }
        }
        #endregion
        #region Mainmove
        private void MainMove()
        {

            if (isBurrowing) return;
            HandleMovementInput();
            HandleJumpInput();
            HandleBurrowInput();
        }
        #endregion
        #region Movement
        private void HandleMovementInput()
        {
            float moveX = 0;
            if (isGrounded)
            {
                switch (_inputController.GetMove())
                {
                    case 3:
                        if (jumpCount >= maxJumpCount)
                        {
                            _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle, true);
                            rb.linearVelocity = Vector2.zero;
                        }
                        else
                        {
                            Jump();
                            _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);
                        }
                        break;
                    case 2:
                        MoveHo(1);
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                        break;
                    case 1:
                        MoveHo(-1);
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                        break;
                    case 6:
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle, true);
                        rb.linearVelocity = Vector2.zero;
                        break;
                    case 7:
                        MoveHoAndVe(1, 1);
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);
                        break;
                    case 8:
                        MoveHoAndVe(-1, 1);
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);
                        break;
                }

            }
            else
            {
                switch (_inputController.GetMove())
                {
                    case 6:
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);

                        break;
                    case 2:
                        moveX = 1;
                        MoveHo(moveX);
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);

                        break;
                    case 1:
                        {
                            moveX = -1;
                            MoveHo(moveX);
                            _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);

                        }

                        break;
                        /*  case 7:
                              MoveHoAndVe(1,-1);
                              _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);
                              break;
                          case 8:
                              MoveHoAndVe(-1,-1);
                              _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);
                              break;*/
                }
            }



        }
        #endregion
        public void MoveHo(float moveX)
        {
            HandleDirection(moveX);
            Vector2 velocity = rb.linearVelocity;
            velocity.x = moveX * moveSpeed;
            rb.linearVelocity = velocity;
        }
        public void MoveHoAndVe(float moveX, float sc)
        {
            HandleDirection(moveX);
            Vector2 velocity = rb.linearVelocity;
            velocity.x = moveX * moveSpeed;
            velocity.y = sc * jumpForce;
            rb.linearVelocity = velocity;
        }
        #region Jump
        private void HandleJumpInput()
        {

            if (jumpCount == maxJumpCount && Input.GetKeyDown(KeyCode.UpArrow))
            {
                _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerDoubleJump, false);
                Jump();
                return;
            }
        }

        private void Jump()
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpCount++;
            GameServer.gI().OnSendCharMove(1, transform.position, (short)_parentAnimation.transform.localScale.x);

        }
        #endregion

        #region Burrow
        private void HandleBurrowInput()
        {
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                if (canBurrow && Time.time - lastBurrowTime >= burrowCooldown)
                {
                    StartCoroutine(BurrowCoroutine());
                }
            }
        }

        private IEnumerator BurrowCoroutine()
        {
            isBurrowing = true;
            canBurrow = false;
            lastBurrowTime = Time.time;
            rb.linearVelocity = Vector2.zero;
            col.enabled = false;
            yield return new WaitForSeconds(burrowDuration);

            col.enabled = true;
            isBurrowing = false;
            yield return new WaitForSeconds(burrowCooldown);
            canBurrow = true;
        }
        #endregion

        #region Ground Check Logic
        private void GroundCheck()
        {
            isGrounded = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);

            if (isGrounded && _characterPlayer._Animation._currentStatus == $"base/{PlayerAnimationState.PlayerIdle.ToString()}")
            {
                jumpCount = 0;
            }
        }
        #endregion

        #region Public API
        /// <summary>
        /// Call this function when receiving new position from server
        /// </summary>
        public void OnReceiveMoveData(Vector2 playerPosition, short dir)
        {
            targetPosition = playerPosition;
            currentDir = dir;
            hasTargetPosition = true;
        }
        #endregion


        #region Private Helpers
        private void HandleDirection(float dir)
        {
            Vector3 scale = _parentAnimation.transform.localScale;
            if (dir == -1)
                scale.x = -Mathf.Abs(scale.x);
            else if (dir is 1 or 0)
                scale.x = Mathf.Abs(scale.x);

            _parentAnimation.transform.localScale = scale;
        }
        #endregion
        float RoundToStep(float value, float step)
        {
            return Mathf.Round(value / step) * step;
        }
    }
}

