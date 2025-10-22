using UnityEngine;
using UnityEngine.SceneManagement;

namespace HollowKnightLike.Core
{
    /// <summary>
    /// 游戏管理器 - TRAE调试标记: GameCore
    /// 负责游戏状态管理、场景切换、存档系统等核心功能
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("游戏设置")]
        [SerializeField] private string mainMenuScene = "MainMenu";
        [SerializeField] private string gameScene = "GameLevel1";
        [SerializeField] private bool debugMode = true;
        
        // 单例模式
        public static GameManager Instance { get; private set; }
        
        // 游戏状态
        public enum GameState
        {
            MainMenu,
            Playing,
            Paused,
            GameOver,
            Loading
        }
        
        [SerializeField] private GameState currentState = GameState.MainMenu;
        public GameState CurrentState => currentState;
        
        // 玩家数据
        [System.Serializable]
        public class PlayerData
        {
            public Vector3 playerPosition;
            public int health = 100;
            public int maxHealth = 100;
            public int experience = 0;
            public string currentScene = "GameLevel1";
        }
        
        [SerializeField] private PlayerData playerData = new PlayerData();
        public PlayerData GetPlayerData() => playerData;
        
        // TRAE调试标记: Singleton
        private void Awake()
        {
            // 单例模式实现
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeGame();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 初始化游戏 - TRAE调试标记: GameInit
        /// </summary>
        private void InitializeGame()
        {
            // 设置目标帧率
            Application.targetFrameRate = 60;
            
            // 加载玩家数据
            LoadPlayerData();
            
            Debug.Log("[TRAE-DEBUG] GameManager initialized");
        }
        
        private void Update()
        {
            HandleInput();
        }
        
        /// <summary>
        /// 处理全局输入 - TRAE调试标记: GlobalInput
        /// </summary>
        private void HandleInput()
        {
            // ESC键暂停/恢复游戏
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (currentState == GameState.Playing)
                {
                    PauseGame();
                }
                else if (currentState == GameState.Paused)
                {
                    ResumeGame();
                }
            }
            
            // F12键切换调试模式
            if (Input.GetKeyDown(KeyCode.F12))
            {
                debugMode = !debugMode;
                Debug.Log($"[TRAE-DEBUG] Debug mode: {debugMode}");
            }
            
            // F5键快速保存
            if (Input.GetKeyDown(KeyCode.F5))
            {
                SavePlayerData();
            }
            
            // F9键快速加载
            if (Input.GetKeyDown(KeyCode.F9))
            {
                LoadPlayerData();
            }
        }
        
        /// <summary>
        /// 开始新游戏 - TRAE调试标记: NewGame
        /// </summary>
        public void StartNewGame()
        {
            playerData = new PlayerData();
            ChangeState(GameState.Loading);
            LoadScene(gameScene);
        }
        
        /// <summary>
        /// 继续游戏
        /// </summary>
        public void ContinueGame()
        {
            LoadPlayerData();
            ChangeState(GameState.Loading);
            LoadScene(playerData.currentScene);
        }
        
        /// <summary>
        /// 暂停游戏 - TRAE调试标记: PauseSystem
        /// </summary>
        public void PauseGame()
        {
            if (currentState == GameState.Playing)
            {
                ChangeState(GameState.Paused);
                Time.timeScale = 0f;
                Debug.Log("[TRAE-DEBUG] Game paused");
            }
        }
        
        /// <summary>
        /// 恢复游戏
        /// </summary>
        public void ResumeGame()
        {
            if (currentState == GameState.Paused)
            {
                ChangeState(GameState.Playing);
                Time.timeScale = 1f;
                Debug.Log("[TRAE-DEBUG] Game resumed");
            }
        }
        
        /// <summary>
        /// 游戏结束
        /// </summary>
        public void GameOver()
        {
            ChangeState(GameState.GameOver);
            Time.timeScale = 0f;
            Debug.Log("[TRAE-DEBUG] Game Over");
        }
        
        /// <summary>
        /// 返回主菜单
        /// </summary>
        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            ChangeState(GameState.Loading);
            LoadScene(mainMenuScene);
        }
        
        /// <summary>
        /// 退出游戏
        /// </summary>
        public void QuitGame()
        {
            SavePlayerData();
            
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
        
        /// <summary>
        /// 改变游戏状态 - TRAE调试标记: StateChange
        /// </summary>
        private void ChangeState(GameState newState)
        {
            GameState previousState = currentState;
            currentState = newState;
            
            Debug.Log($"[TRAE-DEBUG] State changed: {previousState} -> {newState}");
            
            // 状态改变事件
            OnStateChanged?.Invoke(previousState, newState);
        }
        
        /// <summary>
        /// 加载场景 - TRAE调试标记: SceneLoading
        /// </summary>
        private void LoadScene(string sceneName)
        {
            StartCoroutine(LoadSceneAsync(sceneName));
        }
        
        private System.Collections.IEnumerator LoadSceneAsync(string sceneName)
        {
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            
            while (!asyncLoad.isDone)
            {
                Debug.Log($"[TRAE-DEBUG] Loading progress: {asyncLoad.progress * 100}%");
                yield return null;
            }
            
            // 场景加载完成后的处理
            OnSceneLoaded(sceneName);
        }
        
        /// <summary>
        /// 场景加载完成回调
        /// </summary>
        private void OnSceneLoaded(string sceneName)
        {
            if (sceneName == mainMenuScene)
            {
                ChangeState(GameState.MainMenu);
            }
            else
            {
                ChangeState(GameState.Playing);
                
                // 设置玩家位置
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null && playerData.playerPosition != Vector3.zero)
                {
                    player.transform.position = playerData.playerPosition;
                }
            }
            
            Debug.Log($"[TRAE-DEBUG] Scene loaded: {sceneName}");
        }
        
        /// <summary>
        /// 保存玩家数据 - TRAE调试标记: SaveSystem
        /// </summary>
        public void SavePlayerData()
        {
            try
            {
                // 获取当前玩家位置
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    playerData.playerPosition = player.transform.position;
                }
                
                playerData.currentScene = SceneManager.GetActiveScene().name;
                
                string jsonData = JsonUtility.ToJson(playerData, true);
                string filePath = Application.persistentDataPath + "/playerdata.json";
                System.IO.File.WriteAllText(filePath, jsonData);
                
                Debug.Log($"[TRAE-DEBUG] Player data saved to: {filePath}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[TRAE-ERROR] Failed to save player data: {e.Message}");
            }
        }
        
        /// <summary>
        /// 加载玩家数据 - TRAE调试标记: LoadSystem
        /// </summary>
        public void LoadPlayerData()
        {
            try
            {
                string filePath = Application.persistentDataPath + "/playerdata.json";
                
                if (System.IO.File.Exists(filePath))
                {
                    string jsonData = System.IO.File.ReadAllText(filePath);
                    playerData = JsonUtility.FromJson<PlayerData>(jsonData);
                    Debug.Log("[TRAE-DEBUG] Player data loaded successfully");
                }
                else
                {
                    Debug.Log("[TRAE-DEBUG] No save file found, using default data");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"[TRAE-ERROR] Failed to load player data: {e.Message}");
            }
        }
        
        /// <summary>
        /// 更新玩家数据
        /// </summary>
        public void UpdatePlayerData(int health, int experience)
        {
            playerData.health = health;
            playerData.experience = experience;
        }
        
        // 事件系统
        public System.Action<GameState, GameState> OnStateChanged;
        
        /// <summary>
        /// 获取调试信息
        /// </summary>
        public string GetDebugInfo()
        {
            return $"State: {currentState}\nScene: {SceneManager.GetActiveScene().name}\nHealth: {playerData.health}/{playerData.maxHealth}\nExp: {playerData.experience}";
        }
    }
}