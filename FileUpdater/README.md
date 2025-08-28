# FileUpdater - 文件自动更新器

智能的文件自动更新客户端，支持自动检查、下载和应用更新。

## 功能特性

- 🔄 自动检查文件更新（基于服务器文件清单）
- 📥 智能文件下载和替换
- 🗂️ 支持子目录文件更新
- 📁 可配置下载目录
- 🎯 多种运行模式（静默、检查、强制界面）
- ⚙️ 灵活的配置文件支持
- 🖥️ 图形界面和命令行双重支持
- 🚀 更新完成后自动启动目标程序
- 🔧 Debug调试模式

## 配置文件

### FileUpdater.json 配置项详解

```json
{
  // 服务器配置
  "ServerBaseUrl": "http://localhost:6000",     // 更新服务器地址
  "ManifestUrl": "/api/manifest.json",          // 文件清单API路径
  "DownloadUrl": "/api/files/",                 // 文件下载API路径
  
  // 本地文件配置
  "TargetProgram": "YourApp.exe",               // 更新完成后启动的目标程序
  "DownloadDirectory": ".",                     // 下载目录（默认当前目录）
  "ManifestFile": "文件清单.json",              // 本地文件清单存储位置
  
  // 更新行为配置
  "LaunchAfterUpdate": true,                    // 更新完成后是否启动目标程序
  "MaxRetryCount": 3,                          // 下载失败最大重试次数
  "TimeoutSeconds": 30,                        // 网络请求超时时间（秒）
  
  // 调试配置
  "Debug": false                               // 是否启用调试模式（显示详细日志）
}
}
```

### 配置项分类说明

## 命令行参数

### 配置文件相关
```bash
-cfg, --config <路径>         # 指定配置文件路径
```

### 更新检查选项
```bash
-s, --server <URL>            # 指定服务器地址
-t, --target <程序名>         # 指定目标程序
-dd, --download-dir <目录>    # 指定下载目录
-c, --check-only              # 只检查更新，有更新才显示界面
-fg, --force-gui              # 强制显示图形界面
-au, --auto-update            # 自动更新模式（静默）
```

### 调试选项
```bash
-D, --debug                   # 启用调试模式（显示详细日志）
```

### 其他选项
```bash
-h, --help                    # 显示帮助信息
```

## 使用示例

### 基本用法
```bash
# 使用默认配置启动
FileUpdater.exe

# 使用指定配置文件
FileUpdater.exe --config "production.json"

# 静默自动更新
FileUpdater.exe --auto-update

# 指定服务器和目标程序
FileUpdater.exe -s "http://localhost:6000" -t "MyApp.exe"

# 指定下载目录
FileUpdater.exe -s "http://localhost:6000" -dd "D:\AppFiles" --auto-update

# 启用调试模式
FileUpdater.exe --debug -s "http://localhost:6000" --check-only
```

### 高级配置
```bash
# 配置文件 + 命令行覆盖
FileUpdater.exe -cfg "base.json" -s "http://prod-server:6000" -dd "./downloads"

# 生产环境静默更新
FileUpdater.exe -s "http://update.company.com:6000" -au -t "ProductionApp.exe"
```

### 配置优先级
1. 命令行参数（最高优先级）
2. 指定的配置文件（`-cfg` 参数）
3. 默认配置文件（`FileUpdater.json`）
4. 内置默认值（最低优先级）

## 运行模式

### 默认模式
启动时立即检查更新，有更新显示界面，无更新启动目标程序。

### 检查模式 (`-c`)
有更新才显示界面，无更新直接启动目标程序。

### 静默模式 (`-au`)
完全静默检查和更新，完成后启动目标程序，用户无感知。

### 强制界面 (`-fg`)
总是显示图形界面，用于手动操作。

### 调试模式 (`-D`)
显示详细的日志信息，包括网络请求、文件下载和处理过程。
