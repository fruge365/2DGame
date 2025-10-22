using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

namespace HollowKnightLike.UI
{
    /// <summary>
    /// UI管理器 - TRAE调试标记: UISystem
    /// 负责游戏UI系统、菜单管理、HUD显示
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("主菜单UI")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;
        
        [Header("游戏HUD")]
        [SerializeField] private GameObject gameHUD;
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI healthText;
        [SerializeField] private TextMeshProUGUI experienceText;
        [SerializeField] private Image staminaBar;
        
        [Header("暂停菜单")]
        [SerializeField] private GameObject pauseMenuPanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button pauseSettingsButton;
        
        [Header("设置菜单")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Button backButton;
        
        [Header("加载界面")]
        [SerializeField] private GameObject loadingPanel;
        [SerializeField] private Slider loadingProgressBar;
        [SerializeField] private TextMeshProUGUI loadingText;
        
        [Header("游戏结束界面")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button gameOverMainMenuButton;
        
        // 单例模式
        public static UIManager Instance { get; private set; }
        
        // UI状态
        private bool isPaused = false;
        private bool isInMainMenu = true;
        
        // 玩家数据引用
        private Player.PlayerController playerController;
        
        // TRAE调试标记: UIInit
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeUI();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 初始化UI系统 - TRAE调试标记: UIInitialization
        /// </summary>
        private void InitializeUI()
        {
            // 设置按钮事件
            SetupButtonEvents();
            
            // 初始化UI状态
            ShowMainMenu();
            
            // 加载设置
            LoadSettings();
            
            Debug.Log("[TRAE-DEBUG] UIManager initialized");
        }
        
        /// <summary>
        /// 设置按钮事件
        /// </summary>
        private void SetupButtonEvents()
        {
            // 主菜单按钮
            if (newGameButton != null)
                newGameButton.onClick.AddListener(OnNewGameClicked);
            
            if (continueButton != null)
                continueButton.onClick.AddListener(OnContinueClicked);
            
            if (settingsButton != null)
                settingsButton.onClick.AddListener(OnSettingsClicked);
            
            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);
            
            // 暂停菜单按钮
            if (resumeButton != null)
                resumeButton.onClick.AddListener(OnResumeClicked);
            
            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);
            
            if (pauseSettingsButton != null)
                pauseSettingsButton.onClick.AddListener(OnSettingsClicked);
            
            // 设置菜单
            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);
            
            // 游戏结束菜单
            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);
            
            if (gameOverMainMenuButton != null)
                gameOverMainMenuButton.onClick.AddListener(OnMainMenuClicked);
            
            // 设置滑块事件
            if (masterVolumeSlider != null)
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            
            if (sfxVolumeSlider != null)
                sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            
            if (musicVolumeSlider != null)
                musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            
            if (fullscreenToggle != null)
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggled);
        }
        
        private void Start()
        {
            // 查找玩家控制器
            FindPlayerController();
        }
        
        private void Update()
        {
            HandleUIInput();
            UpdateHUD();
        }
        
        /// <summary>
        /// 处理UI输入 - TRAE调试标记: UIInput
        /// </summary>
        private void HandleUIInput()
        {
            // ESC键暂停/恢复游戏
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (!isInMainMenu)
                {
                    if (isPaused)
                        ResumeGame();
                    else
                        PauseGame();
                }
            }
            
            // F11切换全屏
            if (Input.GetKeyDown(KeyCode.F11))
            {
                ToggleFullscreen();
            }
        }
        
        /// <summary>
        /// 更新HUD显示 - TRAE调试标记: HUDUpdate
        /// </summary>
        private void UpdateHUD()
        {
            if (isInMainMenu || playerController == null) return;
            
            // 更新生命值
            if (healthBar != null)
            {
                healthBar.value = (float)playerController.currentHealth / playerController.maxHealth;
            }
            
            if (healthText != null)
            {
                healthText.text = $"{playerController.currentHealth}/{playerController.maxHealth}";
            }
            
            // 更新经验值
            if (experienceText != null)
            {
                experienceText.text = $"EXP: {playerController.experience}";
            }
            
            // 更新体力值
            if (staminaBar != null)
            {
                staminaBar.fillAmount = playerController.currentStamina / playerController.maxStamina;
            }
        }
        
        /// <summary>
        /// 查找玩家控制器
        /// </summary>
        private void FindPlayerController()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerController = player.GetComponent<Player.PlayerController>();
            }
        }
        
        /// <summary>
        /// 显示主菜单 - TRAE调试标记: ShowMainMenu
        /// </summary>
        public void ShowMainMenu()
        {
            isInMainMenu = true;
            
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(true);
            
            if (gameHUD != null)
                gameHUD.SetActive(false);
            
            if (pauseMenuPanel != null)
                pauseMenuPanel.SetActive(false);
            
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
            
            // 检查是否有存档
            UpdateContinueButton();
            
            Debug.Log("[TRAE-DEBUG] Main menu displayed");
        }
        
        /// <summary>
        /// 显示游戏HUD
        /// </summary>
        public void ShowGameHUD()
        {
            isInMainMenu = false;
            
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(false);
            
            if (gameHUD != null)
                gameHUD.SetActive(true);
            
            if (pauseMenuPanel != null)
                pauseMenuPanel.SetActive(false);
            
            // 查找玩家控制器
            FindPlayerController();
            
            Debug.Log("[TRAE-DEBUG] Game HUD displayed");
        }
        
        /// <summary>
        /// 暂停游戏 - TRAE调试标记: PauseGame
        /// </summary>
        public void PauseGame()
        {
            if (isPaused || isInMainMenu) return;
            
            isPaused = true;
            Time.timeScale = 0f;
            
            if (pauseMenuPanel != null)
                pauseMenuPanel.SetActive(true);
            
            Debug.Log("[TRAE-DEBUG] Game paused");
        }
        
        /// <summary>
        /// 恢复游戏 - TRAE调试标记: ResumeGame
        /// </summary>
        public void ResumeGame()
        {
            if (!isPaused) return;
            
            isPaused = false;
            Time.timeScale = 1f;
            
            if (pauseMenuPanel != null)
                pauseMenuPanel.SetActive(false);
            
            Debug.Log("[TRAE-DEBUG] Game resumed");
        }
        
        /// <summary>
        /// 显示加载界面 - TRAE调试标记: ShowLoading
        /// </summary>
        public void ShowLoadingScreen(string loadingMessage = "加载中...")
        {
            if (loadingPanel != null)
            {
                loadingPanel.SetActive(true);
                
                if (loadingText != null)
                    loadingText.text = loadingMessage;
                
                if (loadingProgressBar != null)
                    loadingProgressBar.value = 0f;
            }
            
            Debug.Log("[TRAE-DEBUG] Loading screen displayed");
        }
        
        /// <summary>
        /// 隐藏加载界面
        /// </summary>
        public void HideLoadingScreen()
        {
            if (loadingPanel != null)
                loadingPanel.SetActive(false);
            
            Debug.Log("[TRAE-DEBUG] Loading screen hidden");
        }
        
        /// <summary>
        /// 更新加载进度
        /// </summary>
        public void UpdateLoadingProgress(float progress, string message = "")
        {
            if (loadingProgressBar != null)
                loadingProgressBar.value = progress;
            
            if (!string.IsNullOrEmpty(message) && loadingText != null)
                loadingText.text = message;
        }
        
        /// <summary>
        /// 显示游戏结束界面 - TRAE调试标记: ShowGameOver
        /// </summary>
        public void ShowGameOverScreen()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);
            
            Time.timeScale = 0f;
            
            Debug.Log("[TRAE-DEBUG] Game over screen displayed");
        }
        
        // 按钮事件处理
        private void OnNewGameClicked()
        {
            Debug.Log("[TRAE-DEBUG] New game button clicked");
            StartCoroutine(LoadGameScene("GameScene"));
        }
        
        private void OnContinueClicked()
        {
            Debug.Log("[TRAE-DEBUG] Continue button clicked");
            
            var gameManager = Core.GameManager.Instance;
            if (gameManager != null && gameManager.HasSaveData())
            {
                gameManager.LoadGame();
                StartCoroutine(LoadGameScene(gameManager.GetPlayerData().currentScene));
            }
        }
        
        private void OnSettingsClicked()
        {
            Debug.Log("[TRAE-DEBUG] Settings button clicked");
            
            if (settingsPanel != null)
                settingsPanel.SetActive(true);
            
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(false);
            
            if (pauseMenuPanel != null)
                pauseMenuPanel.SetActive(false);
        }
        
        private void OnQuitClicked()
        {
            Debug.Log("[TRAE-DEBUG] Quit button clicked");
            
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        
        private void OnResumeClicked()
        {
            ResumeGame();
        }
        
        private void OnMainMenuClicked()
        {
            Debug.Log("[TRAE-DEBUG] Main menu button clicked");
            
            Time.timeScale = 1f;
            isPaused = false;
            
            SceneManager.LoadScene("MainMenu");
        }
        
        private void OnBackClicked()
        {
            if (settingsPanel != null)
                settingsPanel.SetActive(false);
            
            if (isInMainMenu)
            {
                if (mainMenuPanel != null)
                    mainMenuPanel.SetActive(true);
            }
            else
            {
                if (pauseMenuPanel != null)
                    pauseMenuPanel.SetActive(true);
            }
        }
        
        private void OnRestartClicked()
        {
            Debug.Log("[TRAE-DEBUG] Restart button clicked");
            
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        
        // 设置事件处理
        private void OnMasterVolumeChanged(float value)
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("MasterVolume", value);
        }
        
        private void OnSFXVolumeChanged(float value)
        {
            // 这里可以设置SFX音量
            PlayerPrefs.SetFloat("SFXVolume", value);
        }
        
        private void OnMusicVolumeChanged(float value)
        {
            // 这里可以设置音乐音量
            PlayerPrefs.SetFloat("MusicVolume", value);
        }
        
        private void OnFullscreenToggled(bool isFullscreen)
        {
            Screen.fullScreen = isFullscreen;
            PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
        }
        
        /// <summary>
        /// 切换全屏模式
        /// </summary>
        private void ToggleFullscreen()
        {
            Screen.fullScreen = !Screen.fullScreen;
            
            if (fullscreenToggle != null)
                fullscreenToggle.isOn = Screen.fullScreen;
            
            PlayerPrefs.SetInt("Fullscreen", Screen.fullScreen ? 1 : 0);
        }
        
        /// <summary>
        /// 更新继续按钮状态
        /// </summary>
        private void UpdateContinueButton()
        {
            if (continueButton != null)
            {
                var gameManager = Core.GameManager.Instance;
                continueButton.interactable = gameManager != null && gameManager.HasSaveData();
            }
        }
        
        /// <summary>
        /// 加载游戏场景
        /// </summary>
        private IEnumerator LoadGameScene(string sceneName)
        {
            ShowLoadingScreen("加载游戏中...");
            
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            asyncLoad.allowSceneActivation = false;
            
            while (!asyncLoad.isDone)
            {
                float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
                UpdateLoadingProgress(progress);
                
                if (asyncLoad.progress >= 0.9f)
                {
                    UpdateLoadingProgress(1f, "按任意键继续...");
                    
                    if (Input.anyKeyDown)
                    {
                        asyncLoad.allowSceneActivation = true;
                    }
                }
                
                yield return null;
            }
            
            HideLoadingScreen();
            ShowGameHUD();
        }
        
        /// <summary>
        /// 加载设置
        /// </summary>
        private void LoadSettings()
        {
            // 加载音量设置
            if (masterVolumeSlider != null)
            {
                float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
                masterVolumeSlider.value = masterVolume;
                AudioListener.volume = masterVolume;
            }
            
            if (sfxVolumeSlider != null)
            {
                sfxVolumeSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
            }
            
            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.value = PlayerPrefs.GetFloat("MusicVolume", 1f);
            }
            
            // 加载全屏设置
            if (fullscreenToggle != null)
            {
                bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
                fullscreenToggle.isOn = isFullscreen;
                Screen.fullScreen = isFullscreen;
            }
            
            Debug.Log("[TRAE-DEBUG] Settings loaded");
        }
        
        /// <summary>
        /// 获取UI状态信息
        /// </summary>
        public string GetUIInfo()
        {
            return $"In Main Menu: {isInMainMenu}\nIs Paused: {isPaused}\nTime Scale: {Time.timeScale}";
        }
    }
}