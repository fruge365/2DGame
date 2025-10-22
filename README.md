# 2D横版动作冒险游戏 - TRAE最佳实践项目

## 项目概述

这是一个基于TRAE最佳实践开发的2D横版动作冒险游戏项目，类似《空洞骑士》的简化版本。项目展示了如何使用TRAE工具链进行高效的游戏开发。

## 技术栈

- **游戏引擎**: Unity 2023.1.10f1
- **开发工具**: TRAE 3.5.0
- **美术工具**: Aseprite 1.3.6
- **地图编辑**: Tiled 1.10.2
- **版本控制**: Git + Git LFS 3.4.1

## 项目结构

```
├── .trae/                  # TRAE配置文件
├── Assets/                 # Unity资源文件
│   ├── Scripts/           # C#脚本
│   ├── Sprites/           # 精灵图片
│   ├── Scenes/            # Unity场景
│   ├── Prefabs/           # 预制体
│   ├── Audio/             # 音频文件
│   └── Maps/              # Tiled地图文件
├── ProjectSettings/        # Unity项目设置
├── Packages/              # Unity包管理
└── Tools/                 # 开发工具脚本
```

## 核心功能

- ✅ 角色控制系统（移动、跳跃、攻击）
- ✅ 地图系统（多场景、碰撞检测）
- ✅ NPC对话系统
- ✅ 游戏状态管理（存档、设置）
- ✅ TRAE调试集成
- ✅ 跨平台构建支持

## TRAE集成特性

- **实时调试**: 支持断点调试和性能监控
- **资源同步**: Git LFS自动管理大文件
- **跨平台测试**: 一键构建多平台版本
- **团队协作**: 实时代码同步和冲突解决

## 开发环境设置

1. 安装Unity 2023.1.10f1
2. 安装TRAE 3.5.0
3. 克隆项目并初始化Git LFS
4. 在Unity中打开项目

## 构建说明

项目支持以下平台构建：
- Windows (x64)
- macOS (Intel/Apple Silicon)
- Linux (x64)
- WebGL

使用TRAE构建命令：
```bash
trae build --platform all --config release
```

## 许可证

MIT License - 详见LICENSE文件