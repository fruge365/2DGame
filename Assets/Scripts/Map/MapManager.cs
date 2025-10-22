using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

namespace HollowKnightLike.Map
{
    /// <summary>
    /// 地图管理器 - TRAE调试标记: MapSystem
    /// 负责地图加载、碰撞检测、场景切换等功能
    /// </summary>
    public class MapManager : MonoBehaviour
    {
        [Header("地图设置")]
        [SerializeField] private Tilemap groundTilemap;
        [SerializeField] private Tilemap backgroundTilemap;
        [SerializeField] private Tilemap collisionTilemap;
        
        [Header("场景传送")]
        [SerializeField] private List<SceneTransition> sceneTransitions = new List<SceneTransition>();
        
        [Header("地图边界")]
        [SerializeField] private Vector2 mapBounds = new Vector2(100, 50);
        [SerializeField] private bool enableBoundaryCheck = true;
        
        // 单例模式
        public static MapManager Instance { get; private set; }
        
        // 地图数据
        private Dictionary<Vector3Int, TileBase> groundTiles = new Dictionary<Vector3Int, TileBase>();
        private Dictionary<Vector3Int, TileBase> collisionTiles = new Dictionary<Vector3Int, TileBase>();
        
        [System.Serializable]
        public class SceneTransition
        {
            public string targetScene;
            public Vector2 triggerPosition;
            public Vector2 triggerSize = Vector2.one;
            public Vector2 targetPosition;
            public bool isActive = true;
        }
        
        // TRAE调试标记: MapInit
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                InitializeMap();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// 初始化地图系统 - TRAE调试标记: MapInitialization
        /// </summary>
        private void InitializeMap()
        {
            // 自动查找Tilemap组件
            if (groundTilemap == null)
                groundTilemap = GameObject.Find("GroundTilemap")?.GetComponent<Tilemap>();
            
            if (backgroundTilemap == null)
                backgroundTilemap = GameObject.Find("BackgroundTilemap")?.GetComponent<Tilemap>();
            
            if (collisionTilemap == null)
                collisionTilemap = GameObject.Find("CollisionTilemap")?.GetComponent<Tilemap>();
            
            // 缓存地图数据
            CacheMapData();
            
            Debug.Log("[TRAE-DEBUG] MapManager initialized");
        }
        
        /// <summary>
        /// 缓存地图数据以提高性能
        /// </summary>
        private void CacheMapData()
        {
            if (groundTilemap != null)
            {
                BoundsInt bounds = groundTilemap.cellBounds;
                TileBase[] allTiles = groundTilemap.GetTilesBlock(bounds);
                
                for (int x = 0; x < bounds.size.x; x++)
                {
                    for (int y = 0; y < bounds.size.y; y++)
                    {
                        TileBase tile = allTiles[x + y * bounds.size.x];
                        if (tile != null)
                        {
                            Vector3Int position = new Vector3Int(x + bounds.x, y + bounds.y, 0);
                            groundTiles[position] = tile;
                        }
                    }
                }
            }
            
            if (collisionTilemap != null)
            {
                BoundsInt bounds = collisionTilemap.cellBounds;
                TileBase[] allTiles = collisionTilemap.GetTilesBlock(bounds);
                
                for (int x = 0; x < bounds.size.x; x++)
                {
                    for (int y = 0; y < bounds.size.y; y++)
                    {
                        TileBase tile = allTiles[x + y * bounds.size.x];
                        if (tile != null)
                        {
                            Vector3Int position = new Vector3Int(x + bounds.x, y + bounds.y, 0);
                            collisionTiles[position] = tile;
                        }
                    }
                }
            }
            
            Debug.Log($"[TRAE-DEBUG] Cached {groundTiles.Count} ground tiles and {collisionTiles.Count} collision tiles");
        }
        
        private void Update()
        {
            CheckSceneTransitions();
            CheckMapBoundaries();
        }
        
        /// <summary>
        /// 检查场景传送触发器 - TRAE调试标记: SceneTransition
        /// </summary>
        private void CheckSceneTransitions()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;
            
            Vector2 playerPos = player.transform.position;
            
            foreach (var transition in sceneTransitions)
            {
                if (!transition.isActive) continue;
                
                // 检查玩家是否在传送区域内
                Vector2 distance = playerPos - transition.triggerPosition;
                if (Mathf.Abs(distance.x) <= transition.triggerSize.x / 2 &&
                    Mathf.Abs(distance.y) <= transition.triggerSize.y / 2)
                {
                    TriggerSceneTransition(transition);
                    break;
                }
            }
        }
        
        /// <summary>
        /// 触发场景切换
        /// </summary>
        private void TriggerSceneTransition(SceneTransition transition)
        {
            Debug.Log($"[TRAE-DEBUG] Triggering scene transition to: {transition.targetScene}");
            
            // 保存目标位置到GameManager
            var gameManager = Core.GameManager.Instance;
            if (gameManager != null)
            {
                var playerData = gameManager.GetPlayerData();
                playerData.playerPosition = transition.targetPosition;
                playerData.currentScene = transition.targetScene;
                gameManager.SavePlayerData();
            }
            
            // 加载目标场景
            UnityEngine.SceneManagement.SceneManager.LoadScene(transition.targetScene);
        }
        
        /// <summary>
        /// 检查地图边界 - TRAE调试标记: BoundaryCheck
        /// </summary>
        private void CheckMapBoundaries()
        {
            if (!enableBoundaryCheck) return;
            
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;
            
            Vector3 playerPos = player.transform.position;
            Vector3 clampedPos = playerPos;
            
            // 限制玩家在地图边界内
            clampedPos.x = Mathf.Clamp(playerPos.x, -mapBounds.x / 2, mapBounds.x / 2);
            clampedPos.y = Mathf.Clamp(playerPos.y, -mapBounds.y / 2, mapBounds.y / 2);
            
            if (clampedPos != playerPos)
            {
                player.transform.position = clampedPos;
                Debug.Log("[TRAE-DEBUG] Player position clamped to map boundaries");
            }
        }
        
        /// <summary>
        /// 检查指定位置是否有碰撞 - TRAE调试标记: CollisionCheck
        /// </summary>
        public bool IsPositionBlocked(Vector2 worldPosition)
        {
            if (collisionTilemap == null) return false;
            
            Vector3Int cellPosition = collisionTilemap.WorldToCell(worldPosition);
            return collisionTiles.ContainsKey(cellPosition);
        }
        
        /// <summary>
        /// 获取指定位置的地面瓦片
        /// </summary>
        public TileBase GetGroundTileAt(Vector2 worldPosition)
        {
            if (groundTilemap == null) return null;
            
            Vector3Int cellPosition = groundTilemap.WorldToCell(worldPosition);
            return groundTiles.ContainsKey(cellPosition) ? groundTiles[cellPosition] : null;
        }
        
        /// <summary>
        /// 在指定位置放置瓦片
        /// </summary>
        public void PlaceTile(Vector2 worldPosition, TileBase tile, TilemapType tilemapType)
        {
            Tilemap targetTilemap = GetTilemapByType(tilemapType);
            if (targetTilemap == null) return;
            
            Vector3Int cellPosition = targetTilemap.WorldToCell(worldPosition);
            targetTilemap.SetTile(cellPosition, tile);
            
            // 更新缓存
            if (tilemapType == TilemapType.Ground)
            {
                groundTiles[cellPosition] = tile;
            }
            else if (tilemapType == TilemapType.Collision)
            {
                collisionTiles[cellPosition] = tile;
            }
            
            Debug.Log($"[TRAE-DEBUG] Placed tile at {worldPosition} on {tilemapType} tilemap");
        }
        
        /// <summary>
        /// 移除指定位置的瓦片
        /// </summary>
        public void RemoveTile(Vector2 worldPosition, TilemapType tilemapType)
        {
            Tilemap targetTilemap = GetTilemapByType(tilemapType);
            if (targetTilemap == null) return;
            
            Vector3Int cellPosition = targetTilemap.WorldToCell(worldPosition);
            targetTilemap.SetTile(cellPosition, null);
            
            // 更新缓存
            if (tilemapType == TilemapType.Ground)
            {
                groundTiles.Remove(cellPosition);
            }
            else if (tilemapType == TilemapType.Collision)
            {
                collisionTiles.Remove(cellPosition);
            }
            
            Debug.Log($"[TRAE-DEBUG] Removed tile at {worldPosition} from {tilemapType} tilemap");
        }
        
        /// <summary>
        /// 根据类型获取对应的Tilemap
        /// </summary>
        private Tilemap GetTilemapByType(TilemapType type)
        {
            switch (type)
            {
                case TilemapType.Ground:
                    return groundTilemap;
                case TilemapType.Background:
                    return backgroundTilemap;
                case TilemapType.Collision:
                    return collisionTilemap;
                default:
                    return null;
            }
        }
        
        /// <summary>
        /// 添加场景传送点
        /// </summary>
        public void AddSceneTransition(string targetScene, Vector2 triggerPos, Vector2 targetPos)
        {
            SceneTransition newTransition = new SceneTransition
            {
                targetScene = targetScene,
                triggerPosition = triggerPos,
                targetPosition = targetPos,
                isActive = true
            };
            
            sceneTransitions.Add(newTransition);
            Debug.Log($"[TRAE-DEBUG] Added scene transition to {targetScene}");
        }
        
        /// <summary>
        /// 获取地图信息
        /// </summary>
        public string GetMapInfo()
        {
            return $"Ground Tiles: {groundTiles.Count}\nCollision Tiles: {collisionTiles.Count}\nTransitions: {sceneTransitions.Count}\nBounds: {mapBounds}";
        }
        
        // 瓦片地图类型枚举
        public enum TilemapType
        {
            Ground,
            Background,
            Collision
        }
        
        /// <summary>
        /// 绘制调试信息
        /// </summary>
        private void OnDrawGizmosSelected()
        {
            // 绘制地图边界
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position, new Vector3(mapBounds.x, mapBounds.y, 1));
            
            // 绘制场景传送触发器
            Gizmos.color = Color.yellow;
            foreach (var transition in sceneTransitions)
            {
                if (transition.isActive)
                {
                    Gizmos.DrawWireCube(transition.triggerPosition, transition.triggerSize);
                }
            }
        }
    }
}