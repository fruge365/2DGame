using UnityEngine;
using UnityEngine.TestTools;
using NUnit.Framework;
using System.Collections;
using UnityEngine.SceneManagement;

/// <summary>
/// TRAE集成测试套件 - 完整游戏流程测试
/// 测试各个系统之间的集成和交互
/// </summary>
public class IntegrationTests
{
    // TRAE调试标记 - 集成测试
    private const string TRAE_DEBUG_INTEGRATION = "TRAE_DEBUG_INTEGRATION";
    
    /// <summary>
    /// 测试完整游戏启动流程
    /// </summary>
    [UnityTest]
    public IEnumerator TestCompleteGameStartupFlow()
    {
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 开始测试完整游戏启动流程");
        
        // 1. 测试游戏管理器初始化
        GameObject gameManagerObj = new GameObject("GameManager");
        GameManager gameManager = gameManagerObj.AddComponent<GameManager>();
        
        yield return null; // 等待一帧让组件初始化
        
        Assert.IsNotNull(gameManager, "游戏管理器应该成功创建");
        Assert.AreEqual(GameState.MainMenu, gameManager.CurrentState, "初始状态应该是主菜单");
        
        // 2. 测试UI管理器初始化
        GameObject uiManagerObj = new GameObject("UIManager");
        UIManager uiManager = uiManagerObj.AddComponent<UIManager>();
        
        yield return null;
        
        Assert.IsNotNull(uiManager, "UI管理器应该成功创建");
        
        // 3. 测试TRAE调试器初始化
        GameObject debuggerObj = new GameObject("TRAEDebugger");
        TRAEDebugger debugger = debuggerObj.AddComponent<TRAEDebugger>();
        
        yield return null;
        
        Assert.IsNotNull(debugger, "TRAE调试器应该成功创建");
        
        // 清理
        Object.DestroyImmediate(gameManagerObj);
        Object.DestroyImmediate(uiManagerObj);
        Object.DestroyImmediate(debuggerObj);
        
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 游戏启动流程测试完成");
    }
    
    /// <summary>
    /// 测试玩家与NPC交互流程
    /// </summary>
    [UnityTest]
    public IEnumerator TestPlayerNPCInteractionFlow()
    {
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 开始测试玩家与NPC交互流程");
        
        // 创建玩家
        GameObject playerObj = new GameObject("Player");
        playerObj.AddComponent<Rigidbody2D>();
        playerObj.AddComponent<BoxCollider2D>();
        PlayerController player = playerObj.AddComponent<PlayerController>();
        
        // 创建NPC
        GameObject npcObj = new GameObject("NPC");
        npcObj.AddComponent<BoxCollider2D>().isTrigger = true;
        NPC npc = npcObj.AddComponent<NPC>();
        
        // 创建NPC对话管理器
        GameObject dialogueManagerObj = new GameObject("NPCDialogueManager");
        NPCDialogueManager dialogueManager = dialogueManagerObj.AddComponent<NPCDialogueManager>();
        
        yield return null;
        
        // 设置NPC对话数据
        DialogueData testDialogue = new DialogueData();
        testDialogue.dialogueLines = new DialogueLine[]
        {
            new DialogueLine { speaker = "测试NPC", text = "你好，勇敢的冒险者！", choices = new DialogueChoice[0] }
        };
        npc.dialogueData = testDialogue;
        
        // 模拟玩家接近NPC
        playerObj.transform.position = Vector3.zero;
        npcObj.transform.position = Vector3.right * 1.5f; // 在交互范围内
        
        yield return new WaitForFixedUpdate();
        
        // 测试交互检测
        bool canInteract = npc.CanInteract(playerObj.transform);
        Assert.IsTrue(canInteract, "玩家应该能够与NPC交互");
        
        // 测试开始对话
        npc.StartInteraction();
        yield return null;
        
        // 清理
        Object.DestroyImmediate(playerObj);
        Object.DestroyImmediate(npcObj);
        Object.DestroyImmediate(dialogueManagerObj);
        
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 玩家与NPC交互流程测试完成");
    }
    
    /// <summary>
    /// 测试游戏状态切换流程
    /// </summary>
    [UnityTest]
    public IEnumerator TestGameStateTransitionFlow()
    {
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 开始测试游戏状态切换流程");
        
        GameObject gameManagerObj = new GameObject("GameManager");
        GameManager gameManager = gameManagerObj.AddComponent<GameManager>();
        
        yield return null;
        
        // 测试从主菜单到游戏中
        Assert.AreEqual(GameState.MainMenu, gameManager.CurrentState);
        
        gameManager.StartNewGame();
        yield return null;
        Assert.AreEqual(GameState.Playing, gameManager.CurrentState, "应该切换到游戏中状态");
        
        // 测试暂停游戏
        gameManager.PauseGame();
        yield return null;
        Assert.AreEqual(GameState.Paused, gameManager.CurrentState, "应该切换到暂停状态");
        
        // 测试恢复游戏
        gameManager.ResumeGame();
        yield return null;
        Assert.AreEqual(GameState.Playing, gameManager.CurrentState, "应该恢复到游戏中状态");
        
        // 测试游戏结束
        gameManager.GameOver();
        yield return null;
        Assert.AreEqual(GameState.GameOver, gameManager.CurrentState, "应该切换到游戏结束状态");
        
        Object.DestroyImmediate(gameManagerObj);
        
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 游戏状态切换流程测试完成");
    }
    
    /// <summary>
    /// 测试存档加载流程
    /// </summary>
    [UnityTest]
    public IEnumerator TestSaveLoadFlow()
    {
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 开始测试存档加载流程");
        
        GameObject gameManagerObj = new GameObject("GameManager");
        GameManager gameManager = gameManagerObj.AddComponent<GameManager>();
        
        yield return null;
        
        // 创建测试存档数据
        PlayerData originalData = new PlayerData
        {
            position = new Vector3(10, 5, 0),
            health = 75,
            experience = 200,
            currentScene = "TestScene"
        };
        
        // 保存数据
        gameManager.SaveGame(originalData);
        yield return null;
        
        // 加载数据
        PlayerData loadedData = gameManager.LoadGame();
        yield return null;
        
        // 验证数据完整性
        Assert.IsNotNull(loadedData, "加载的数据不应该为空");
        Assert.AreEqual(originalData.position, loadedData.position, "位置数据应该匹配");
        Assert.AreEqual(originalData.health, loadedData.health, "生命值应该匹配");
        Assert.AreEqual(originalData.experience, loadedData.experience, "经验值应该匹配");
        Assert.AreEqual(originalData.currentScene, loadedData.currentScene, "场景名应该匹配");
        
        Object.DestroyImmediate(gameManagerObj);
        
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 存档加载流程测试完成");
    }
    
    /// <summary>
    /// 测试地图系统集成
    /// </summary>
    [UnityTest]
    public IEnumerator TestMapSystemIntegration()
    {
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 开始测试地图系统集成");
        
        // 创建地图管理器
        GameObject mapManagerObj = new GameObject("MapManager");
        MapManager mapManager = mapManagerObj.AddComponent<MapManager>();
        
        // 创建玩家
        GameObject playerObj = new GameObject("Player");
        playerObj.AddComponent<Rigidbody2D>();
        playerObj.AddComponent<BoxCollider2D>();
        PlayerController player = playerObj.AddComponent<PlayerController>();
        
        yield return null;
        
        // 测试边界检查
        Vector3 validPosition = new Vector3(5, 5, 0);
        Vector3 invalidPosition = new Vector3(1000, 1000, 0);
        
        bool validCheck = mapManager.IsWithinBounds(validPosition);
        bool invalidCheck = mapManager.IsWithinBounds(invalidPosition);
        
        Assert.IsTrue(validCheck, "有效位置应该在边界内");
        Assert.IsFalse(invalidCheck, "无效位置应该在边界外");
        
        // 测试碰撞检测
        bool hasCollision = mapManager.CheckCollision(validPosition);
        Assert.IsFalse(hasCollision, "空白位置不应该有碰撞"); // 假设测试位置没有碰撞体
        
        Object.DestroyImmediate(mapManagerObj);
        Object.DestroyImmediate(playerObj);
        
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 地图系统集成测试完成");
    }
    
    /// <summary>
    /// 测试TRAE调试系统集成
    /// </summary>
    [UnityTest]
    public IEnumerator TestTRAEDebugSystemIntegration()
    {
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 开始测试TRAE调试系统集成");
        
        GameObject debuggerObj = new GameObject("TRAEDebugger");
        TRAEDebugger debugger = debuggerObj.AddComponent<TRAEDebugger>();
        
        yield return null;
        
        // 测试调试模式切换
        bool initialMode = debugger.IsDebugMode;
        debugger.ToggleDebugMode();
        bool toggledMode = debugger.IsDebugMode;
        
        Assert.AreNotEqual(initialMode, toggledMode, "调试模式应该被切换");
        
        // 测试性能监控
        debugger.UpdatePerformanceMetrics();
        yield return new WaitForSeconds(0.1f);
        
        Assert.Greater(debugger.CurrentFPS, 0, "FPS应该大于0");
        Assert.GreaterOrEqual(debugger.MemoryUsage, 0, "内存使用量应该大于等于0");
        
        // 测试日志记录
        debugger.LogMessage("测试日志消息", LogType.Log);
        yield return null;
        
        Object.DestroyImmediate(debuggerObj);
        
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] TRAE调试系统集成测试完成");
    }
    
    /// <summary>
    /// 测试相机控制系统集成
    /// </summary>
    [UnityTest]
    public IEnumerator TestCameraControlIntegration()
    {
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 开始测试相机控制系统集成");
        
        // 创建相机
        GameObject cameraObj = new GameObject("Main Camera");
        Camera camera = cameraObj.AddComponent<Camera>();
        CameraController cameraController = cameraObj.AddComponent<CameraController>();
        
        // 创建玩家作为跟随目标
        GameObject playerObj = new GameObject("Player");
        Transform playerTransform = playerObj.transform;
        playerTransform.position = new Vector3(10, 5, 0);
        
        yield return null;
        
        // 设置跟随目标
        cameraController.SetTarget(playerTransform);
        yield return null;
        
        // 测试相机跟随
        Vector3 initialCameraPos = cameraObj.transform.position;
        playerTransform.position = new Vector3(20, 10, 0);
        
        // 等待相机更新
        yield return new WaitForSeconds(0.1f);
        
        Vector3 finalCameraPos = cameraObj.transform.position;
        Assert.AreNotEqual(initialCameraPos, finalCameraPos, "相机位置应该跟随玩家移动");
        
        // 测试相机震动
        cameraController.ShakeCamera(0.5f, 0.2f);
        yield return new WaitForSeconds(0.1f);
        
        Object.DestroyImmediate(cameraObj);
        Object.DestroyImmediate(playerObj);
        
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 相机控制系统集成测试完成");
    }
    
    /// <summary>
    /// 压力测试 - 多系统同时运行
    /// </summary>
    [UnityTest]
    public IEnumerator TestMultiSystemStress()
    {
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 开始多系统压力测试");
        
        // 创建所有核心系统
        GameObject gameManagerObj = new GameObject("GameManager");
        GameManager gameManager = gameManagerObj.AddComponent<GameManager>();
        
        GameObject uiManagerObj = new GameObject("UIManager");
        UIManager uiManager = uiManagerObj.AddComponent<UIManager>();
        
        GameObject mapManagerObj = new GameObject("MapManager");
        MapManager mapManager = mapManagerObj.AddComponent<MapManager>();
        
        GameObject debuggerObj = new GameObject("TRAEDebugger");
        TRAEDebugger debugger = debuggerObj.AddComponent<TRAEDebugger>();
        
        GameObject dialogueManagerObj = new GameObject("NPCDialogueManager");
        NPCDialogueManager dialogueManager = dialogueManagerObj.AddComponent<NPCDialogueManager>();
        
        yield return null;
        
        // 创建多个玩家和NPC进行压力测试
        const int entityCount = 20;
        GameObject[] entities = new GameObject[entityCount];
        
        for (int i = 0; i < entityCount; i++)
        {
            entities[i] = new GameObject($"Entity_{i}");
            entities[i].AddComponent<Rigidbody2D>();
            entities[i].AddComponent<BoxCollider2D>();
            
            if (i % 2 == 0)
            {
                entities[i].AddComponent<PlayerController>();
            }
            else
            {
                entities[i].AddComponent<NPC>();
            }
            
            entities[i].transform.position = new Vector3(
                Random.Range(-10f, 10f),
                Random.Range(-10f, 10f),
                0
            );
            
            if (i % 5 == 0)
            {
                yield return null; // 每5个实体后让出一帧
            }
        }
        
        // 运行一段时间测试稳定性
        float testDuration = 1.0f;
        float startTime = Time.time;
        
        while (Time.time - startTime < testDuration)
        {
            // 更新调试信息
            debugger.UpdatePerformanceMetrics();
            
            // 随机切换游戏状态
            if (Random.Range(0f, 1f) < 0.01f) // 1%概率
            {
                GameState[] states = { GameState.Playing, GameState.Paused };
                GameState randomState = states[Random.Range(0, states.Length)];
                gameManager.ChangeState(randomState);
            }
            
            yield return null;
        }
        
        // 清理所有实体
        for (int i = 0; i < entityCount; i++)
        {
            Object.DestroyImmediate(entities[i]);
        }
        
        // 清理系统
        Object.DestroyImmediate(gameManagerObj);
        Object.DestroyImmediate(uiManagerObj);
        Object.DestroyImmediate(mapManagerObj);
        Object.DestroyImmediate(debuggerObj);
        Object.DestroyImmediate(dialogueManagerObj);
        
        Debug.Log($"[{TRAE_DEBUG_INTEGRATION}] 多系统压力测试完成");
    }
}