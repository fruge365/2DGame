using UnityEngine;

namespace HollowKnightLike.Camera
{
    /// <summary>
    /// 摄像机控制器 - TRAE调试标记: CameraSystem
    /// 负责摄像机跟随、平滑移动、边界限制
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("跟随设置")]
        [SerializeField] private Transform target;
        [SerializeField] private float smoothSpeed = 0.125f;
        [SerializeField] private Vector3 offset = new Vector3(0, 2, -10);
        
        [Header("边界限制")]
        [SerializeField] private bool useBounds = true;
        [SerializeField] private Vector2 minBounds = new Vector2(-10, -5);
        [SerializeField] private Vector2 maxBounds = new Vector2(10, 5);
        
        [Header("摄像机震动")]
        [SerializeField] private float shakeIntensity = 0.1f;
        [SerializeField] private float shakeDuration = 0.2f;
        
        // 摄像机组件
        private UnityEngine.Camera cam;
        
        // 震动相关
        private bool isShaking = false;
        private float shakeTimer = 0f;
        private Vector3 originalPosition;
        
        // TRAE调试标记: CameraInit
        private void Start()
        {
            InitializeCamera();
        }
        
        /// <summary>
        /// 初始化摄像机 - TRAE调试标记: CameraInitialization
        /// </summary>
        private void InitializeCamera()
        {
            cam = GetComponent<UnityEngine.Camera>();
            
            // 自动查找玩家目标
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
            }
            
            Debug.Log("[TRAE-DEBUG] CameraController initialized");
        }
        
        private void LateUpdate()
        {
            FollowTarget();
            HandleCameraShake();
        }
        
        /// <summary>
        /// 跟随目标 - TRAE调试标记: CameraFollow
        /// </summary>
        private void FollowTarget()
        {
            if (target == null) return;
            
            // 计算目标位置
            Vector3 desiredPosition = target.position + offset;
            
            // 应用边界限制
            if (useBounds)
            {
                desiredPosition.x = Mathf.Clamp(desiredPosition.x, minBounds.x, maxBounds.x);
                desiredPosition.y = Mathf.Clamp(desiredPosition.y, minBounds.y, maxBounds.y);
            }
            
            // 平滑移动
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = smoothedPosition;
        }
        
        /// <summary>
        /// 处理摄像机震动 - TRAE调试标记: CameraShake
        /// </summary>
        private void HandleCameraShake()
        {
            if (!isShaking) return;
            
            shakeTimer -= Time.deltaTime;
            
            if (shakeTimer <= 0f)
            {
                // 震动结束
                isShaking = false;
                transform.position = originalPosition;
            }
            else
            {
                // 应用震动效果
                Vector3 shakeOffset = Random.insideUnitSphere * shakeIntensity;
                shakeOffset.z = 0; // 保持Z轴不变
                transform.position = originalPosition + shakeOffset;
            }
        }
        
        /// <summary>
        /// 开始摄像机震动
        /// </summary>
        public void StartShake(float intensity = -1f, float duration = -1f)
        {
            if (intensity > 0) shakeIntensity = intensity;
            if (duration > 0) shakeDuration = duration;
            
            originalPosition = transform.position;
            shakeTimer = shakeDuration;
            isShaking = true;
            
            Debug.Log($"[TRAE-DEBUG] Camera shake started: intensity={shakeIntensity}, duration={shakeDuration}");
        }
        
        /// <summary>
        /// 停止摄像机震动
        /// </summary>
        public void StopShake()
        {
            isShaking = false;
            shakeTimer = 0f;
            
            Debug.Log("[TRAE-DEBUG] Camera shake stopped");
        }
        
        /// <summary>
        /// 设置跟随目标
        /// </summary>
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            Debug.Log($"[TRAE-DEBUG] Camera target set to: {(newTarget != null ? newTarget.name : "null")}");
        }
        
        /// <summary>
        /// 设置摄像机边界
        /// </summary>
        public void SetBounds(Vector2 min, Vector2 max)
        {
            minBounds = min;
            maxBounds = max;
            useBounds = true;
            
            Debug.Log($"[TRAE-DEBUG] Camera bounds set: min={min}, max={max}");
        }
        
        /// <summary>
        /// 禁用边界限制
        /// </summary>
        public void DisableBounds()
        {
            useBounds = false;
            Debug.Log("[TRAE-DEBUG] Camera bounds disabled");
        }
        
        /// <summary>
        /// 绘制调试信息
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            if (!useBounds) return;
            
            // 绘制摄像机边界
            Gizmos.color = Color.yellow;
            Vector3 center = new Vector3((minBounds.x + maxBounds.x) / 2, (minBounds.y + maxBounds.y) / 2, 0);
            Vector3 size = new Vector3(maxBounds.x - minBounds.x, maxBounds.y - minBounds.y, 1);
            Gizmos.DrawWireCube(center, size);
        }
    }
}