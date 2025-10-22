using UnityEngine;
using System.Collections.Generic;

namespace HollowKnightLike.NPC
{
    /// <summary>
    /// NPC基础类 - TRAE调试标记: NPCBase
    /// 负责NPC基本行为、对话触发、交互逻辑
    /// </summary>
    public class NPC : MonoBehaviour
    {
        [Header("NPC基本信息")]
        public string npcName = "NPC";
        public Sprite portrait;
        [TextArea(2, 4)]
        public string description = "一个神秘的NPC";
        
        [Header("对话设置")]
        [SerializeField] private List<DialogueData> dialogues = new List<DialogueData>();
        [SerializeField] private int currentDialogueIndex = 0;
        [SerializeField] private bool canRepeatDialogue = true;
        [SerializeField] private float interactionRange = 2f;
        
        [Header("交互提示")]
        [SerializeField] private GameObject interactionPrompt;
        [SerializeField] private KeyCode interactionKey = KeyCode.E;
        
        [Header("NPC状态")]
        [SerializeField] private NPCState currentState = NPCState.Idle;
        [SerializeField] private bool isInteractable = true;
        
        // 组件引用
        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private Collider2D npcCollider;
        
        // 玩家检测
        private GameObject player;
        private bool playerInRange = false;
        
        // NPC状态枚举
        public enum NPCState
        {
            Idle,
            Talking,
            Moving,
            Disabled
        }
        
        // TRAE调试标记: NPCInit
        private void Awake()
        {
            InitializeNPC();
        }
        
        /// <summary>
        /// 初始化NPC - TRAE调试标记: NPCInitialization
        /// </summary>
        private void InitializeNPC()
        {
            // 获取组件引用
            animator = GetComponent<Animator>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            npcCollider = GetComponent<Collider2D>();
            
            // 查找玩家对象
            player = GameObject.FindGameObjectWithTag("Player");
            
            // 隐藏交互提示
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
            
            // 设置默认对话
            if (dialogues.Count == 0)
            {
                CreateDefaultDialogue();
            }
            
            Debug.Log($"[TRAE-DEBUG] NPC {npcName} initialized");
        }
        
        private void Update()
        {
            CheckPlayerDistance();
            HandleInteraction();
            UpdateNPCBehavior();
        }
        
        /// <summary>
        /// 检查玩家距离 - TRAE调试标记: PlayerDetection
        /// </summary>
        private void CheckPlayerDistance()
        {
            if (player == null || !isInteractable) return;
            
            float distance = Vector2.Distance(transform.position, player.transform.position);
            bool wasInRange = playerInRange;
            playerInRange = distance <= interactionRange;
            
            // 玩家进入交互范围
            if (playerInRange && !wasInRange)
            {
                OnPlayerEnterRange();
            }
            // 玩家离开交互范围
            else if (!playerInRange && wasInRange)
            {
                OnPlayerExitRange();
            }
        }
        
        /// <summary>
        /// 处理交互输入 - TRAE调试标记: InteractionInput
        /// </summary>
        private void HandleInteraction()
        {
            if (!playerInRange || !isInteractable || currentState == NPCState.Talking) return;
            
            if (Input.GetKeyDown(interactionKey))
            {
                StartInteraction();
            }
        }
        
        /// <summary>
        /// 更新NPC行为
        /// </summary>
        private void UpdateNPCBehavior()
        {
            switch (currentState)
            {
                case NPCState.Idle:
                    UpdateIdleBehavior();
                    break;
                case NPCState.Talking:
                    UpdateTalkingBehavior();
                    break;
                case NPCState.Moving:
                    UpdateMovingBehavior();
                    break;
            }
        }
        
        /// <summary>
        /// 更新空闲行为
        /// </summary>
        private void UpdateIdleBehavior()
        {
            if (animator != null)
                animator.SetBool("isIdle", true);
        }
        
        /// <summary>
        /// 更新对话行为
        /// </summary>
        private void UpdateTalkingBehavior()
        {
            if (animator != null)
                animator.SetBool("isTalking", true);
            
            // 面向玩家
            if (player != null)
            {
                FacePlayer();
            }
        }
        
        /// <summary>
        /// 更新移动行为
        /// </summary>
        private void UpdateMovingBehavior()
        {
            if (animator != null)
                animator.SetBool("isMoving", true);
        }
        
        /// <summary>
        /// 玩家进入范围事件
        /// </summary>
        private void OnPlayerEnterRange()
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(true);
            
            // 面向玩家
            FacePlayer();
            
            Debug.Log($"[TRAE-DEBUG] Player entered {npcName}'s interaction range");
        }
        
        /// <summary>
        /// 玩家离开范围事件
        /// </summary>
        private void OnPlayerExitRange()
        {
            if (interactionPrompt != null)
                interactionPrompt.SetActive(false);
            
            Debug.Log($"[TRAE-DEBUG] Player exited {npcName}'s interaction range");
        }
        
        /// <summary>
        /// 开始交互 - TRAE调试标记: StartInteraction
        /// </summary>
        public void StartInteraction()
        {
            if (!isInteractable || currentState == NPCState.Talking) return;
            
            // 获取当前对话
            DialogueData dialogue = GetCurrentDialogue();
            if (dialogue == null) return;
            
            // 设置状态为对话中
            SetState(NPCState.Talking);
            
            // 开始对话
            NPCDialogueManager.Instance.StartDialogue(this, dialogue);
            
            Debug.Log($"[TRAE-DEBUG] Started interaction with {npcName}");
        }
        
        /// <summary>
        /// 获取当前对话数据
        /// </summary>
        private DialogueData GetCurrentDialogue()
        {
            if (dialogues.Count == 0) return null;
            
            // 如果可以重复对话，返回当前索引的对话
            if (canRepeatDialogue)
            {
                return dialogues[Mathf.Clamp(currentDialogueIndex, 0, dialogues.Count - 1)];
            }
            
            // 如果不能重复，检查是否还有未完成的对话
            if (currentDialogueIndex < dialogues.Count)
            {
                return dialogues[currentDialogueIndex];
            }
            
            return null;
        }
        
        /// <summary>
        /// 对话结束回调 - TRAE调试标记: DialogueEnd
        /// </summary>
        public void OnDialogueEnd()
        {
            SetState(NPCState.Idle);
            
            // 如果不能重复对话，推进对话索引
            if (!canRepeatDialogue && currentDialogueIndex < dialogues.Count - 1)
            {
                currentDialogueIndex++;
            }
            
            Debug.Log($"[TRAE-DEBUG] Dialogue ended with {npcName}");
        }
        
        /// <summary>
        /// 设置NPC状态
        /// </summary>
        public void SetState(NPCState newState)
        {
            if (currentState == newState) return;
            
            NPCState previousState = currentState;
            currentState = newState;
            
            // 重置动画参数
            if (animator != null)
            {
                animator.SetBool("isIdle", false);
                animator.SetBool("isTalking", false);
                animator.SetBool("isMoving", false);
            }
            
            Debug.Log($"[TRAE-DEBUG] {npcName} state changed from {previousState} to {newState}");
        }
        
        /// <summary>
        /// 面向玩家
        /// </summary>
        private void FacePlayer()
        {
            if (player == null || spriteRenderer == null) return;
            
            Vector2 direction = player.transform.position - transform.position;
            spriteRenderer.flipX = direction.x < 0;
        }
        
        /// <summary>
        /// 添加对话数据
        /// </summary>
        public void AddDialogue(DialogueData dialogue)
        {
            if (dialogue != null)
            {
                dialogues.Add(dialogue);
                Debug.Log($"[TRAE-DEBUG] Added dialogue to {npcName}");
            }
        }
        
        /// <summary>
        /// 移除对话数据
        /// </summary>
        public void RemoveDialogue(int index)
        {
            if (index >= 0 && index < dialogues.Count)
            {
                dialogues.RemoveAt(index);
                Debug.Log($"[TRAE-DEBUG] Removed dialogue from {npcName}");
            }
        }
        
        /// <summary>
        /// 设置交互状态
        /// </summary>
        public void SetInteractable(bool interactable)
        {
            isInteractable = interactable;
            
            if (!interactable)
            {
                if (interactionPrompt != null)
                    interactionPrompt.SetActive(false);
                
                SetState(NPCState.Disabled);
            }
            else
            {
                SetState(NPCState.Idle);
            }
            
            Debug.Log($"[TRAE-DEBUG] {npcName} interactable set to: {interactable}");
        }
        
        /// <summary>
        /// 创建默认对话
        /// </summary>
        private void CreateDefaultDialogue()
        {
            DialogueData defaultDialogue = new DialogueData
            {
                dialogueID = "default",
                dialogueLines = new List<DialogueLine>
                {
                    new DialogueLine
                    {
                        text = $"你好，我是{npcName}。{description}"
                    }
                }
            };
            
            dialogues.Add(defaultDialogue);
        }
        
        /// <summary>
        /// 获取NPC信息
        /// </summary>
        public string GetNPCInfo()
        {
            return $"Name: {npcName}\nState: {currentState}\nDialogues: {dialogues.Count}\nInteractable: {isInteractable}";
        }
        
        /// <summary>
        /// 绘制调试信息
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            // 绘制交互范围
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
            
            // 绘制状态信息
            Gizmos.color = currentState == NPCState.Talking ? Color.red : Color.blue;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 2, Vector3.one * 0.5f);
        }
        
        // 触发器事件（备用交互方式）
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                OnPlayerEnterRange();
            }
        }
        
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                OnPlayerExitRange();
            }
        }
    }
}