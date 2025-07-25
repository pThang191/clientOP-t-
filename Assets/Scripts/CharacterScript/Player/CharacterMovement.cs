using UnityEngine;
using System.Collections;
using Sirenix.OdinInspector;
using UIScripts.SystemUI;
using DG.Tweening;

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
        public bool isDoubleJumping;
        public bool isFall;
        public Vector3 jumpPosition = Vector2.zero;

        [Header("Burrow")]
        public float burrowDuration = 0.5f;
        public float burrowCooldown = 3.0f;
        public bool canBurrow = true;
        public bool canSendIdle = true;
        public GameObject _parentAnimation;

        public Rigidbody2D rb;
        [SerializeField] private BoxCollider2D col;
        [SerializeField] private CharacterPlayer _characterPlayer;

        [SerializeField] private int jumpCount;
        [ShowInInspector, ReadOnly] private bool isGrounded;
        private bool isBurrowing;
        private float lastBurrowTime;

        [Header("Ground Check")]
        public Transform groundCheckPoint;
        public Transform groundCheckPoint1;
        public float groundCheckRadius = 0.2f;
        public LayerMask groundLayer;

        public float moveSmoothSpeed = 10f;

        [SerializeField] private Vector2 targetPosition;
        private short currentDir;
        public float time;
        private bool hasTargetPosition = false;

        private void Awake()
        {

            hasTargetPosition = true;
            rb.linearVelocity = Vector2.zero;
        }
        private void FixedUpdate()
        {

            if (_characterPlayer._isMain)
            {
                if (UIManager.Instance.IsOpenUI) return;
                if (_characterPlayer._CharData._isDie)
                {
                    rb.bodyType = RigidbodyType2D.Static;
                    return;
                }
                MainMove();
            }
            else
            {
                if(UIManager.Instance.IsOpenUI)return;
               OtherMove();
            }
        }
        public void DoUpdate()
        {

        }
        public void Update()
        {
            if (_characterPlayer._isMain)
            {
                if ( UIManager.Instance.IsOpenUI) return;
                if (_characterPlayer._CharData._isDie)
                {
                    rb.bodyType=RigidbodyType2D.Static;
                    return;
                }
                HandleJumpInput();
                Sendata();
                if (Ground is null && !isJumping)
                {
                    isFall = true;
                    rb.gravityScale = 3;

                }
                else
                {
                    isFall = false;
                    
                }
            }
            GroundCheck();
          

        }

        private void MainMove()
        {
            if (isBurrowing) return;
            if (currentGround != null && currentGround.CompareTag("GroundB"))
            {
                if (!isGrounded)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, 3f);
                    rb.gravityScale = 3;
                }
            }
            if (!isJumping && currentGround != null/* && (currentGround.CompareTag("GroundA")|| currentGround.CompareTag("GroundC"))*/)
            {
                switch (_inputController.GetMove())
                {
                    case 3:
                        if (!IsGroundedUp()) return;
                        break;
                    case 4:
                        if (Ground is not null && Ground.CompareTag("GroundB")) return;
                        if (Ground is not null && Ground.CompareTag("GroundC"))
                        {
                            if (!IsGroundedDown())
                            {

                                isJumping = false;
                                rb.linearVelocity = new Vector2(0, 0f);
                                rb.gravityScale = 3;
                                if (currentGround.CompareTag("GroundC"))
                                    isFall = true;
                            }
                        }
                        if (!IsGroundedDown()) return;
                        break;
                    case 1:
                        if (currentGround.CompareTag("GroundA") || currentGround.CompareTag("GroundC"))
                        {
                            if (!IsGroundedLeft()) return;
                        }

                        break;
                    case 8 or 10:
                        if (currentGround.CompareTag("GroundB")) return;
                        if (!IsGroundedLeft()||!IsGroundedDown()||!IsGroundedUp()) return;
                        break;
                    case 2:
                        if (currentGround.CompareTag("GroundA") || currentGround.CompareTag("GroundC"))
                        {
                            if (!IsGroundedRight()) return;
                        }
                        break;
                    case 7 or 9:
                        if (currentGround.CompareTag("GroundB")) return;
                        if (!IsGroundedRight() || !IsGroundedDown()||!IsGroundedUp()) return;
                        break;
                }
            }

            HandleMovement();
        }
        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.tag == "GroundB")
            {
                if (isJumping) return;
                // rb.linearVelocity = new Vector2(0, 0f);
                rb.gravityScale = 3;
                MainLog.Log("Rời khỏi:", collision.gameObject.tag, ReadColor.BrownDark);
/*
                if (currentGround.CompareTag("GroundB"))
                   isFall = true;*/
            }
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {

            if (collision.gameObject.CompareTag("GroundB"))
            {
                isFall = false;
                isJumping = false;
                isDoubleJumping = false;
                jumpCount = 0;               
            }
            if (collision.gameObject.CompareTag("GroundE"))
            {
                foreach (ContactPoint2D contact in collision.contacts)
                {
                    // rb.linearVelocity = Vector2.zero;
                    Debug.Log($"Va chạm tại: {contact.point}, normal: {contact.normal}");
                    if (contact.normal.y > 0.2f)
                    {
                        isFall = false;
                        isJumping = false;
                        isDoubleJumping = false;
                        jumpCount = 0;
                        rb.gravityScale = 0;
                        break;
                    }
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("GroundA"))
            {
                if (jumpPosition == Vector3.positiveInfinity) return;
                if (currentGround != null && (currentGround.CompareTag("GroundB") || currentGround.CompareTag("GroundC")))
                {
                    Debug.Log("vaoaa");
                    isJumping = false;
                    isDoubleJumping = false;
                    isFall = false;
                    rb.gravityScale = 0;
                    rb.linearVelocity = new Vector2(0, 0f);
                    Vector3 vector3 = transform.position;
                    vector3.y = transform.transform.position.y - 0.2f;
                    transform.position = vector3;
                }
                jumpCount = 0;
            }
           
            if (collision.gameObject.CompareTag("GroundC")&& !isJumping)
            {
                if (currentGround!=null &&( currentGround.CompareTag("GroundA") || currentGround.CompareTag("GroundB")|| currentGround.CompareTag("GroundC")))
                {
                    Vector2 contactPoint = collision.ClosestPoint(transform.position);
                    Vector2 normal = (transform.position - (Vector3)contactPoint).normalized;
                    Vector3 vector3 = transform.position;
                  
                    Debug.Log($"Va chạm tại: {contactPoint}, normal ước lượng: {normal}");
                    if (normal.y > 0.2f)
                    {
                        vector3.y = transform.transform.position.y - 0.2f;
                    }
                    else
                    {
                        vector3.y = transform.transform.position.y + 0.2f;
                    }
                   
                    transform.position = vector3;
                    isJumping = false;
                    isDoubleJumping = false;
                    isFall = false;
                    rb.gravityScale = 0;
                    rb.linearVelocity = new Vector2(0, 0f);
                }
                jumpCount = 0;
            }
        }
        private void OnTriggerStay2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("GroundA"))
            {
                if (isFall)
                {
                    isFall = false;
                   
                    rb.linearVelocity = new Vector2(0, 0f);
                }
                if (!isJumping)
                {
                    rb.gravityScale = 0;
                }
            }
           
        }



        [Button]
        public void ResetVoid()
        {
            rb.linearVelocity = Vector3.zero;

            rb.gravityScale = 0;
        }
        public void HandleJumpInput()
        {
            if (isJumping /*&& _inputController.GetMove() != 5*/)
            {
                if (jumpPosition != Vector3.positiveInfinity)
                {
                    if (rb.linearVelocityY < 0)
                    {
                        float currentY = RoundToStep(transform.position.y, 0.3f);
                        float targetY = RoundToStep(jumpPosition.y, 0.3f);
                        if (currentY == targetY)
                        {
                            rb.gravityScale = 0;
                            isJumping = false;
                            isDoubleJumping = false;
                            rb.linearVelocity = Vector2.zero;
                            transform.position = new Vector3(transform.position.x, jumpPosition.y, transform.position.z);
                            jumpPosition = new Vector3(-1000, -1000, -1000);
                            jumpCount = 0;
                        }
                    }
                       
                }
                else
                {
                    // rb.linearVelocity = Vector2.zero;
                    rb.bodyType = RigidbodyType2D.Dynamic;
                    rb.gravityScale = 3;
                }
            }
            if (currentGround != null && _inputController.GetMove() == 5)
            {
                if (!isJumping)
                {
                    jumpPosition = currentGround.CompareTag("GroundB")
                   ? Vector3.positiveInfinity
                   : transform.position;

                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump);

                    if (_inputController.GetMove() == 1 || _inputController.GetMove() == 2)
                        HandleDirection(_inputController.GetMove() == 1 ? -1 : 1);
                    rb.linearVelocity = Vector2.zero;
                    rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                    isJumping = true;
                    rb.bodyType = RigidbodyType2D.Dynamic;
                    rb.gravityScale = 3;
                    float x = _parentAnimation.transform.localScale.x >= 0 ? 1f : -1f;
                    GameServer.gI().OnSendCharMove(5, transform.position, (short)x);
                    return;
                }
                else
                {
                    if (jumpCount < 1)
                    {
                        if (Input.GetKeyDown(KeyCode.Space))
                        {
                            isDoubleJumping = true;
                            _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerDoubleJump);
                            if (_inputController.GetMove() == 1 || _inputController.GetMove() == 2)
                                HandleDirection(_inputController.GetMove() == 1 ? -1 : 1);
                            rb.linearVelocity = Vector2.zero;
                            rb.AddForce(Vector2.up * (jumpForce/1.2f), ForceMode2D.Impulse);
                            isJumping = true;
                            rb.bodyType = RigidbodyType2D.Dynamic;
                            rb.gravityScale = 3;
                            float x = _parentAnimation.transform.localScale.x >= 0 ? 1f : -1f;
                            GameServer.gI().OnSendCharMove(5, transform.position, (short)x);
                            jumpCount++;
                        }

                    }
                   
                }

            }

        }
        public void MoveInputKey()
        {
            if (currentGround != null && _inputController.GetMove() == 5)
            {
                if (!isJumping)
                {
                    jumpPosition = currentGround.CompareTag("GroundB")
                   ? Vector3.positiveInfinity
                   : transform.position;

                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump);

                    if (_inputController.GetMove() == 1 || _inputController.GetMove() == 2)
                        HandleDirection(_inputController.GetMove() == 1 ? -1 : 1);
                    rb.linearVelocity = Vector2.zero;
                    rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                    isJumping = true;
                    rb.bodyType = RigidbodyType2D.Dynamic;
                    rb.gravityScale = 3;
                    float x = _parentAnimation.transform.localScale.x >= 0 ? 1f : -1f;
                    GameServer.gI().OnSendCharMove(5, transform.position, (short)x);
                    return;
                }
                else
                {
                    if (jumpCount < 1)
                    {
                        isDoubleJumping = true;
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerDoubleJump);
                        if (_inputController.GetMove() == 1 || _inputController.GetMove() == 2)
                            HandleDirection(_inputController.GetMove() == 1 ? -1 : 1);
                        rb.linearVelocity = Vector2.zero;
                        rb.AddForce(Vector2.up * (jumpForce / 1.2f), ForceMode2D.Impulse);
                        isJumping = true;
                        rb.bodyType = RigidbodyType2D.Dynamic;
                        rb.gravityScale = 3;
                        float x = _parentAnimation.transform.localScale.x >= 0 ? 1f : -1f;
                        GameServer.gI().OnSendCharMove(5, transform.position, (short)x);
                        jumpCount++;

                    }

                }

            }
        }
        private void HandleMovement()
        {
            float moveX = 0f;
            float moveY = 0f;

            switch (_inputController.GetMove())
            {
                case 1: moveX = -1; break;
                case 2: moveX = 1; break;
                case 4: moveY = -1; break;
                case 5: return;
                case 3: moveY = 1; break;
                case 6: moveY = 0; break;
                case 7: moveX = 1; moveY = 1; break;
                case 8: moveX = -1; moveY = 1; break;
                case 9: moveX = 1; moveY = -1; break;
                case 10: moveX = -1; moveY = -1; break;
                default: break;
            }

            Vector2 direction = new Vector2(moveX, moveY).normalized;

            if ((isFall || isJumping || isDoubleJumping) && _inputController.GetMove() == 6)
            {
                if (rb.linearVelocityY > 0)
                {
                    if (isDoubleJumping)
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerDoubleJump);

                    }
                    else
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump);

                    }

                }
                else
                {
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall);

                }
                return;
            }


            if (!isJumping)
            {
                Vector2 movement = direction * moveSpeed;
                if (!isFall)
                {
                    rb.MovePosition(rb.position + movement * Time.fixedDeltaTime);

                }

                if (direction != Vector2.zero)
                {
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                    if (moveX != 0) HandleDirection(moveX);
                }
                else if (_inputController.GetMove() == 6)
                {
                    rb.linearVelocity = Vector2.zero;
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle, true);
                }
            }
            else
            {
                if (_inputController.GetMove() == 1 || _inputController.GetMove() == 2)
                {
                    MoveHo(moveX);
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);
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

        public async void Sendata()
        {
            if (_characterPlayer._Animation._currentStatus == /*"base/" +*/ PlayerAnimationState.PlayerIdle.ToString())
            {
                if (canSendIdle)
                {
                    await UIDelaySystem.Delay(0.25f, this);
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
            float time12 = float.PositiveInfinity;
            if (isJumping || isFall)
            {
                time12 = 0.05f;
            }
            else
            {
                time12 = 0.2f;
            }
            if (time >= time12)
            {
                float x = _parentAnimation.transform.localScale.x >= 0 ? 1f : -1f;
                byte dx = byte.MaxValue;
                if (isJumping||isFall)
                {
                    if (isDoubleJumping)
                    {
                        dx = 10;
                    }
                    else
                    {
                        dx = 5;
                    }
                }
                else
                {
                    dx = 1;
                }
                GameServer.gI().OnSendCharMove(dx, transform.position, (short)x);
                time = 0;
            }
            else
            {
                time += Time.fixedUnscaledDeltaTime;
            }
        }
     

        [ShowInInspector] private Collider2D currentGround;
        [ShowInInspector] private Collider2D Ground;
        public bool IsGroundedRight()
        {
            Vector2 checkPos = (Vector2)col.bounds.center + Vector2.right * 0.5f;
            Collider2D hit = Physics2D.OverlapPoint(checkPos, groundLayer);
            return hit != null && (hit.CompareTag("GroundA") || hit.CompareTag("GroundC"));
        }

        public bool IsGroundedLeft()
        {
            Vector2 checkPos = (Vector2)col.bounds.center + Vector2.left * 0.5f;
            Collider2D hit = Physics2D.OverlapPoint(checkPos, groundLayer);
            return hit != null && (hit.CompareTag("GroundA") || hit.CompareTag("GroundC"));
        }

        public bool IsGroundedDown()
        {
            Vector2 checkPos = (Vector2)col.bounds.center + Vector2.down * 0.3f;
            Collider2D hit = Physics2D.OverlapPoint(checkPos, groundLayer);
            return hit != null && (hit.CompareTag("GroundA") || hit.CompareTag("GroundC"));
        }

        public bool IsGroundedUp()
        {

            Vector2 checkPos = (Vector2)col.bounds.center + Vector2.up * 0.3f;
            Collider2D hit = Physics2D.OverlapPoint(checkPos, groundLayer);
            return hit != null && (hit.CompareTag("GroundA") || hit.CompareTag("GroundC"));
        }



        private void GroundCheck()
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(groundCheckPoint.position, Vector2.down, 0.1f, groundLayer);

            Collider2D newGround = null;

            foreach (var hit in hits)
            {
                if (hit.collider != null && !hit.collider.CompareTag("Player") && hit.collider.gameObject.layer != LayerMask.NameToLayer("Target"))
                {
                    newGround = hit.collider;
                    break;
                }
            }
            Ground = newGround;
            if (newGround != null && newGround != currentGround)
            {
                currentGround = newGround;
               
            }
            if (newGround is null)
            {
                Ground = null;
            }
            isGrounded = currentGround != null;
            if (isGrounded && _characterPlayer._Animation._currentStatus == $"{PlayerAnimationState.PlayerIdle}")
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

        /*private void OtherMove()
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
                    if(_characterPlayer._CharData._key is 5)
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);

                    }
                    else
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                    }
                }
                else if (y < y1)
                {
                    if (_characterPlayer._CharData._key is 5)
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);

                    }
                    else
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                    }
                    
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
        }*/
        private Tween moveTween;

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
                    if (_characterPlayer._CharData._key is 5)
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump, true);

                    }
                    else
                    if (_characterPlayer._CharData._key is 10)
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerDoubleJump, true);

                    }
                    else
                    {
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);

                    }
                }
                else if (y < y1)
                {
                    if (_characterPlayer._CharData._key is 5 or 10)
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);
                    else
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                }
                else if (x != x1)
                {
                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerRun, true);
                }
                else
                {
                    if (_characterPlayer._CharData._key is 5 or 10)
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerFall, true);
                    else
                        _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerIdle, true);

                }


                if (moveTween != null && moveTween.IsActive()) moveTween.Kill();
                float distance = Vector2.Distance(transform.position, targetPosition);
                float duration = distance / moveSmoothSpeed + 0.01f;
                moveTween = rb.DOMove(targetPosition, duration).SetEase(Ease.Linear);
            }
        }

        private float RoundToStep(float value, float step)
        {
            return Mathf.Round(value / step) * step;
        }
    }
}
