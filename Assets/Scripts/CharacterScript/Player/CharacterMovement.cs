using UnityEngine;
using System.Collections;
using Sirenix.OdinInspector;
using UIScripts.SystemUI;
using DG.Tweening;
using Unity.VisualScripting;

namespace CharacterScript.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class CharacterMovement : MonoBehaviour
    {
        [Header("Movement")]

        /// <summary>
        /// Tốc độ di chuyển cơ bản của nhân vật.
        /// </summary>
        public float moveSpeed = 5f;

        [Header("Jump")]

        /// <summary>
        /// Lực nhảy của nhân vật khi bật lên.
        /// </summary>
        public float jumpForce = 12f;

        /// <summary>
        /// Số lần nhảy tối đa có thể thực hiện liên tiếp (1 = chỉ nhảy 1 lần, 2 = nhảy kép).
        /// </summary>
        public int maxJumpCount = 1;

        /// <summary>
        /// Kiểm tra trạng thái đang trong quá trình nhảy.
        /// </summary>
        public bool isJumping;

        /// <summary>
        /// Đã thực hiện nhảy thứ hai (nhảy kép).
        /// </summary>
        public bool isDoubleJumping;

        /// <summary>
        /// Nhân vật đang rơi xuống.
        /// </summary>
        public bool isFall;

        /// <summary>
        /// Vị trí khi nhảy, dùng để ghi lại toạ độ lần cuối trước khi rời mặt đất.
        /// </summary>
        public Vector3 jumpPosition = Vector3.zero;

        private InputController _inputController => InputController.Instance;

        [Header("Burrow")]

        /// <summary>
        /// Thời gian trồi/lặn đất (animation burrow) kéo dài.
        /// </summary>
        public float burrowDuration = 0.5f;

        /// <summary>
        /// Thời gian hồi chiêu cho kỹ năng burrow.
        /// </summary>
        public float burrowCooldown = 3.0f;

        /// <summary>
        /// Cờ cho phép thực hiện burrow.
        /// </summary>
        public bool canBurrow = true;

        /// <summary>
        /// Có được phép gửi animation idle về không sau khi burrow.
        /// </summary>
        public bool canSendIdle = true;

        /// <summary>
        /// GameObject cha chứa animation, dùng để ẩn/hiện khi burrow.
        /// </summary>
        public GameObject _parentAnimation;


        /// <summary>
        /// Rigidbody2D của nhân vật, dùng để áp lực vật lý (di chuyển, nhảy...).
        /// </summary>
        public Rigidbody2D rb;

        /// <summary>
        /// Collider chính của nhân vật.
        /// </summary>
        [SerializeField] private BoxCollider2D col;

        /// <summary>
        /// Tham chiếu đến nhân vật điều khiển logic.
        /// </summary>
        [SerializeField] private CharacterPlayer _characterPlayer;

        /// <summary>
        /// Biến đếm số lần đã nhảy.
        /// </summary>
        [SerializeField] private int jumpCount;

        /// <summary>
        /// Đang tiếp đất hay không (chỉ đọc – xem từ hệ thống ground check).
        /// </summary>
        [ShowInInspector, ReadOnly] private bool isGrounded;

        /// <summary>
        /// Cờ đang trong trạng thái burrowing.
        /// </summary>
        private bool isBurrowing;

        /// <summary>
        /// Thời điểm lần cuối thực hiện burrow.
        /// </summary>
        private float lastBurrowTime;


        [Header("Ground Check")]

        /// <summary>
        /// Điểm kiểm tra va chạm với mặt đất (thường dưới chân nhân vật).
        /// </summary>
        public Transform groundCheckPoint;

        /// <summary>
        /// Điểm kiểm tra phụ (ví dụ dùng khi cần kiểm tra mặt đất rộng).
        /// </summary>
        public Transform groundCheckPoint1;

        /// <summary>
        /// Bán kính kiểm tra mặt đất (tạo hình tròn kiểm tra va chạm).
        /// </summary>
        public float groundCheckRadius = 0.2f;

        /// <summary>
        /// Layer mask chỉ định đâu là mặt đất.
        /// </summary>
        public LayerMask groundLayer;


        /// <summary>
        /// Tốc độ làm mượt di chuyển (dùng cho Lerp hoặc SmoothDamp).
        /// </summary>
        public float moveSmoothSpeed = 10f;

        /// <summary>
        /// Vị trí mục tiêu cần di chuyển đến.
        /// </summary>
        [SerializeField] private Vector2 targetPosition;

        /// <summary>
        /// Hướng hiện tại của nhân vật (-1: trái, 1: phải).
        /// </summary>
        private short currentDir;

        /// <summary>
        /// Bộ đếm thời gian tổng hợp (có thể dùng cho burrow cooldown, delay...).
        /// </summary>
        public float time;

        /// <summary>
        /// Cờ xác định có vị trí mục tiêu hay không.
        /// </summary>
        private bool hasTargetPosition = false;


        /// <summary>
        /// Hàm Awake – được gọi khi object được khởi tạo lần đầu.
        /// Đặt trạng thái ban đầu và reset vận tốc.
        /// </summary>
        private void Awake()
        {
            hasTargetPosition = true;
            rb.linearVelocity = Vector2.zero; // Reset vận tốc khi khởi tạo
        }

       
      

        /// <summary>
        /// Hàm OnEnable – được gọi khi object được bật.
        /// Reset trạng thái nhảy và rơi.
        /// </summary>
        private void OnEnable()
        {
            isFall = false;
            isJumping = false;
            isDoubleJumping = false;
        }
        /// <summary>
        /// Hàm FixedUpdate – xử lý logic vật lý theo khung hình cố định.
        /// Điều hướng flow tùy theo nhân vật là chính (player) hay phụ (other player).
        /// </summary>
        public void DoFixedUpdate()
        {
            if (_characterPlayer._isMain)
            {              
                if (UIManager.Instance.IsOpenUI || InputController.Instance.isAuto || _characterPlayer._Animation._isSkill) return;               
                if (_characterPlayer._CharData._isDie)
                {
                    rb.bodyType = RigidbodyType2D.Static;
                    return;
                }               
                MainMove();
            }
            else
            {
                if (UIManager.Instance.IsOpenUI || _characterPlayer._Animation._isSkill) return;
             
                OtherMove();
            }
        }
        /// <summary>
        /// Hàm placeholder để xử lý update riêng (nếu muốn tách logic cụ thể).
        /// </summary>
        public void DoUpdate()
        {
            if (_characterPlayer._isMain)
            {          
                if (UIManager.Instance.IsOpenUI || _characterPlayer._Animation._isSkill) return;
                Sendata();
                if (InputController.Instance.isAuto) return;               
                if (_characterPlayer._CharData._isDie)
                {
                    rb.bodyType = RigidbodyType2D.Static;
                    return;
                }             
                HandleJumpInput();                       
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

        /// <summary>
        /// Hàm Update – xử lý logic theo mỗi frame.
        /// Gọi cho nhân vật chính, xử lý input nhảy, gửi dữ liệu, và xác định trạng thái rơi.
        /// </summary>
        public void Update()
        {
            if (currentGround != null && _inputController.GetMove() == 5)
            {
                if (isJumping)              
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
                            rb.AddForce(Vector2.up * (jumpForce / 1.2f), ForceMode2D.Impulse);

                            isJumping = true;
                            rb.bodyType = RigidbodyType2D.Dynamic;
                            rb.gravityScale = 3;

                            float x = _parentAnimation.transform.localScale.x >= 0 ? 1f : -1f;
                            GameServer.gI().OnSendCharMove(10, transform.position, (short)x);

                            jumpCount++; 
                        }
                    }
                }
            }
        }


        /// <summary>
        /// Xử lý logic di chuyển chính của nhân vật điều khiển.
        /// Bao gồm:
        /// - Kiểm tra trạng thái burrow.
        /// - Xử lý đặc thù khi đứng trên từng loại mặt đất (`GroundA`, `GroundB`, `GroundC`).
        /// - Dựa vào input (1–10) để kiểm tra điều kiện va chạm hướng trước khi cho phép di chuyển.
        /// - Gọi `HandleMovement()` nếu di chuyển được.
        /// </summary>
        private void MainMove()
        {
            // Nếu đang trong trạng thái burrow thì không xử lý di chuyển
            if (isBurrowing) return;

            // Nếu đang trên mặt đất GroundB và không grounded → nhảy nhẹ lên
            if (currentGround != null && currentGround.CompareTag("GroundB"))
            {
                if (!isGrounded)
                {
                    rb.linearVelocity = new Vector2(rb.linearVelocity.x, 3f); // Nhảy nhẹ
                    rb.gravityScale = 3;
                }
            }

            // Chỉ xử lý kiểm tra input khi đang không nhảy và có mặt đất
            if (!isJumping && currentGround != null)
            {
                switch (_inputController.GetMove())
                {
                    case 3: // Lên trên
                        //if (!IsGroundedUp()) return;

                        break;

                    case 4: // Xuống dưới
                        if (Ground is not null && Ground.CompareTag("GroundB")) return;

                       // if (!IsGroundedDown()) return;

                        break;

                    case 1: // Trái
                       /* if (currentGround is not null && currentGround.CompareTag("GroundA") || currentGround.CompareTag("GroundC"))
                        {
                            if (!IsGroundedLeft()) return;
                        }*/
                        break;

                    case 8 or 10: // Diagonal trái lên / phải lên
                        if (currentGround.CompareTag("GroundB")) return;
                        if (currentGround is not null && currentGround.CompareTag("GroundA"))
                        {
                            if (!IsGroundedLeft() || !IsGroundedDown() || !IsGroundedUp()) return;
                        }

                        break;

                    case 2: // Phải
                       /* if (currentGround is not null && currentGround.CompareTag("GroundA") || currentGround.CompareTag("GroundC"))
                        {
                            if (!IsGroundedRight()) return;
                        }*/
                        break;

                    case 7 or 9: // Diagonal phải xuống / trái xuống
                        if (currentGround.CompareTag("GroundB")) return;
                        if (currentGround is not null && currentGround.CompareTag("GroundA"))
                        {
                            if (!IsGroundedRight() || !IsGroundedDown() || !IsGroundedUp()) return;
                        }
                        break;
                }
            }

            // Nếu không bị chặn bởi logic địa hình → thực hiện di chuyển
            HandleMovement();
        }

        /// <summary>
        /// Được gọi khi nhân vật ngừng va chạm với một collider (2D).
        /// Nếu rời khỏi nền đất `"GroundB"` và không đang nhảy,
        /// thì bật lại trọng lực để cho nhân vật bắt đầu rơi.
        /// </summary>
        /// <param name="collision">Thông tin va chạm.</param>
        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.tag == "GroundB")
            {
                // Nếu đang nhảy, không xử lý logic rơi
                if (isJumping) return;

                // Cho rơi tự do sau khi rời khỏi GroundB
                rb.gravityScale = 3;

                // Ghi log debug thông tin rời khỏi mặt đất
                MainLog.Log("Rời khỏi:", collision.gameObject.tag, ReadColor.BrownDark);

                // Có thể bật lại trạng thái rơi nếu cần
                /*
                if (currentGround.CompareTag("GroundB"))
                    isFall = true;
                */
            }
        }

        /// <summary>
        /// Được gọi khi nhân vật bắt đầu va chạm với một collider 2D.
        /// Xử lý theo từng loại nền đất: GroundB, GroundE, GroundD.
        /// </summary>
        /// <param name="collision">Thông tin va chạm.</param>
        private void OnCollisionEnter2D(Collision2D collision)
        {
            // Khi tiếp đất tại GroundB → reset trạng thái nhảy
            if (collision.gameObject.CompareTag("GroundB"))
            {
                isFall = false;
                isJumping = false;
                isDoubleJumping = false;
                jumpCount = 0;
            }

            // Khi va chạm với GroundE → kiểm tra hướng va chạm trước khi xử lý
            if (collision.gameObject.CompareTag("GroundE"))
            {
                foreach (ContactPoint2D contact in collision.contacts)
                {
                    Debug.Log($"Va chạm tại: {contact.point}, normal: {contact.normal}");

                    // Chỉ xử lý khi va chạm từ trên xuống (normal hướng lên)
                    if (contact.normal.y > 0.2f)
                    {
                        isFall = false;
                        isJumping = false;
                        isDoubleJumping = false;
                        jumpCount = 0;

                        // Tắt trọng lực để không bị rơi tiếp
                        rb.gravityScale = 0;
                        break;
                    }
                }
            }

            // Khi chạm GroundD → hủy chế độ tự động điều khiển (Auto)
            if (collision.gameObject.CompareTag("GroundD"))
            {
                InputController.Instance.isAuto = false;
                isFall = false;
                isJumping = false;
                isDoubleJumping = false;
                jumpCount = 0;
            }
        }
        

        /// <summary>
        /// Được gọi khi collider dạng Trigger của nhân vật chạm vào một đối tượng khác.
        /// Xử lý tương tác với các nền đặc biệt: GroundA và GroundC.
        /// </summary>
        /// <param name="collision">Collider đối tượng va chạm.</param>
        private void OnTriggerEnter2D(Collider2D collision)
        {
            // ===== Xử lý khi va vào GroundA =====
            if (collision.gameObject.CompareTag("GroundA"))
            {
                // Nếu chưa từng nhảy thì bỏ qua
                if (jumpPosition == Vector3.positiveInfinity) return;

                // Kiểm tra đang đứng trên GroundB hoặc GroundC thì mới xử lý
                if (currentGround != null &&
                    (currentGround.CompareTag("GroundB") /*|| currentGround.CompareTag("GroundC")*/))
                {
                    Debug.Log("vaoaa");

                    // Reset trạng thái nhảy & rơi
                    isJumping = false;
                    isDoubleJumping = false;
                    isFall = false;

                    // Tắt trọng lực và dừng chuyển động
                    rb.gravityScale = 0;
                    rb.linearVelocity = new Vector2(0, 0f);

                    // Điều chỉnh nhẹ vị trí nhân vật xuống dưới để tránh trôi nổi
                    Vector3 vector3 = transform.position;
                    vector3.y -= 0.2f;
                    transform.position = vector3;
                }

                // Reset số lần nhảy
                jumpCount = 0;
            }
            
            // ===== Xử lý khi va vào GroundC (cầu thang / đường đi chéo) =====
            /* if (collision.gameObject.CompareTag("GroundC") && !isJumping)
             {
                 if (currentGround != null &&
                     (currentGround.CompareTag("GroundA") || currentGround.CompareTag("GroundB") || currentGround.CompareTag("GroundC")))
                 {
                     // Xác định điểm tiếp xúc gần nhất với nhân vật
                     Vector2 contactPoint = collision.ClosestPoint(transform.position);
                     Vector2 normal = (transform.position - (Vector3)contactPoint).normalized;
                     Vector3 vector3 = transform.position;

                     Debug.Log($"Va chạm tại: {contactPoint}, normal ước lượng: {normal}");

                     // Ước lượng hướng tiếp xúc để điều chỉnh vị trí cho hợp lý (tránh trượt)
                     if (normal.y > 0.2f)
                     {
                         vector3.y -= 0.2f;
                     }
                     else
                     {
                         vector3.y += 0.2f;
                     }

                     // Áp dụng điều chỉnh vị trí
                     transform.position = vector3;

                     // Reset trạng thái
                     isJumping = false;
                     isDoubleJumping = false;
                     isFall = false;
                     rb.gravityScale = 0;
                     rb.linearVelocity = new Vector2(0, 0f);
                 }

                 // Reset số lần nhảy
                 jumpCount = 0;
             }*/
        }

        /// <summary>
        /// Được gọi mỗi frame khi nhân vật vẫn đang trong vùng va chạm trigger với GroundA.
        /// Dùng để ổn định trạng thái rơi và kiểm soát trọng lực khi đứng trên nền.
        /// </summary>
        /// <param name="collision">Collider của đối tượng va chạm.</param>
        private void OnTriggerStay2D(Collider2D collision)
        {
            // Nếu đang đứng trên nền GroundA
            if (collision.gameObject.CompareTag("GroundA"))
            {
                // Nếu trước đó bị rơi, nhưng bây giờ đã chạm đất thì reset trạng thái rơi
                if (isFall)
                {
                    isFall = false;

                    // Dừng mọi chuyển động theo trục Y để không trượt hoặc bật lên
                    rb.linearVelocity = new Vector2(0, 0f);
                }

                // Nếu không trong trạng thái nhảy, thì tắt trọng lực để đứng yên
                if (!isJumping)
                {
                    rb.gravityScale = 0;
                }
            }
        }
      

        /// <summary>
        /// Kiểm tra xem vị trí hiện tại của đối tượng có nằm trên đối tượng có tag "GroundD" không.
        /// </summary>
        /// <returns>Trả về true nếu đối tượng đang đứng trên GroundD, ngược lại false.</returns>
        public bool IsClickOnGroundD()
        {
            // Chuyển vị trí hiện tại từ tọa độ local sang tọa độ thế giới (world space)
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(transform.position);

            // Tạo vị trí 2D để kiểm tra va chạm
            Vector2 checkPos = new Vector2(worldPos.x, worldPos.y);

            // Kiểm tra xem có Collider2D nào nằm tại vị trí checkPos
            Collider2D col = Physics2D.OverlapPoint(checkPos);

            // Nếu có collider và tag của nó là "GroundD" thì trả về true
            return col != null && col.CompareTag("GroundD");
        }



        [Button]
        public void ResetVoid()
        {
            rb.linearVelocity = Vector3.zero;

            rb.gravityScale = 0;
        }
        /// <summary>
        /// Xử lý logic nhảy và nhảy đôi của nhân vật.
        /// </summary>
        /// <remarks>
        /// - Nếu đang đứng trên mặt đất và nhận input nhảy (GetMove() == 5):
        ///     - Nếu chưa nhảy → thực hiện nhảy.
        ///     - Nếu đang nhảy và chưa nhảy đôi → kiểm tra phím Space để thực hiện nhảy đôi.
        /// - Nếu đang rơi và có <c>jumpPosition</c> xác định:
        ///     - Khi vị trí Y hiện tại ≈ <c>jumpPosition.y</c> → dừng nhảy và đặt cứng lại vị trí.
        /// - Cập nhật hướng, trạng thái Rigidbody2D, animation và gửi thông tin nhảy lên server.
        /// </remarks>

        public void HandleJumpInput()
        {
            // Nếu đang nhảy
            if (isJumping)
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
                            jumpPosition = new Vector3(-1000, -1000, -1000); // Reset lại
                            jumpCount = 0;
                        }
                    }
                }
                else
                {
                  
                    rb.bodyType = RigidbodyType2D.Dynamic;
                    rb.gravityScale = 3;
                }
            }

            // Nếu đang đứng trên ground và người chơi nhấn nhảy (move == 5)
            if (currentGround != null && _inputController.GetMove() == 5)
            {
                if (!isJumping)
                {
                    jumpPosition = currentGround.CompareTag("GroundB")
                        ? new Vector3(-1000, -1000, -1000)
                        : transform.position;

                    _characterPlayer._Animation.PlayAnimation(PlayerAnimationState.PlayerJump);

                    // Xử lý hướng nếu người chơi đang bấm trái/phải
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
                            rb.AddForce(Vector2.up * (jumpForce / 1.2f), ForceMode2D.Impulse);

                            isJumping = true;
                            rb.bodyType = RigidbodyType2D.Dynamic;
                            rb.gravityScale = 3;

                            float x = _parentAnimation.transform.localScale.x >= 0 ? 1f : -1f;
                            GameServer.gI().OnSendCharMove(10, transform.position, (short)x);

                            jumpCount++; // Chỉ cho nhảy đôi 1 lần
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Xử lý hành động nhảy và nhảy đôi khi người chơi nhấn phím nhảy.
        /// </summary>
        /// <remarks>
        /// - Nếu nhân vật đang đứng trên mặt đất và người chơi nhấn nhảy (input == 5):
        ///     - Nếu chưa nhảy: thực hiện nhảy chính.
        ///     - Nếu đã nhảy nhưng chưa nhảy đôi: thực hiện nhảy đôi.
        /// - Hệ thống sẽ cập nhật trạng thái nhảy, hướng di chuyển, trọng lực, hoạt ảnh và gửi vị trí lên server.
        /// </remarks>       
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
        /// <summary>
        /// Xử lý di chuyển ngang, dọc và hoạt ảnh tương ứng cho nhân vật dựa trên input.
        /// </summary>
        /// <remarks>
        /// - Dựa vào input từ <c>_inputController.GetMove()</c>, xác định hướng di chuyển theo trục X và Y.
        /// - Nếu nhân vật đang trong trạng thái nhảy hoặc rơi:
        ///     - Phát hoạt ảnh nhảy, nhảy đôi hoặc rơi tùy theo <c>linearVelocityY</c>.
        /// - Nếu nhân vật không nhảy:
        ///     - Di chuyển bằng <c>rb.MovePosition</c> nếu không rơi.
        ///     - Phát hoạt ảnh chạy khi có hướng di chuyển hoặc đứng yên nếu input == 6.
        /// - Nếu đang nhảy và có input trái/phải → xử lý hướng + phát hoạt ảnh rơi.
        /// </remarks>
        private void HandleMovement()
        {
            float moveX = 0f;
            float moveY = 0f;

            switch (_inputController.GetMove())
            {
                case 1:
                    if (isJumping) { moveX = -1; }
                    else
                    {
                        if (IsGroundedLeft())
                        {
                            moveX = -1; moveY = 0;
                        }
                        else
                        {
                            if (IsGroundedDown())
                            {
                                moveX = 0; moveY = -1;
                            }
                            else
                            {
                                if (IsGroundedUp())
                                {
                                    moveX = 0; moveY = 1;
                                }
                            }
                        }
                    }
                    break;
                case 2:
                    if (isJumping) { moveX = 1; } else
                    {
                        if (IsGroundedRight())
                        {
                            moveX = 1; moveY = 0;
                        }
                        else
                        {
                            if (IsGroundedDown())
                            {
                                moveX = 0; moveY = -1;
                            }
                            else
                            {
                                if (IsGroundedUp())
                                {
                                    moveX = 0; moveY = 1;
                                }
                            }
                        }
                    }
                   
                   
                    
                   
                    break;
                case 4:
                    if (IsGroundedDown())
                    {
                        moveY = -1; moveX = 0;
                    }
                    else
                    {
                        if (IsGroundedRight())
                        {
                            moveY = 0; moveX = 1;
                        }
                        else
                        {
                            if (IsGroundedLeft())
                            {
                                moveY = 0; moveX = -1;
                            }
                        }
                    }
                    break;
                case 5: return;
                case 3:
                    if (IsGroundedUp())
                    {
                        moveY = 1;moveX = 0;
                    }
                    else
                    {
                        if (IsGroundedRight())
                        {
                            moveY = 0; moveX = 1;
                        }
                        else
                        {
                            if (IsGroundedLeft())
                            {
                                moveY = 0; moveX = -1;
                            }
                        }
                    }
                    
                    break;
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
                        var state = _characterPlayer._isBlock
                            ? PlayerAnimationState.PlayerBlock
                            : PlayerAnimationState.PlayerDoubleJump;
                        _characterPlayer._Animation.PlayAnimation(state);

                    }
                    else
                    {
                        var state = _characterPlayer._isBlock
                           ? PlayerAnimationState.PlayerBlock
                           : PlayerAnimationState.PlayerJump;
                        _characterPlayer._Animation.PlayAnimation(state);

                    }

                }
                else
                {
                    var state = _characterPlayer._isBlock
                           ? PlayerAnimationState.PlayerBlock
                           : PlayerAnimationState.PlayerFall;
                    _characterPlayer._Animation.PlayAnimation(state);

                }
                return;
            }


            if (!isJumping)
            {
                Vector2 movement = direction * moveSpeed;

                if (!isFall)
                {
                    rb.MovePosition(rb.position); // ép đứng yên
                    rb.MovePosition(rb.position + movement * Time.fixedUnscaledDeltaTime);
                          movement = Vector2.zero;

                }

                if (direction != Vector2.zero)
                {
                  
                    var state = _characterPlayer._isBlock
                          ? PlayerAnimationState.PlayerBlock
                          : PlayerAnimationState.PlayerRun;
                    _characterPlayer._Animation.PlayAnimation(state,true);
                    if (moveX != 0) HandleDirection(moveX);
                }
                else if (_inputController.GetMove() == 6)
                {
                    rb.linearVelocity = Vector2.zero;
                    var state = _characterPlayer._isBlock
                         ? PlayerAnimationState.PlayerBlock
                         : PlayerAnimationState.PlayerIdle;
                    _characterPlayer._Animation.PlayAnimation(state,true);
                }
            }
            else
            {
                if (_inputController.GetMove() is 1 or 2 or 7 or 8)
                {
                    MoveHo(moveX);
                    
                }
                var state = _characterPlayer._isBlock
                        ? PlayerAnimationState.PlayerBlock
                        : PlayerAnimationState.PlayerFall;
                _characterPlayer._Animation.PlayAnimation(state);
            }
        }
        /// <summary>
        /// Di chuyển nhân vật theo trục X trong không trung (khi đang nhảy hoặc rơi).
        /// </summary>
        /// <param name="moveX">
        /// Hướng di chuyển theo trục X: -1 (trái), 1 (phải).
        /// </param>
        /// <remarks>
        /// - Cập nhật hướng xoay của nhân vật bằng <see cref="HandleDirection"/>.
        /// - Điều chỉnh vận tốc theo trục X, giữ nguyên vận tốc Y.
        /// - Tốc độ được tính theo thuộc tính <c>_characterPlayer._CharData._Speed</c>.
        /// </remarks>
        public void MoveHo(float moveX)
        {
            HandleDirection(moveX);
            Vector2 velocity = rb.linearVelocity;
            velocity.x = moveX * _characterPlayer._CharData._Speed;
            //velocity.y = 0;
            rb.linearVelocity = velocity;
        }
        /// <summary>
        /// Gửi dữ liệu vị trí và trạng thái chuyển động của nhân vật lên server.
        /// </summary>
        /// <remarks>
        /// - Nếu nhân vật đang ở trạng thái <c>Idle</c>:
        ///     - Chỉ gửi thông tin một lần sau mỗi 0.25 giây nhờ biến <c>canSendIdle</c>.
        /// - Nếu không phải <c>Idle</c>:
        ///     - Reset <c>canSendIdle</c> để cho phép gửi <c>Idle</c> lần sau.
        /// - Căn cứ vào trạng thái <c>isJumping</c>, <c>isFall</c>, <c>isDoubleJumping</c> để quyết định:
        ///     - Gửi mã trạng thái (1: thường, 5: nhảy, 10: nhảy đôi) mỗi khoảng thời gian phù hợp:
        ///         - 0.05s nếu đang nhảy hoặc rơi.
        ///         - 0.2s nếu đang di chuyển bình thường.
        /// </remarks>
        public async void Sendata()
        {
            if (_characterPlayer._Animation._currentStatus == $"Base/Base{_characterPlayer._CharData._class}/{PlayerAnimationState.PlayerIdle.ToString()}")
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
            Vector2 checkPos = (Vector2)col.bounds.center + Vector2.down * 0.5f;
            Collider2D hit = Physics2D.OverlapPoint(checkPos, groundLayer);
            return hit != null && (hit.CompareTag("GroundA") || hit.CompareTag("GroundC"));
        }

        public bool IsGroundedUp()
        {
            Vector2 checkPos = (Vector2)col.bounds.center + Vector2.up * 0.5f;
            Collider2D hit = Physics2D.OverlapPoint(checkPos, groundLayer);
            return hit != null && (hit.CompareTag("GroundA") || hit.CompareTag("GroundC"));
        }


        /// <summary>
        /// Kiểm tra xem nhân vật có đang đứng trên mặt đất hay không bằng Raycast xuống dưới.
        /// </summary>
        /// <remarks>
        /// - Dùng <see cref="Physics2D.RaycastAll"/> từ vị trí <c>groundCheckPoint</c> theo hướng xuống để phát hiện mặt đất.
        /// - Bỏ qua va chạm với chính nhân vật (<c>tag == "Player"</c>) và layer "Target".
        /// - Nếu phát hiện mặt đất mới, gán vào <c>currentGround</c>.
        /// - Cập nhật biến <c>isGrounded</c>.
        /// - Nếu đang đứng trên mặt đất và đang ở trạng thái Idle, reset lại <c>jumpCount</c> (cho phép nhảy tiếp).
        /// </remarks>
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

        /// <summary>
        /// Nhận dữ liệu vị trí và hướng di chuyển từ server hoặc người chơi khác.
        /// </summary>
        /// <param name="playerPosition">Vị trí mới của nhân vật được gửi từ server.</param>
        /// <param name="dir">
        /// Hướng hiện tại của nhân vật: 1 (phải), -1 (trái).
        /// </param>
        /// <remarks>
        /// - Cập nhật vị trí đích cần di chuyển đến.
        /// - Ghi nhận hướng hiện tại.
        /// - Đánh dấu đã có vị trí mới để xử lý di chuyển.
        /// </remarks>
        public void OnReceiveMoveData(Vector2 playerPosition, short dir)
        {
            targetPosition = playerPosition;
            currentDir = dir;
            hasTargetPosition = true;
        }
        /// <summary>
        /// Xoay hướng nhân vật dựa trên giá trị đầu vào theo trục X.
        /// </summary>
        /// <param name="dir">
        /// Hướng di chuyển: <c>-1</c> để quay sang trái, <c>1</c> để quay sang phải.
        /// </param>
        /// <remarks>
        /// - Hàm này điều chỉnh <c>localScale.x</c> của đối tượng <c>_parentAnimation</c> để lật nhân vật.
        /// - Nếu <paramref name="dir"/> nhỏ hơn 0 → nhân vật quay trái.
        /// - Nếu lớn hơn hoặc bằng 0 → nhân vật quay phải.
        /// </remarks>
        public void HandleDirection(float dir)
        {
            Vector3 scale = _parentAnimation.transform.localScale;
            if (dir < 0) scale.x = -Mathf.Abs(scale.x);
            else scale.x = Mathf.Abs(scale.x);
            _parentAnimation.transform.localScale = scale;
        }      
        private Tween moveTween;
        /// <summary>
        /// Di chuyển nhân vật khác (không phải người chơi chính) dựa trên dữ liệu vị trí và trạng thái nhận được.
        /// </summary>
        /// <remarks>
        /// - Lấy thông tin vị trí và hướng từ <c>_CharData</c> nếu <c>_playerId > 0</c>.
        /// - So sánh vị trí hiện tại với vị trí mục tiêu (làm tròn theo step 0.2).
        /// - Tùy theo chênh lệch trục Y/X và phím đang nhấn (<c>_key</c>), phát hoạt ảnh tương ứng:
        ///     - <c>5</c>: nhảy thường → Jump.
        ///     - <c>10</c>: nhảy đôi → DoubleJump.
        ///     - Nếu Y tăng: lên → Jump/DoubleJump/Run.
        ///     - Nếu Y giảm: rơi → Fall.
        ///     - Nếu X thay đổi: chạy → Run.
        ///     - Nếu không thay đổi: đứng yên hoặc rơi → Idle/Fall.
        /// - Dùng DOTween để tween đến vị trí mục tiêu với tốc độ mượt theo <c>moveSmoothSpeed</c>.
        /// </remarks>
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
                        var state = _characterPlayer._isBlock
                            ? PlayerAnimationState.PlayerBlock
                            : PlayerAnimationState.PlayerJump;
                        _characterPlayer._Animation.PlayAnimation(state,true);
                       

                    }
                    else
                    if (_characterPlayer._CharData._key is 10)
                    {
                        var state = _characterPlayer._isBlock
                           ? PlayerAnimationState.PlayerBlock
                           : PlayerAnimationState.PlayerDoubleJump;
                        _characterPlayer._Animation.PlayAnimation(state, true);
                      

                    }
                    else
                    {
                        var state = _characterPlayer._isBlock
                          ? PlayerAnimationState.PlayerBlock
                          : PlayerAnimationState.PlayerRun;
                        _characterPlayer._Animation.PlayAnimation(state, true);
                        

                    }
                }
                else if (y < y1)
                {
                    if (_characterPlayer._CharData._key is 5 or 10)
                    {
                        var state = _characterPlayer._isBlock
                         ? PlayerAnimationState.PlayerBlock
                         : PlayerAnimationState.PlayerFall;
                        _characterPlayer._Animation.PlayAnimation(state, true);
                    }
                    else
                    {
                        var state = _characterPlayer._isBlock
                         ? PlayerAnimationState.PlayerBlock
                         : PlayerAnimationState.PlayerRun;
                        _characterPlayer._Animation.PlayAnimation(state, true);
                    }
                     
                }
                else if (x != x1)
                {
                    var state = _characterPlayer._isBlock
                       ? PlayerAnimationState.PlayerBlock
                       : PlayerAnimationState.PlayerRun;
                    _characterPlayer._Animation.PlayAnimation(state, true);
                    
                }
                else
                {
                    if (_characterPlayer._CharData._key is 5 or 10)
                    {
                        var state = _characterPlayer._isBlock
                        ? PlayerAnimationState.PlayerBlock
                        : PlayerAnimationState.PlayerFall;
                        _characterPlayer._Animation.PlayAnimation(state, true);
                    }
                    else
                    {
                        var state = _characterPlayer._isBlock
                       ? PlayerAnimationState.PlayerBlock
                       : PlayerAnimationState.PlayerIdle;
                        _characterPlayer._Animation.PlayAnimation(state, true);                     
                    }
                        

                }


                if (moveTween != null && moveTween.IsActive()) moveTween.Kill();
                float distance = Vector2.Distance(transform.position, targetPosition);
                float duration = distance / moveSmoothSpeed + 0.01f;
                moveTween = rb.DOMove(targetPosition, duration).SetEase(Ease.Linear);
            }
        }
        /// <summary>
        /// Làm tròn một giá trị theo bước cụ thể.
        /// </summary>
        /// <param name="value">Giá trị đầu vào cần làm tròn.</param>
        /// <param name="step">Bước làm tròn (đơn vị chia lưới).</param>
        /// <returns>
        /// Giá trị đã được làm tròn đến bội số gần nhất của <paramref name="step"/>.
        /// </returns>
        /// <example>
        /// <code>
        /// RoundToStep(1.37f, 0.2f); // Kết quả: 1.4
        /// RoundToStep(2.14f, 0.5f); // Kết quả: 2.0
        /// </code>
        /// </example>
        private float RoundToStep(float value, float step)
        {
            return Mathf.Round(value / step) * step;
        }
    }
}
