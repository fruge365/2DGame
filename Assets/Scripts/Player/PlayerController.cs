using UnityEngine;

namespace HollowKnightLike.Player
{
    /// <summary>
    /// 玩家角色控制器 - TRAE调试标记: PlayerMovement
    /// 实现角色的移动、跳跃、攻击等核心功能
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("移动设置")]
        [SerializeField] private float moveSpeed = 8f;
        [SerializeField] private float jumpForce = 16f;
        [SerializeField] private float coyoteTime = 0.2f;
        [SerializeField] private float jumpBufferTime = 0.2f;
        
        [Header("攻击设置")]
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float attackRange = 1.5f;
        [SerializeField] private float attackCooldown = 0.5f;
        [SerializeField] private LayerMask enemyLayers;
        
        [Header("地面检测")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundCheckRadius = 0.2f;
        [SerializeField] private LayerMask groundLayers;
        
        // 组件引用
        private Rigidbody2D rb;
        private Animator animator;
        private SpriteRenderer spriteRenderer;
        
        // 状态变量
        private bool isGrounded;
        private bool facingRight = true;
        private float coyoteTimeCounter;
        private float jumpBufferCounter;
        private float lastAttackTime;
        
        // 输入变量
        private float horizontalInput;
        private bool jumpInput;
        private bool attackInput;
        
        // TRAE调试标记: ComponentInit
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            
            // 确保地面检测点存在
            if (groundCheck == null)
            {
                groundCheck = transform;
                Debug.LogWarning("[TRAE-DEBUG] GroundCheck未设置，使用玩家Transform");
            }
        }
        
        private void Update()
        {
            HandleInput();
            CheckGrounded();
            HandleCoyoteTime();
            HandleJumpBuffer();
            HandleMovement();
            HandleJump();
            HandleAttack();
            UpdateAnimations();
        }
        
        /// <summary>
        /// 处理玩家输入 - TRAE调试标记: InputHandling
        /// </summary>
        private void HandleInput()
        {
            horizontalInput = Input.GetAxisRaw("Horizontal");
            jumpInput = Input.GetButtonDown("Jump");
            attackInput = Input.GetButtonDown("Fire1");
            
            // TRAE调试信息
            if (Input.GetKeyDown(KeyCode.F1))
            {
                Debug.Log($"[TRAE-DEBUG] Player State - Grounded: {isGrounded}, Speed: {rb.velocity}");
            }
        }
        
        /// <summary>
        /// 检测是否在地面上 - TRAE调试标记: GroundDetection
        /// </summary>
        private void CheckGrounded()
        {
            bool wasGrounded = isGrounded;
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayers);
            
            // 着地时重置跳跃相关计时器
            if (!wasGrounded && isGrounded)
            {
                coyoteTimeCounter = coyoteTime;
            }
        }
        
        /// <summary>
        /// 处理土狼时间（离开地面后短时间内仍可跳跃）
        /// </summary>
        private void HandleCoyoteTime()
        {
            if (isGrounded)
            {
                coyoteTimeCounter = coyoteTime;
            }
            else
            {
                coyoteTimeCounter -= Time.deltaTime;
            }
        }
        
        /// <summary>
        /// 处理跳跃缓冲（提前按跳跃键的容错机制）
        /// </summary>
        private void HandleJumpBuffer()
        {
            if (jumpInput)
            {
                jumpBufferCounter = jumpBufferTime;
            }
            else
            {
                jumpBufferCounter -= Time.deltaTime;
            }
        }
        
        /// <summary>
        /// 处理角色移动 - TRAE调试标记: Movement
        /// </summary>
        private void HandleMovement()
        {
            // 水平移动
            rb.velocity = new Vector2(horizontalInput * moveSpeed, rb.velocity.y);
            
            // 角色翻转
            if (horizontalInput > 0 && !facingRight)
            {
                Flip();
            }
            else if (horizontalInput < 0 && facingRight)
            {
                Flip();
            }
        }
        
        /// <summary>
        /// 处理跳跃逻辑 - TRAE调试标记: Jump
        /// </summary>
        private void HandleJump()
        {
            if (jumpBufferCounter > 0f && coyoteTimeCounter > 0f)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpBufferCounter = 0f;
                coyoteTimeCounter = 0f;
                
                Debug.Log("[TRAE-DEBUG] Player jumped");
            }
        }
        
        /// <summary>
        /// 处理攻击逻辑 - TRAE调试标记: Attack
        /// </summary>
        private void HandleAttack()
        {
            if (attackInput && Time.time >= lastAttackTime + attackCooldown)
            {
                PerformAttack();
                lastAttackTime = Time.time;
            }
        }
        
        /// <summary>
        /// 执行攻击
        /// </summary>
        private void PerformAttack()
        {
            Vector2 attackPoint = (Vector2)transform.position + (facingRight ? Vector2.right : Vector2.left) * attackRange;
            
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint, 0.5f, enemyLayers);
            
            foreach (Collider2D enemy in hitEnemies)
            {
                // 这里可以调用敌人的受伤方法
                Debug.Log($"[TRAE-DEBUG] Hit enemy: {enemy.name}");
            }
            
            // 触发攻击动画
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }
        }
        
        /// <summary>
        /// 角色翻转
        /// </summary>
        private void Flip()
        {
            facingRight = !facingRight;
            spriteRenderer.flipX = !facingRight;
        }
        
        /// <summary>
        /// 更新动画参数 - TRAE调试标记: Animation
        /// </summary>
        private void UpdateAnimations()
        {
            if (animator == null) return;
            
            animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
            animator.SetBool("IsGrounded", isGrounded);
            animator.SetFloat("yVelocity", rb.velocity.y);
        }
        
        /// <summary>
        /// 绘制调试信息
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            // 绘制地面检测范围
            if (groundCheck != null)
            {
                Gizmos.color = isGrounded ? Color.green : Color.red;
                Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
            }
            
            // 绘制攻击范围
            Gizmos.color = Color.yellow;
            Vector2 attackPoint = (Vector2)transform.position + (facingRight ? Vector2.right : Vector2.left) * attackRange;
            Gizmos.DrawWireSphere(attackPoint, 0.5f);
        }
    }
}