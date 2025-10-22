using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using TMPro;

namespace HollowKnightLike.NPC
{
    /// <summary>
    /// NPC对话管理器 - TRAE调试标记: DialogueSystem
    /// 负责NPC对话系统、剧情分支、对话UI管理
    /// </summary>
    public class NPCDialogueManager : MonoBehaviour
    {
        [Header("对话UI组件")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private TextMeshProUGUI dialogueText;
        [SerializeField] private TextMeshProUGUI npcNameText;
        [SerializeField] private Image npcPortrait;
        [SerializeField] private Button continueButton;
        [SerializeField] private GameObject choiceButtonPrefab;
        [SerializeField] private Transform choiceContainer;
        
        [Header("对话设置")]
        [SerializeField] private float typewriterSpeed = 0.05f;
        [SerializeField] private AudioClip dialogueSound;
        [SerializeField] private bool skipTypewriterOnClick = true;
        
        // 单例模式
        public static NPCDialogueManager Instance { get; private set; }
        
        // 对话状态
        private bool isDialogueActive = false;
        private bool isTyping = false;
        private Coroutine typewriterCoroutine;
        private DialogueData currentDialogue;
        private int currentDialogueIndex = 0;
        private NPC currentNPC;
        
        // 对话选择
        private List<Button> choiceButtons = new List<Button>();
        
        // TRAE调试标记: DialogueInit
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                InitializeDialogueSystem();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 初始化对话系统 - TRAE调试标记: DialogueInitialization
        /// </summary>
        private void InitializeDialogueSystem()
        {
            // 隐藏对话面板
            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);
            
            // 设置继续按钮事件
            if (continueButton != null)
                continueButton.onClick.AddListener(OnContinueButtonClicked);
            
            Debug.Log("[TRAE-DEBUG] NPCDialogueManager initialized");
        }
        
        private void Update()
        {
            HandleDialogueInput();
        }
        
        /// <summary>
        /// 处理对话输入 - TRAE调试标记: DialogueInput
        /// </summary>
        private void HandleDialogueInput()
        {
            if (!isDialogueActive) return;
            
            // 空格键或鼠标左键继续对话
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                if (isTyping && skipTypewriterOnClick)
                {
                    // 跳过打字机效果
                    SkipTypewriter();
                }
                else if (!isTyping)
                {
                    // 继续下一句对话
                    ContinueDialogue();
                }
            }
            
            // ESC键退出对话
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                EndDialogue();
            }
        }
        
        /// <summary>
        /// 开始对话 - TRAE调试标记: StartDialogue
        /// </summary>
        public void StartDialogue(NPC npc, DialogueData dialogue)
        {
            if (isDialogueActive) return;
            
            currentNPC = npc;
            currentDialogue = dialogue;
            currentDialogueIndex = 0;
            isDialogueActive = true;
            
            // 显示对话面板
            dialoguePanel.SetActive(true);
            
            // 设置NPC信息
            if (npcNameText != null)
                npcNameText.text = npc.npcName;
            
            if (npcPortrait != null && npc.portrait != null)
                npcPortrait.sprite = npc.portrait;
            
            // 暂停游戏
            Time.timeScale = 0f;
            
            // 显示第一句对话
            DisplayCurrentDialogue();
            
            Debug.Log($"[TRAE-DEBUG] Started dialogue with {npc.npcName}");
        }
        
        /// <summary>
        /// 显示当前对话内容 - TRAE调试标记: DisplayDialogue
        /// </summary>
        private void DisplayCurrentDialogue()
        {
            if (currentDialogue == null || currentDialogueIndex >= currentDialogue.dialogueLines.Count)
            {
                EndDialogue();
                return;
            }
            
            DialogueLine currentLine = currentDialogue.dialogueLines[currentDialogueIndex];
            
            // 清除选择按钮
            ClearChoiceButtons();
            
            // 检查是否有选择分支
            if (currentLine.choices != null && currentLine.choices.Count > 0)
            {
                // 显示选择对话
                DisplayChoiceDialogue(currentLine);
            }
            else
            {
                // 显示普通对话
                DisplayNormalDialogue(currentLine.text);
            }
        }
        
        /// <summary>
        /// 显示普通对话
        /// </summary>
        private void DisplayNormalDialogue(string text)
        {
            continueButton.gameObject.SetActive(true);
            choiceContainer.gameObject.SetActive(false);
            
            // 开始打字机效果
            if (typewriterCoroutine != null)
                StopCoroutine(typewriterCoroutine);
            
            typewriterCoroutine = StartCoroutine(TypewriterEffect(text));
        }
        
        /// <summary>
        /// 显示选择对话 - TRAE调试标记: ChoiceDialogue
        /// </summary>
        private void DisplayChoiceDialogue(DialogueLine dialogueLine)
        {
            continueButton.gameObject.SetActive(false);
            choiceContainer.gameObject.SetActive(true);
            
            // 先显示对话文本
            dialogueText.text = dialogueLine.text;
            
            // 创建选择按钮
            foreach (var choice in dialogueLine.choices)
            {
                GameObject choiceButton = Instantiate(choiceButtonPrefab, choiceContainer);
                Button button = choiceButton.GetComponent<Button>();
                TextMeshProUGUI buttonText = choiceButton.GetComponentInChildren<TextMeshProUGUI>();
                
                buttonText.text = choice.choiceText;
                
                // 添加点击事件
                button.onClick.AddListener(() => OnChoiceSelected(choice));
                
                choiceButtons.Add(button);
            }
        }
        
        /// <summary>
        /// 打字机效果协程
        /// </summary>
        private IEnumerator TypewriterEffect(string text)
        {
            isTyping = true;
            dialogueText.text = "";
            
            foreach (char letter in text.ToCharArray())
            {
                dialogueText.text += letter;
                
                // 播放对话音效
                if (dialogueSound != null)
                    AudioSource.PlayClipAtPoint(dialogueSound, Camera.main.transform.position, 0.1f);
                
                yield return new WaitForSecondsRealtime(typewriterSpeed);
            }
            
            isTyping = false;
        }
        
        /// <summary>
        /// 跳过打字机效果
        /// </summary>
        private void SkipTypewriter()
        {
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
                isTyping = false;
                
                // 显示完整文本
                DialogueLine currentLine = currentDialogue.dialogueLines[currentDialogueIndex];
                dialogueText.text = currentLine.text;
            }
        }
        
        /// <summary>
        /// 继续对话
        /// </summary>
        private void ContinueDialogue()
        {
            currentDialogueIndex++;
            DisplayCurrentDialogue();
        }
        
        /// <summary>
        /// 选择分支被选中 - TRAE调试标记: ChoiceSelection
        /// </summary>
        private void OnChoiceSelected(DialogueChoice choice)
        {
            Debug.Log($"[TRAE-DEBUG] Choice selected: {choice.choiceText}");
            
            // 执行选择后的动作
            if (choice.onChoiceSelected != null)
                choice.onChoiceSelected.Invoke();
            
            // 跳转到指定对话索引
            if (choice.nextDialogueIndex >= 0)
            {
                currentDialogueIndex = choice.nextDialogueIndex;
                DisplayCurrentDialogue();
            }
            else
            {
                // 结束对话
                EndDialogue();
            }
        }
        
        /// <summary>
        /// 继续按钮点击事件
        /// </summary>
        private void OnContinueButtonClicked()
        {
            if (isTyping)
                SkipTypewriter();
            else
                ContinueDialogue();
        }
        
        /// <summary>
        /// 结束对话 - TRAE调试标记: EndDialogue
        /// </summary>
        public void EndDialogue()
        {
            if (!isDialogueActive) return;
            
            isDialogueActive = false;
            
            // 停止打字机效果
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
                typewriterCoroutine = null;
            }
            
            // 清除选择按钮
            ClearChoiceButtons();
            
            // 隐藏对话面板
            dialoguePanel.SetActive(false);
            
            // 恢复游戏时间
            Time.timeScale = 1f;
            
            // 执行对话结束回调
            if (currentDialogue != null && currentDialogue.onDialogueEnd != null)
                currentDialogue.onDialogueEnd.Invoke();
            
            // 通知NPC对话结束
            if (currentNPC != null)
                currentNPC.OnDialogueEnd();
            
            currentNPC = null;
            currentDialogue = null;
            
            Debug.Log("[TRAE-DEBUG] Dialogue ended");
        }
        
        /// <summary>
        /// 清除选择按钮
        /// </summary>
        private void ClearChoiceButtons()
        {
            foreach (Button button in choiceButtons)
            {
                if (button != null)
                    Destroy(button.gameObject);
            }
            choiceButtons.Clear();
        }
        
        /// <summary>
        /// 检查是否正在对话
        /// </summary>
        public bool IsDialogueActive()
        {
            return isDialogueActive;
        }
        
        /// <summary>
        /// 设置打字机速度
        /// </summary>
        public void SetTypewriterSpeed(float speed)
        {
            typewriterSpeed = Mathf.Clamp(speed, 0.01f, 1f);
            Debug.Log($"[TRAE-DEBUG] Typewriter speed set to: {typewriterSpeed}");
        }
    }
    
    /// <summary>
    /// 对话数据结构
    /// </summary>
    [System.Serializable]
    public class DialogueData
    {
        public string dialogueID;
        public List<DialogueLine> dialogueLines = new List<DialogueLine>();
        public UnityEngine.Events.UnityEvent onDialogueEnd;
    }
    
    /// <summary>
    /// 对话行数据
    /// </summary>
    [System.Serializable]
    public class DialogueLine
    {
        [TextArea(3, 5)]
        public string text;
        public List<DialogueChoice> choices = new List<DialogueChoice>();
    }
    
    /// <summary>
    /// 对话选择数据
    /// </summary>
    [System.Serializable]
    public class DialogueChoice
    {
        public string choiceText;
        public int nextDialogueIndex = -1; // -1表示结束对话
        public UnityEngine.Events.UnityEvent onChoiceSelected;
    }
}