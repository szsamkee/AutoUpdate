# FileUpdater - 文件自动更新器

智能的文件自动更新客户端，支持自动检查、下载和应用更新。

## 功能特性

- 🔄 自动检查文件更新
- 📥 智能文件下载和替换
- 🎯 多种运行模式（静默、检查、强制界面）
- ⚙️ 灵活的配置文件支持
- 🖥️ 图形界面和命令行双重支持
- 🚀 更新完成后自动启动目标程序

## 配置文件

### FileUpdater.json 配置项详解

```json
{
  // 服务器配置
  "serverBaseUrl": "http://localhost:5000",     // 更新服务器地址
  "manifestUrl": "/api/manifest.json",          // 文件清单API路径
  "downloadUrl": "/api/files/",                 // 文件下载API路径
  
  // 本地文件配置
  "localManifestFile": "文件清单.json",         // 本地文件清单存储位置
  "targetProgram": "YourApp.exe",               // 更新完成后启动的目标程序
  
  // 更新行为配置
  "launchAfterUpdate": true,                    // 更新完成后是否启动目标程序
  "checkInterval": 3600,                        // 自动检查间隔（秒）
  "maxRetryCount": 3,                          // 下载失败最大重试次数
  "timeoutSeconds": 30,                        // 网络请求超时时间（秒）
  
  // 命令行工具配置
  "commandLine": {
    "defaultOutputFile": "文件清单.json",       // 生成清单的默认输出文件名
    "excludePatterns": [                        // 生成清单时排除的文件模式
      "*.log", 
      "*.tmp", 
      "*.json"
    ],
    "includeHiddenFiles": false                 // 是否包含隐藏文件
  },
  
  // 运行模式配置
  "AutoUpdate": false,                          // 是否启用自动更新模式（静默）
  "CheckOnly": false,                           // 是否只检查更新（有更新才显示界面）
  "ForceGui": false,                           // 是否强制显示图形界面
  "Generate": false,                           // 是否生成文件清单
  "OutputFile": "文件清单.json",               // 清单输出文件名
  "Recursive": false                           // 生成清单时是否包含子目录
}
```

### 配置项分类说明

#### 🌐 服务器连接配置
- `serverBaseUrl`: 更新服务器的基础URL
- `manifestUrl`: 获取文件清单的API路径
- `downloadUrl`: 下载文件的API路径

#### 📁 文件处理配置
- `localManifestFile`: 本地存储的文件清单路径
- `targetProgram`: 更新完成后要启动的主程序
- `launchAfterUpdate`: 控制是否在更新后自动启动程序

#### ⏱️ 网络和重试配置
- `checkInterval`: 自动检查更新的时间间隔
- `maxRetryCount`: 下载失败时的最大重试次数
- `timeoutSeconds`: 网络请求的超时时间

#### 🛠️ 命令行工具配置
- `commandLine.defaultOutputFile`: 生成清单时的默认文件名
- `commandLine.excludePatterns`: 生成清单时要排除的文件模式
- `commandLine.includeHiddenFiles`: 是否包含隐藏文件

#### 🎮 运行模式配置
- `AutoUpdate`: 静默自动更新模式
- `CheckOnly`: 仅检查模式（有更新才显示界面）
- `ForceGui`: 强制显示图形界面
- `Generate`: 文件清单生成模式
- `OutputFile`: 清单输出文件名
- `Recursive`: 是否递归包含子目录

## 命令行参数

### 配置文件相关
```bash
-cfg, --config <路径>         # 指定配置文件路径
```

### 文件清单生成
```bash
-g, --generate                # 生成当前目录文件清单
-o, --output <文件名>         # 指定输出文件名
-r, --recursive               # 包含子目录
```

### 更新检查
```bash
-s, --server <URL>            # 指定服务器地址
-t, --target <程序名>         # 指定目标程序
-c, --check-only              # 只检查更新，有更新才显示界面
-fg, --force-gui              # 强制显示图形界面
-au, --auto-update            # 自动更新模式（静默）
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
FileUpdater.exe -s "http://update.myapp.com" -t "MyApp.exe"
```

### 文件清单生成
```bash
# 生成当前目录清单
FileUpdater.exe --generate

# 递归生成包含子目录的清单
FileUpdater.exe -g -r -o "complete-manifest.json"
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
