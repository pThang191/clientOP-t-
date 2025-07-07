using UnityEngine;
using System.Collections;
using Sirenix.OdinInspector;
using UIScripts.SystemUI;

namespace CharacterScript.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class CharacterMovement : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;

        [Header("Jump")]
        public float jumpForce = 12f;
        public int maxJumpCount = 1;

        private InputController _inputController => InputController.Instance;
        public bool isJumping;
        public Vector3 jumpPosition = Vector2.zero;
        [Header("Burrow")]
        public float burrowDuration = 0.5f;
        public float burrowCooldown = 3.0f;
        public bool canBurrow = true;
        public bool canSendIdle = true;
        public GameObject _parentAnimation;

        public Rigidbody2D rb;
        private Collider2D col;
        [SerializeField] private CharacterPlayer _characterPlayer;

        [SerializeField] private int jumpCount;
        [ShowInInspector, ReadOnly] private bool isGrounded;
        private bool isBurrowing;
        private float lastBurrowTime;

        [Header("Ground Check")]
        public Transform groundCheckPoint;
        public float groundCheckRadius = 0.2f;
        public LayerMask groundLayer;

        public float moveSmoothSpeed = 10f;

        [SerializeField] private Vector2 targetPosition;
        private short currentDir;
        public float time;
        private bool hasTargetPosition = false;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            col = GetComponent<Collider2D>();
            hasTargetPosition = true;
        }

        public void Update()
        {
            GroundCheck();
            if (_characterPlayer._isMain)
            {
                Sendata();
                if (_characterPlayer._CharData._isDie /*|| UIManager.Instance.IsOpenUI*/) return;
                MainMove();
            }
            else
            {
                OtherMove();
            }
        }

        private void MainMove()
        {
            if (isBurrowing) return;
            HandleMovementInput();
            HandleJumpInput();
            HandleBurrowInput();
        }

        private void HandleMovementInput()
        {
            float moveX = 0f;
            float moveY = 0f;

            switch (_inputController.GetMove())
            {
                case 1: moveX = -1; break; // left
                case 2: moveX = 1; break;  // right
                case 4: moveY = -1; break; // down
                case 3: moveY = 1; break;  // up
                case 5: moveY = 1; ; break;
                case 6: moveY = 0; break;    
                case 7: moveX = 1; moveY = 1; break;   // up-right
                case 8: moveX = -1; moveY = 1; break;  // up-left
                case 9: moveX = 1; moveY = -1; break;  // down-right
                case 10: moveX = -1; moveY = -1; break; // down-left
                default: break;
            }

            Vector2 direction = new Vector2(moveX, moveY).normalized;
            if (isJumping)
            {
                var x = RoundToStep(transform.position.y, 0.3f);
                var y = RoundToStep(jumpPosition.y, 0.3f);
                if (x == y)
                {
                    rb.bodyType = RigidbodyType2D.Kinematic;
                    isJumping = false;
                    Vector3 pos = transform.position;
                    pos.y = jumpPosition.y;
                    transform.position = pos;
                }
               // direction = new Vector2(moveX, 0).normalized;
            }
            else
            {
                direction = new Vector2(moveX, moveY).normalized;
            }
            if (_inputController.GetMove() is 5)
            {
                if (!isJumping)
                {
                    jumpPosition = transform.position;
                   
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);
                    if (moveX != 0) HandleDirection(moveX);
                    rb.bodyType = RigidbodyType2D.Dynamic;
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                    rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                    isJumping = true;
                    return;
                }
                else
                {
                    return;
                }
               
               
            }

            if (direction != Vector2.zero)
            {
                if (isJumping)
                {
                    if (_inputController.GetMove() is 2)
                    {
                        moveX = 1;
                        MoveHo(moveX);
                    }
                    if (_inputController.GetMove() is 1)
                    {
                        moveX = -1;
                        MoveHo(moveX);
                    }
                }
                else
                {
                    rb.linearVelocity = direction * moveSpeed;

                    
                }
                _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                if (moveX != 0) HandleDirection(moveX);
            }
            else if (_inputController.GetMove() is 6)
            {
                if (!isJumping)
                {
                    rb.linearVelocity = Vector2.zero;
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle, true);
                }
                else
                {
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);
                }

            }
        }
        public void MoveHo(float moveX)
        {
            HandleDirection(moveX);
            Vector2 velocity = rb.linearVelocity;
            velocity.x = moveX * moveSpeed;
            rb.linearVelocity = velocity;
        }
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

        private void HandleJumpInput()
        {
            if (jumpCount == maxJumpCount && Input.GetKeyDown(KeyCode.UpArrow))
            {
                _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerDoubleJump, false);
                Jump();
            }
        }

        private void Jump()
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpCount++;
            GameServer.gI().OnSendCharMove(1, transform.position, (short)_parentAnimation.transform.localScale.x);
        }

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

        private Collider2D currentGround; // Mặt đất hiện tại
        private Collider2D Ground; // Mặt đất hiện tại

        private void GroundCheck()
        {
            Ground = Physics2D.OverlapCircle(groundCheckPoint.position, groundCheckRadius, groundLayer);
            if (Ground != currentGround)
            {
                isJumping = false;
                currentGround = Ground;
            }
            isGrounded = currentGround != null;

            if (isGrounded && _characterPlayer._Animation._currentStatus == $"base/{PlayerAnimationState.PlayerIdle.ToString()}")
            {
                jumpCount = 0;
            }
        }

        public void OnReceiveMoveData(Vector2 playerPosition, short dir)
        {
            targetPosition = playerPosition;
            currentDir = dir;
            hasTargetPosition = true;
        }

        private void HandleDirection(float dir)
        {
            Vector3 scale = _parentAnimation.transform.localScale;
            if (dir < 0) scale.x = -Mathf.Abs(scale.x);
            else scale.x = Mathf.Abs(scale.x);
            _parentAnimation.transform.localScale = scale;
        }

        private void OtherMove()
        {
            if (_characterPlayer._CharData._playerId > 0)
            {
                targetPosition = new Vector2(_characterPlayer._CharData._x, _characterPlayer._CharData._y);
                currentDir = (short)_characterPlayer._CharData._z;
            }

            if (hasTargetPosition)
            {
                var x = RoundToStep(targetPosition.x, 0.2f);
                var y = RoundToStep(targetPosition.y, 0.2f);
                var x1 = RoundToStep(transform.position.x, 0.2f);
                var y1 = RoundToStep(transform.position.y, 0.2f);

                HandleDirection(currentDir);

                if (y > y1)
                {
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);
                }
                else if (y < y1)
                {
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);
                }
                else if (x != x1)
                {
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                }
                else
                {
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle, true);
                }

                Vector2 newPos = Vector2.Lerp(transform.position, targetPosition, moveSmoothSpeed * Time.unscaledDeltaTime);
                rb.MovePosition(newPos);
            }
        }

        private float RoundToStep(float value, float step)
        {
            return Mathf.Round(value / step) * step;
        }
    }
}
