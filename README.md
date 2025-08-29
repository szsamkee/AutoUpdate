# AutoUpdate 自动更新系统

一个基于.NET 6的自动更新解决方案，包含客户端更新器和服务器端更新服务。

## 项目概述

该项目提供了一个完整的应用程序自动更新解决方案，包含：

- **FileUpdater**: 客户端更新器，负责检查和下载更新
- **UpdateServer**: 服务器端更新服务，提供更新文件和版本信息

## 功能特性

### FileUpdater (客户端)
- ✅ 自动检查应用程序更新
- ✅ 增量更新支持
- ✅ 文件完整性验证
- ✅ 友好的用户界面
- ✅ 支持命令行参数
- ✅ 自动启动目标应用程序

### UpdateServer (服务器端)
- ✅ HTTP文件服务
- ✅ 版本管理
- ✅ 文件清单生成
- ✅ 管理界面
- ✅ 支持多应用程序更新

## 技术栈

- **.NET 6.0** - 核心框架
- **Windows Forms** - 客户端UI
- **ASP.NET Core** - 服务器端
- **Newtonsoft.Json** - JSON处理
- **HttpClient** - 网络通信

## 快速开始

### 环境要求

- .NET 6.0 Runtime
- Windows操作系统（客户端）
- 任何支持.NET 6的操作系统（服务器端）

### 编译项目

```bash
# 克隆项目
git clone https://github.com/YOUR_USERNAME/AutoUpdate.git
cd AutoUpdate

# 编译整个解决方案
dotnet build AutoUpdate.sln --configuration Release
```

### 运行服务器

```bash
cd UpdateServer
dotnet run
```

默认服务器将在 `http://localhost:5000` 启动

### 运行客户端更新器

```bash
cd FileUpdater/bin/Release/net6.0-windows
./FileUpdater.exe
```

## 配置说明

### FileUpdater配置 (FileUpdater.json)

```json
{
  "UpdateServerUrl": "http://localhost:5000",
  "TargetApplication": "YourApp.exe",
  "CheckInterval": 3600,
  "AutoStart": true
}
```

### UpdateServer配置 (UpdateServer.json)

```json
{
  "ServerPort": 5000,
  "UpdatePath": "./wwwroot",
  "AllowedOrigins": ["*"]
}
```

## 项目结构

```
AutoUpdate/
├── FileUpdater/           # 客户端更新器
│   ├── MainForm.cs       # 主界面
│   ├── UpdateManager.cs  # 更新逻辑
│   ├── HttpManager.cs    # 网络通信
│   └── ...
├── UpdateServer/         # 服务器端
│   ├── Program.cs        # 服务器启动
│   ├── wwwroot/         # 静态文件目录
│   └── ...
└── README.md
```

## 使用流程

1. **部署服务器**: 将UpdateServer部署到服务器上
2. **上传更新文件**: 将应用程序文件放到服务器的wwwroot目录
3. **配置客户端**: 设置正确的服务器URL
4. **分发客户端**: 将FileUpdater与目标应用程序一起分发

## 版本历史

- **v1.1** - 改用Newtonsoft.Json，修复绑定服务器IP的Bug
- **v1.0** - 初始版本完成

## 贡献

欢迎提交Issue和Pull Request来改进这个项目。

## 许可证

本项目采用MIT许可证，详见LICENSE文件。

## 联系方式

如有问题或建议，请通过GitHub Issues联系。
