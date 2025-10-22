using UnityEngine;
using UnityEngine.TestTools;
using NUnit.Framework;
using System.Collections;

/// <summary>
/// TRAE游戏测试套件 - 核心游戏功能测试
/// 包含角色控制、游戏状态、NPC对话等系统的单元测试
/// </summary>
public class GameTests
{
    // TRAE调试标记 - 测试系统
    private const string TRAE_DEBUG_TEST = "TRAE_DEBUG_TEST";
    
    private GameObject playerObject;
    private PlayerController playerController;
    private GameManager gameManager;
    
    /// <summary>
    /// 测试初始化
    /// </summary>
    [SetUp]
    public void Setup()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 初始化测试环境");
        
        // 创建测试用的玩家对象
        playerObject = new GameObject("TestPlayer");
        playerObject.AddComponent<Rigidbody2D>();
        playerObject.AddComponent<BoxCollider2D>();
        playerController = playerObject.AddComponent<PlayerController>();
        
        // 创建游戏管理器
        GameObject gameManagerObject = new GameObject("TestGameManager");
        gameManager = gameManagerObject.AddComponent<GameManager>();
    }
    
    /// <summary>
    /// 测试清理
    /// </summary>
    [TearDown]
    public void TearDown()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 清理测试环境");
        
        if (playerObject != null)
        {
            Object.DestroyImmediate(playerObject);
        }
        
        if (gameManager != null)
        {
            Object.DestroyImmediate(gameManager.gameObject);
        }
    }
    
    /// <summary>
    /// 测试玩家控制器初始化
    /// </summary>
    [Test]
    public void TestPlayerControllerInitialization()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 测试玩家控制器初始化");
        
        Assert.IsNotNull(playerController, "玩家控制器应该不为空");
        Assert.IsNotNull(playerController.GetComponent<Rigidbody2D>(), "玩家应该有Rigidbody2D组件");
        Assert.IsNotNull(playerController.GetComponent<BoxCollider2D>(), "玩家应该有BoxCollider2D组件");
        
        Debug.Log($"[{TRAE_DEBUG_TEST}] 玩家控制器初始化测试通过");
    }
    
    /// <summary>
    /// 测试玩家移动功能
    /// </summary>
    [UnityTest]
    public IEnumerator TestPlayerMovement()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 测试玩家移动功能");
        
        Vector3 initialPosition = playerObject.transform.position;
        
        // 模拟向右移动输入
        playerController.HandleMovement(1.0f);
        
        yield return new WaitForFixedUpdate();
        
        // 检查玩家是否向右移动
        Assert.Greater(playerObject.transform.position.x, initialPosition.x, "玩家应该向右移动");
        
        Debug.Log($"[{TRAE_DEBUG_TEST}] 玩家移动功能测试通过");
    }
    
    /// <summary>
    /// 测试游戏状态管理
    /// </summary>
    [Test]
    public void TestGameStateManagement()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 测试游戏状态管理");
        
        // 测试初始状态
        Assert.AreEqual(GameState.MainMenu, gameManager.CurrentState, "初始状态应该是主菜单");
        
        // 测试状态切换
        gameManager.ChangeState(GameState.Playing);
        Assert.AreEqual(GameState.Playing, gameManager.CurrentState, "状态应该切换到游戏中");
        
        gameManager.ChangeState(GameState.Paused);
        Assert.AreEqual(GameState.Paused, gameManager.CurrentState, "状态应该切换到暂停");
        
        Debug.Log($"[{TRAE_DEBUG_TEST}] 游戏状态管理测试通过");
    }
    
    /// <summary>
    /// 测试存档系统
    /// </summary>
    [Test]
    public void TestSaveSystem()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 测试存档系统");
        
        // 创建测试数据
        PlayerData testData = new PlayerData
        {
            position = new Vector3(10, 5, 0),
            health = 80,
            experience = 150,
            currentScene = "TestScene"
        };
        
        // 保存数据
        gameManager.SaveGame(testData);
        
        // 加载数据
        PlayerData loadedData = gameManager.LoadGame();
        
        // 验证数据
        Assert.IsNotNull(loadedData, "加载的数据不应该为空");
        Assert.AreEqual(testData.position, loadedData.position, "位置数据应该匹配");
        Assert.AreEqual(testData.health, loadedData.health, "生命值数据应该匹配");
        Assert.AreEqual(testData.experience, loadedData.experience, "经验值数据应该匹配");
        Assert.AreEqual(testData.currentScene, loadedData.currentScene, "场景数据应该匹配");
        
        Debug.Log($"[{TRAE_DEBUG_TEST}] 存档系统测试通过");
    }
    
    /// <summary>
    /// 测试NPC对话系统
    /// </summary>
    [Test]
    public void TestNPCDialogueSystem()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 测试NPC对话系统");
        
        // 创建NPC对话管理器
        GameObject npcManagerObject = new GameObject("TestNPCManager");
        NPCDialogueManager npcManager = npcManagerObject.AddComponent<NPCDialogueManager>();
        
        // 创建测试对话数据
        DialogueData testDialogue = new DialogueData();
        testDialogue.dialogueLines = new DialogueLine[]
        {
            new DialogueLine { speaker = "测试NPC", text = "你好，这是测试对话。", choices = new DialogueChoice[0] }
        };
        
        // 开始对话
        npcManager.StartDialogue(testDialogue);
        
        // 验证对话状态
        Assert.IsTrue(npcManager.IsDialogueActive, "对话应该处于活跃状态");
        
        // 结束对话
        npcManager.EndDialogue();
        Assert.IsFalse(npcManager.IsDialogueActive, "对话应该已结束");
        
        Object.DestroyImmediate(npcManagerObject);
        
        Debug.Log($"[{TRAE_DEBUG_TEST}] NPC对话系统测试通过");
    }
    
    /// <summary>
    /// 测试地图碰撞检测
    /// </summary>
    [Test]
    public void TestMapCollisionDetection()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 测试地图碰撞检测");
        
        // 创建地图管理器
        GameObject mapManagerObject = new GameObject("TestMapManager");
        MapManager mapManager = mapManagerObject.AddComponent<MapManager>();
        
        // 测试边界检查
        Vector3 validPosition = new Vector3(5, 5, 0);
        Vector3 invalidPosition = new Vector3(1000, 1000, 0);
        
        bool validResult = mapManager.IsWithinBounds(validPosition);
        bool invalidResult = mapManager.IsWithinBounds(invalidPosition);
        
        Assert.IsTrue(validResult, "有效位置应该在边界内");
        Assert.IsFalse(invalidResult, "无效位置应该在边界外");
        
        Object.DestroyImmediate(mapManagerObject);
        
        Debug.Log($"[{TRAE_DEBUG_TEST}] 地图碰撞检测测试通过");
    }
    
    /// <summary>
    /// 测试TRAE调试系统
    /// </summary>
    [Test]
    public void TestTRAEDebugSystem()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 测试TRAE调试系统");
        
        // 创建TRAE调试器
        GameObject debuggerObject = new GameObject("TestTRAEDebugger");
        TRAEDebugger debugger = debuggerObject.AddComponent<TRAEDebugger>();
        
        // 测试调试模式切换
        bool initialDebugMode = debugger.IsDebugMode;
        debugger.ToggleDebugMode();
        bool toggledDebugMode = debugger.IsDebugMode;
        
        Assert.AreNotEqual(initialDebugMode, toggledDebugMode, "调试模式应该被切换");
        
        // 测试性能监控
        debugger.UpdatePerformanceMetrics();
        Assert.Greater(debugger.CurrentFPS, 0, "FPS应该大于0");
        
        Object.DestroyImmediate(debuggerObject);
        
        Debug.Log($"[{TRAE_DEBUG_TEST}] TRAE调试系统测试通过");
    }
    
    /// <summary>
    /// 性能测试 - 大量对象创建和销毁
    /// </summary>
    [UnityTest]
    public IEnumerator TestPerformanceStress()
    {
        Debug.Log($"[{TRAE_DEBUG_TEST}] 开始性能压力测试");
        
        const int objectCount = 100;
        GameObject[] testObjects = new GameObject[objectCount];
        
        // 创建大量对象
        for (int i = 0; i < objectCount; i++)
        {
            testObjects[i] = new GameObject($"TestObject_{i}");
            testObjects[i].AddComponent<Rigidbody2D>();
            
            if (i % 10 == 0)
            {
                yield return null; // 每10个对象后让出一帧
            }
        }
        
        yield return new WaitForSeconds(0.1f);
        
        // 销毁所有对象
        for (int i = 0; i < objectCount; i++)
        {
            Object.DestroyImmediate(testObjects[i]);
            
            if (i % 10 == 0)
            {
                yield return null; // 每10个对象后让出一帧
            }
        }
        
        Debug.Log($"[{TRAE_DEBUG_TEST}] 性能压力测试完成");
    }
}