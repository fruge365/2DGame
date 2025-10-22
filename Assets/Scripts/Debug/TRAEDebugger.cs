using UnityEngine;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace HollowKnightLike.Debug
{
    /// <summary>
    /// TRAE调试器 - TRAE调试标记: TRAEDebugSystem
    /// 负责TRAE调试功能、性能监控、跨平台测试支持
    /// </summary>
    public class TRAEDebugger : MonoBehaviour
    {
        [Header("调试设置")]
        [SerializeField] private bool enableDebugMode = true;
        [SerializeField] private bool showDebugUI = true;
        [SerializeField] private bool logToFile = true;
        [SerializeField] private KeyCode debugToggleKey = KeyCode.F1;
        
        [Header("性能监控")]
        [SerializeField] private bool enablePerformanceMonitoring = true;
        [SerializeField] private float performanceUpdateInterval = 1f;
        [SerializeField] private int maxLogEntries = 1000;
        
        [Header("跨平台测试")]
        [SerializeField] private bool enableCrossPlatformTesting = true;
        [SerializeField] private List<string> testPlatforms = new List<string> { "Windows", "macOS", "Linux", "Android", "iOS" };
        
        // 单例模式
        public static TRAEDebugger Instance { get; private set; }
        
        // 调试数据
        private List<DebugLogEntry> debugLogs = new List<DebugLogEntry>();
        private Dictionary<string, float> performanceMetrics = new Dictionary<string, float>();
        private StringBuilder logStringBuilder = new StringBuilder();
        
        // 性能监控
        private float frameRate = 0f;
        private float frameTime = 0f;
        private float memoryUsage = 0f;
        private float lastPerformanceUpdate = 0f;
        
        // UI相关
        private bool showDebugWindow = false;
        private Vector2 debugScrollPosition = Vector2.zero;
        private Rect debugWindowRect = new Rect(10, 10, 400, 300);
        
        // 文件日志
        private string logFilePath;
        private StreamWriter logFileWriter;
        
        /// <summary>
        /// 调试日志条目
        /// </summary>
        [System.Serializable]
        public class DebugLogEntry
        {
            public string message;
            public LogType logType;
            public string timestamp;
            public string stackTrace;
            public string traeMarker;
            
            public DebugLogEntry(string msg, LogType type, string marker = "")
            {
                message = msg;
                logType = type;
                timestamp = System.DateTime.Now.ToString("HH:mm:ss.fff");
                stackTrace = StackTraceUtility.ExtractStackTrace();
                traeMarker = marker;
            }
        }
        
        // TRAE调试标记: DebugInit
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeTRAEDebugger();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 初始化TRAE调试器 - TRAE调试标记: DebugInitialization
        /// </summary>
        private void InitializeTRAEDebugger()
        {
            // 设置日志文件路径
            logFilePath = Path.Combine(Application.persistentDataPath, "trae_debug.log");
            
            // 初始化文件日志
            if (logToFile)
            {
                InitializeFileLogging();
            }
            
            // 注册Unity日志回调
            Application.logMessageReceived += OnLogMessageReceived;
            
            // 初始化性能监控
            if (enablePerformanceMonitoring)
            {
                InitializePerformanceMonitoring();
            }
            
            // 初始化跨平台测试
            if (enableCrossPlatformTesting)
            {
                InitializeCrossPlatformTesting();
            }
            
            LogTRAE("TRAEDebugger initialized", "DebugInit");
        }
        
        /// <summary>
        /// 初始化文件日志
        /// </summary>
        private void InitializeFileLogging()
        {
            try
            {
                logFileWriter = new StreamWriter(logFilePath, true);
                logFileWriter.WriteLine($"\n=== TRAE Debug Session Started: {System.DateTime.Now} ===");
                logFileWriter.Flush();
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"[TRAE-DEBUG] Failed to initialize file logging: {e.Message}");
            }
        }
        
        /// <summary>
        /// 初始化性能监控
        /// </summary>
        private void InitializePerformanceMonitoring()
        {
            performanceMetrics["FrameRate"] = 0f;
            performanceMetrics["FrameTime"] = 0f;
            performanceMetrics["MemoryUsage"] = 0f;
            performanceMetrics["DrawCalls"] = 0f;
            performanceMetrics["Triangles"] = 0f;
            
            LogTRAE("Performance monitoring initialized", "PerformanceInit");
        }
        
        /// <summary>
        /// 初始化跨平台测试
        /// </summary>
        private void InitializeCrossPlatformTesting()
        {
            string currentPlatform = Application.platform.ToString();
            LogTRAE($"Cross-platform testing initialized on: {currentPlatform}", "CrossPlatformInit");
            
            // 检测平台特性
            DetectPlatformFeatures();
        }
        
        private void Update()
        {
            HandleDebugInput();
            UpdatePerformanceMetrics();
        }
        
        /// <summary>
        /// 处理调试输入 - TRAE调试标记: DebugInput
        /// </summary>
        private void HandleDebugInput()
        {
            if (Input.GetKeyDown(debugToggleKey))
            {
                ToggleDebugMode();
            }
            
            // F2键切换调试窗口
            if (Input.GetKeyDown(KeyCode.F2))
            {
                ToggleDebugWindow();
            }
            
            // F3键清除日志
            if (Input.GetKeyDown(KeyCode.F3))
            {
                ClearDebugLogs();
            }
            
            // F4键导出日志
            if (Input.GetKeyDown(KeyCode.F4))
            {
                ExportDebugLogs();
            }
        }
        
        /// <summary>
        /// 更新性能指标 - TRAE调试标记: PerformanceUpdate
        /// </summary>
        private void UpdatePerformanceMetrics()
        {
            if (!enablePerformanceMonitoring) return;
            
            if (Time.time - lastPerformanceUpdate >= performanceUpdateInterval)
            {
                // 计算帧率
                frameRate = 1f / Time.unscaledDeltaTime;
                frameTime = Time.unscaledDeltaTime * 1000f;
                
                // 计算内存使用
                memoryUsage = System.GC.GetTotalMemory(false) / (1024f * 1024f);
                
                // 更新性能指标
                performanceMetrics["FrameRate"] = frameRate;
                performanceMetrics["FrameTime"] = frameTime;
                performanceMetrics["MemoryUsage"] = memoryUsage;
                
#if UNITY_EDITOR
                // 编辑器模式下获取更多统计信息
                performanceMetrics["DrawCalls"] = UnityEditor.UnityStats.drawCalls;
                performanceMetrics["Triangles"] = UnityEditor.UnityStats.triangles;
#endif
                
                lastPerformanceUpdate = Time.time;
            }
        }
        
        /// <summary>
        /// Unity日志回调 - TRAE调试标记: LogCallback
        /// </summary>
        private void OnLogMessageReceived(string logString, string stackTrace, LogType type)
        {
            if (!enableDebugMode) return;
            
            // 提取TRAE标记
            string traeMarker = ExtractTRAEMarker(logString);
            
            // 创建调试日志条目
            DebugLogEntry entry = new DebugLogEntry(logString, type, traeMarker);
            entry.stackTrace = stackTrace;
            
            // 添加到日志列表
            debugLogs.Add(entry);
            
            // 限制日志数量
            if (debugLogs.Count > maxLogEntries)
            {
                debugLogs.RemoveAt(0);
            }
            
            // 写入文件
            if (logToFile && logFileWriter != null)
            {
                WriteToLogFile(entry);
            }
        }
        
        /// <summary>
        /// 提取TRAE调试标记
        /// </summary>
        private string ExtractTRAEMarker(string logMessage)
        {
            if (logMessage.Contains("[TRAE-DEBUG]"))
            {
                int startIndex = logMessage.IndexOf("[TRAE-DEBUG]") + 12;
                int endIndex = logMessage.IndexOf("]", startIndex);
                
                if (endIndex > startIndex)
                {
                    return logMessage.Substring(startIndex, endIndex - startIndex).Trim();
                }
            }
            
            return "";
        }
        
        /// <summary>
        /// 写入日志文件
        /// </summary>
        private void WriteToLogFile(DebugLogEntry entry)
        {
            try
            {
                logStringBuilder.Clear();
                logStringBuilder.AppendLine($"[{entry.timestamp}] [{entry.logType}] {entry.message}");
                
                if (!string.IsNullOrEmpty(entry.traeMarker))
                {
                    logStringBuilder.AppendLine($"  TRAE-Marker: {entry.traeMarker}");
                }
                
                if (entry.logType == LogType.Error || entry.logType == LogType.Exception)
                {
                    logStringBuilder.AppendLine($"  StackTrace: {entry.stackTrace}");
                }
                
                logFileWriter.Write(logStringBuilder.ToString());
                logFileWriter.Flush();
            }
            catch (System.Exception e)
            {
                UnityEngine.Debug.LogError($"[TRAE-DEBUG] Failed to write to log file: {e.Message}");
            }
        }
        
        /// <summary>
        /// TRAE专用日志方法 - TRAE调试标记: TRAELog
        /// </summary>
        public static void LogTRAE(string message, string marker = "")
        {
            string formattedMessage = $"[TRAE-DEBUG] {message}";
            if (!string.IsNullOrEmpty(marker))
            {
                formattedMessage += $" [{marker}]";
            }
            
            UnityEngine.Debug.Log(formattedMessage);
        }
        
        /// <summary>
        /// TRAE警告日志
        /// </summary>
        public static void LogWarningTRAE(string message, string marker = "")
        {
            string formattedMessage = $"[TRAE-DEBUG] WARNING: {message}";
            if (!string.IsNullOrEmpty(marker))
            {
                formattedMessage += $" [{marker}]";
            }
            
            UnityEngine.Debug.LogWarning(formattedMessage);
        }
        
        /// <summary>
        /// TRAE错误日志
        /// </summary>
        public static void LogErrorTRAE(string message, string marker = "")
        {
            string formattedMessage = $"[TRAE-DEBUG] ERROR: {message}";
            if (!string.IsNullOrEmpty(marker))
            {
                formattedMessage += $" [{marker}]";
            }
            
            UnityEngine.Debug.LogError(formattedMessage);
        }
        
        /// <summary>
        /// 切换调试模式
        /// </summary>
        public void ToggleDebugMode()
        {
            enableDebugMode = !enableDebugMode;
            LogTRAE($"Debug mode: {(enableDebugMode ? "Enabled" : "Disabled")}", "DebugToggle");
        }
        
        /// <summary>
        /// 切换调试窗口
        /// </summary>
        public void ToggleDebugWindow()
        {
            showDebugWindow = !showDebugWindow;
            LogTRAE($"Debug window: {(showDebugWindow ? "Shown" : "Hidden")}", "DebugWindow");
        }
        
        /// <summary>
        /// 清除调试日志
        /// </summary>
        public void ClearDebugLogs()
        {
            debugLogs.Clear();
            LogTRAE("Debug logs cleared", "LogClear");
        }
        
        /// <summary>
        /// 导出调试日志
        /// </summary>
        public void ExportDebugLogs()
        {
            string exportPath = Path.Combine(Application.persistentDataPath, $"trae_export_{System.DateTime.Now:yyyyMMdd_HHmmss}.log");
            
            try
            {
                using (StreamWriter writer = new StreamWriter(exportPath))
                {
                    writer.WriteLine($"TRAE Debug Log Export - {System.DateTime.Now}");
                    writer.WriteLine($"Platform: {Application.platform}");
                    writer.WriteLine($"Unity Version: {Application.unityVersion}");
                    writer.WriteLine("=".PadRight(50, '='));
                    
                    foreach (var entry in debugLogs)
                    {
                        writer.WriteLine($"[{entry.timestamp}] [{entry.logType}] {entry.message}");
                        if (!string.IsNullOrEmpty(entry.traeMarker))
                        {
                            writer.WriteLine($"  TRAE-Marker: {entry.traeMarker}");
                        }
                    }
                }
                
                LogTRAE($"Debug logs exported to: {exportPath}", "LogExport");
            }
            catch (System.Exception e)
            {
                LogErrorTRAE($"Failed to export logs: {e.Message}", "LogExport");
            }
        }
        
        /// <summary>
        /// 检测平台特性
        /// </summary>
        private void DetectPlatformFeatures()
        {
            LogTRAE($"Platform: {Application.platform}", "PlatformDetection");
            LogTRAE($"Device Model: {SystemInfo.deviceModel}", "PlatformDetection");
            LogTRAE($"Operating System: {SystemInfo.operatingSystem}", "PlatformDetection");
            LogTRAE($"Processor: {SystemInfo.processorType}", "PlatformDetection");
            LogTRAE($"Memory: {SystemInfo.systemMemorySize} MB", "PlatformDetection");
            LogTRAE($"Graphics: {SystemInfo.graphicsDeviceName}", "PlatformDetection");
        }
        
        /// <summary>
        /// 获取性能报告
        /// </summary>
        public string GetPerformanceReport()
        {
            StringBuilder report = new StringBuilder();
            report.AppendLine("=== TRAE Performance Report ===");
            
            foreach (var metric in performanceMetrics)
            {
                report.AppendLine($"{metric.Key}: {metric.Value:F2}");
            }
            
            return report.ToString();
        }
        
        /// <summary>
        /// 绘制调试UI
        /// </summary>
        private void OnGUI()
        {
            if (!showDebugUI || !enableDebugMode) return;
            
            if (showDebugWindow)
            {
                debugWindowRect = GUI.Window(0, debugWindowRect, DrawDebugWindow, "TRAE Debug Console");
            }
            
            // 显示性能信息
            if (enablePerformanceMonitoring)
            {
                DrawPerformanceOverlay();
            }
        }
        
        /// <summary>
        /// 绘制调试窗口
        /// </summary>
        private void DrawDebugWindow(int windowID)
        {
            GUILayout.BeginVertical();
            
            // 控制按钮
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Clear"))
            {
                ClearDebugLogs();
            }
            if (GUILayout.Button("Export"))
            {
                ExportDebugLogs();
            }
            if (GUILayout.Button("Performance"))
            {
                UnityEngine.Debug.Log(GetPerformanceReport());
            }
            GUILayout.EndHorizontal();
            
            // 日志显示
            debugScrollPosition = GUILayout.BeginScrollView(debugScrollPosition, GUILayout.Height(200));
            
            foreach (var entry in debugLogs)
            {
                Color originalColor = GUI.color;
                
                switch (entry.logType)
                {
                    case LogType.Error:
                    case LogType.Exception:
                        GUI.color = Color.red;
                        break;
                    case LogType.Warning:
                        GUI.color = Color.yellow;
                        break;
                    default:
                        GUI.color = Color.white;
                        break;
                }
                
                GUILayout.Label($"[{entry.timestamp}] {entry.message}");
                
                if (!string.IsNullOrEmpty(entry.traeMarker))
                {
                    GUI.color = Color.cyan;
                    GUILayout.Label($"  → {entry.traeMarker}");
                }
                
                GUI.color = originalColor;
            }
            
            GUILayout.EndScrollView();
            GUILayout.EndVertical();
            
            GUI.DragWindow();
        }
        
        /// <summary>
        /// 绘制性能覆盖层
        /// </summary>
        private void DrawPerformanceOverlay()
        {
            GUILayout.BeginArea(new Rect(10, Screen.height - 120, 200, 100));
            GUILayout.BeginVertical("box");
            
            GUILayout.Label("TRAE Performance", GUI.skin.label);
            GUILayout.Label($"FPS: {frameRate:F1}");
            GUILayout.Label($"Frame: {frameTime:F1}ms");
            GUILayout.Label($"Memory: {memoryUsage:F1}MB");
            
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }
        
        private void OnDestroy()
        {
            // 清理资源
            if (logFileWriter != null)
            {
                logFileWriter.WriteLine($"=== TRAE Debug Session Ended: {System.DateTime.Now} ===");
                logFileWriter.Close();
                logFileWriter = null;
            }
            
            Application.logMessageReceived -= OnLogMessageReceived;
        }
    }
}