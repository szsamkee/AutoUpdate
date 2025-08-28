# UpdateServer - 文件更新服务器

基于ASP.NET Core的文件自动更新服务器，提供HTTP API接口和Web管理界面。

## 功能特性

- 🌐 RESTful API接口（文件下载、清单查询）
- 🎨 现代化Web管理界面（文件上传、删除、管理）
- 🔐 密码保护的管理界面
- 🚪 双端口设计（API端口 + 管理端口）
- ⚙️ JSON配置文件支持
- 📋 自动生成和维护文件清单
- 🔄 支持递归目录扫描（子目录支持）
- 🎯 文件排除模式（通配符支持）
- 🔧 Debug调试模式
- 🌍 网络绑定地址配置

## 配置文件

### UpdateServer.json 配置项详解

```json
{
  // 文件存储配置
  "FilesDirectory": "files",                    // 文件存储目录路径
  "IncludeSubDirectories": true,                // 是否包含子目录（递归扫描）
  "ManifestFileName": "manifest.json",          // 文件清单文件名
  
  // 文件排除配置
  "ExcludePatterns": [                         // 排除文件模式（支持通配符）
    "*.log",                                   // 排除所有.log文件
    "*.tmp",                                   // 排除所有.tmp文件
    "*.bak",                                   // 排除所有.bak文件
    "*.backup"                                 // 排除所有.backup文件
  ],
  
  // 网络配置
  "ApiPort": 5000,                             // API服务端口（供客户端访问）
  "AdminPort": 5001,                           // 管理界面端口（Web界面）
  "BindAddress": "localhost",                  // 绑定地址（localhost/0.0.0.0）
  
  // 安全和调试配置
  "AdminPassword": "",                         // 管理界面密码（空值则自动生成）
  "Debug": false                               // 调试模式（显示详细日志）
}
```

### 编译输出文件说明

编译后在`bin\Release\net6.0`目录下会生成多个JSON文件，用途如下：

#### 📋 必需文件
- **`UpdateServer.json`** - 主配置文件，包含服务器设置（端口、目录等）
- **`manifest.json`** - 文件清单，记录要更新的文件信息和MD5校验
- **`UpdateServer.deps.json`** - .NET依赖项描述文件，运行时必需
- **`UpdateServer.runtimeconfig.json`** - .NET运行时配置文件，运行时必需

#### 🌐 静态资源配置文件（ASP.NET Core自动生成）

- **`UpdateServer.staticwebassets.endpoints.json`** - 静态资源端点配置
  - 定义wwwroot目录下静态文件的HTTP端点和路由规则
  - 包含文件的访问路径、缓存策略、内容类型等信息
  - 示例内容：
    ```json
    {
      "Version": 1,
      "ManifestType": "Build",
      "Endpoints": [
        {
          "Route": "admin.html",           // 访问路径
          "AssetFile": "admin.html",       // 实际文件
          "ResponseHeaders": [
            {"Name": "Content-Type", "Value": "text/html"},
            {"Name": "Cache-Control", "Value": "no-cache"},
            {"Name": "ETag", "Value": "..."}  // 文件指纹用于缓存
          ]
        }
      ]
    }
    ```

- **`UpdateServer.staticwebassets.runtime.json`** - 静态资源运行时配置
  - 定义静态文件的目录结构和元数据信息
  - 包含内容根路径和文件映射关系
  - 示例内容：
    ```json
    {
      "ContentRoots": [
        "D:\\Projects\\AutoUpdate\\UpdateServer\\wwwroot\\"
      ],
      "Root": {
        "Children": {
          "admin.html": {              // 文件节点
            "Asset": {
              "ContentRootIndex": 0,   // 内容根索引
              "SubPath": "admin.html"  // 相对路径
            }
          }
        },
        "Patterns": [
          {
            "ContentRootIndex": 0,
            "Pattern": "**",           // 匹配所有文件
            "Depth": 0                 // 搜索深度
          }
        ]
      }
    }
    ```
  
  > **关于ContentRoots路径说明：**
  > - **开发时(Debug)**: 使用绝对路径指向源码目录中的wwwroot
  > - **发布时(Publish)**: ASP.NET Core会自动处理路径，使用相对于应用程序的路径
  > - **运行时**: 框架会根据当前执行目录动态解析静态文件位置
  > - **手动修改**: 不建议手动修改此文件，因为它在每次构建时都会重新生成

**这些文件的作用：**
- 确保ASP.NET Core能正确识别和服务静态文件
- 提供文件缓存和ETag支持，提高Web管理界面性能
- 定义安全的文件访问路径，防止目录遍历攻击
- 支持文件指纹技术，实现长期缓存和版本控制

#### 📁 目录结构
```
bin\Release\net6.0\
├── UpdateServer.exe                           # 主程序
├── UpdateServer.dll                           # 程序库
├── UpdateServer.json                          # 主配置文件
├── manifest.json                              # 文件清单
├── UpdateServer.deps.json                     # 依赖项配置
├── UpdateServer.runtimeconfig.json            # 运行时配置
├── UpdateServer.staticwebassets.endpoints.json # 静态资源端点
├── UpdateServer.staticwebassets.runtime.json  # 静态资源运行时
├── wwwroot\                                   # Web管理界面文件
│   └── admin.html                            # 管理界面HTML
└── files\                                    # 要分发的文件目录
```

> **注意**: 静态资源配置文件是ASP.NET Core自动生成的，不要手动修改。它们确保Web管理界面能正确访问。

### 配置项详细说明

#### 📁 文件管理配置
- `FilesDirectory`: 存储待更新文件的目录路径
  - 可以是相对路径（相对于程序运行目录）
  - 可以是绝对路径（如 `"D:\\UpdateFiles"`）
  - 目录不存在时会自动创建

- `IncludeSubDirectories`: 是否递归扫描子目录
  - `true`: 包含所有子目录中的文件
  - `false`: 只包含根目录中的文件

- `ManifestFileName`: 文件清单的文件名
  - 清单文件包含所有文件的MD5校验和版本信息
  - 自动生成和更新

#### 🌐 网络端口配置
- `ApiPort`: API服务端口
  - 供FileUpdater客户端访问
  - 提供文件下载和清单查询API
  - 默认: 5000

- `AdminPort`: Web管理界面端口
  - 供管理员通过浏览器访问
  - 提供文件上传、删除、管理功能
  - 默认: 5001

#### 🔐 安全配置
- `AdminPassword`: 管理界面访问密码
  - 空值或省略时自动生成随机密码
  - 启动时会在控制台显示密码
  - 建议设置强密码保护管理界面

## API接口

### 客户端API (端口5000)
```http
GET /api/manifest.json          # 获取文件清单
GET /api/files/{filename}       # 下载指定文件
```

### 管理API (端口5001)
```http
GET /                          # Web管理界面
POST /admin/upload             # 上传文件（需要密码）
DELETE /admin/files/{filename} # 删除文件（需要密码）
GET /admin/files               # 获取文件列表（需要密码）
```

## 命令行参数

### 配置文件相关
```bash
-cfg, --config <路径>         # 指定配置文件路径
```

### 服务器配置
```bash
-d, --directory <路径>        # 指定文件目录
-r, --recursive               # 包含子目录
-m, --manifest <文件名>       # 指定清单文件名
```

### 网络配置
```bash
--api-port <端口>             # 设置API端口 (默认: 5000)
--admin-port <端口>           # 设置管理端口 (默认: 5001)
-b, --bind <地址>             # 指定绑定地址 (默认: localhost)
                              # 使用 0.0.0.0 监听所有网络接口
```

### 安全配置
```bash
--admin-password <密码>       # 设置管理界面密码
```

### 调试配置
```bash
-D, --debug                   # 启用调试模式 (显示详细日志)
```

### 其他选项
```bash
-h, --help                    # 显示帮助信息
-m, --manifest <文件名>       # 指定清单文件名
-p, --api-port <端口>         # 指定API端口
-ap, --admin-port <端口>      # 指定管理端口
-pwd, --admin-password <密码> # 指定管理密码
```

### 帮助信息
```bash
-h, --help                    # 显示帮助信息
```

## 使用示例

### 基本用法
```bash
# 使用默认配置启动
UpdateServer.exe

# 使用指定配置文件
UpdateServer.exe --config "production.json"

# 指定文件目录和端口
UpdateServer.exe -d "D:\UpdateFiles" --api-port 8080 --admin-port 8081

# 包含子目录并设置密码
UpdateServer.exe -r --admin-password "mypassword123"

# 启用调试模式
UpdateServer.exe --debug

# 绑定到所有网络接口
UpdateServer.exe --bind 0.0.0.0 --api-port 6000 --admin-port 6001
```

### 高级配置
```bash
# 完全自定义配置
UpdateServer.exe -d "C:\AppUpdates" -r -m "files.json" --api-port 9000 --admin-port 9001 --admin-password "admin123"

# 配置文件 + 命令行覆盖
UpdateServer.exe -cfg "base.json" --admin-password "override-password" --debug

# 生产环境配置（静默运行）
UpdateServer.exe --bind 0.0.0.0 --api-port 5000 --admin-port 5001 --admin-password "prod123"
```

### 配置优先级
1. 命令行参数（最高优先级）
2. 指定的配置文件（`-cfg` 参数）
3. 默认配置文件（`UpdateServer.json`）
4. 内置默认值（最低优先级）

## Web管理界面

### 访问方式
1. 启动服务器后，浏览器访问：`http://localhost:5001`
2. 输入管理密码（启动时控制台显示）
3. 进入文件管理界面

### 功能介绍
- **文件上传**: 拖拽或选择文件上传到服务器
- **文件删除**: 删除不需要的文件
- **文件列表**: 查看所有可更新的文件
- **清单查看**: 查看自动生成的文件清单

### 安全注意事项
- 管理界面受密码保护
- 建议在生产环境中设置强密码
- 可以通过防火墙限制管理端口访问
- API端口需要对客户端开放

## 部署建议

### 开发环境
```bash
UpdateServer.exe -d "TestFiles" -pwd "test123"
```

### 生产环境
1. 创建专门的配置文件
2. 设置强密码
3. 配置防火墙规则
4. 考虑使用HTTPS（需要反向代理）

```json
{
  "FilesDirectory": "/var/updates",
  "IncludeSubDirectories": true,
  "ApiPort": 80,
  "AdminPort": 8080,
  "AdminPassword": "your-strong-password"
}
```
