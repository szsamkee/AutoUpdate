using System.Text.Json;
using Microsoft.AspNetCore.StaticFiles;
using System.Security.Cryptography;
using System.Text;
using UpdateServer;

// 设置控制台编码为UTF-8
Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

// 解析命令行参数
var config = CommandLineParser.Parse(args);

if (config.ShowHelp)
{
    CommandLineParser.ShowHelp();
    return;
}

var builder = WebApplication.CreateBuilder(args);

// 添加服务
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 添加配置服务
builder.Services.AddSingleton(config);

// 配置Kestrel监听多个端口
builder.WebHost.ConfigureKestrel(options =>
{
    // API端口 - 用于客户端访问
    options.ListenLocalhost(config.ApiPort);
    // 管理端口 - 用于Web管理界面
    options.ListenLocalhost(config.AdminPort);
});

var app = builder.Build();

// 配置中间件
app.UseCors();

// 静态文件服务
app.UseStaticFiles();

// 端口区分中间件
app.Use(async (context, next) =>
{
    var port = context.Request.Host.Port;
    
    // 如果是管理端口的非认证请求，需要验证密码
    if (port == config.AdminPort && 
        !context.Request.Path.StartsWithSegments("/admin.html") && 
        !context.Request.Path.StartsWithSegments("/api/auth") &&
        context.Request.Path.StartsWithSegments("/api"))
    {
        if (!ValidatePassword(context))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }
    }
    
    await next();
});

// 静态文件服务
app.UseStaticFiles();

// 端口区分中间件
app.Use(async (context, next) =>
{
    var port = context.Request.Host.Port;
    
    // 如果是管理端口的非认证请求，需要验证密码
    if (port == config.AdminPort && 
        !context.Request.Path.StartsWithSegments("/admin.html") && 
        !context.Request.Path.StartsWithSegments("/api/auth") &&
        context.Request.Path.StartsWithSegments("/api"))
    {
        if (!ValidatePassword(context))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }
    }
    
    await next();
});

// 设置文件目录和清单路径
var filesDirectory = Path.IsPathRooted(config.FilesDirectory) 
    ? config.FilesDirectory 
    : Path.Combine(Directory.GetCurrentDirectory(), config.FilesDirectory);

var manifestPath = Path.IsPathRooted(config.ManifestFileName)
    ? config.ManifestFileName
    : Path.Combine(Directory.GetCurrentDirectory(), config.ManifestFileName);

// 确保目录存在
if (!Directory.Exists(filesDirectory))
{
    Directory.CreateDirectory(filesDirectory);
}

// 启动信息显示
Console.WriteLine("=".PadRight(60, '='));
Console.WriteLine("           文件自动更新服务器 v1.0");
Console.WriteLine("=".PadRight(60, '='));
Console.WriteLine($"文件目录: {filesDirectory}");
Console.WriteLine($"包含子目录: {(config.IncludeSubDirectories ? "是" : "否")}");
Console.WriteLine($"文件清单: {manifestPath}");
Console.WriteLine($"API端口: {config.ApiPort}");
Console.WriteLine($"管理端口: {config.AdminPort}");
Console.WriteLine($"管理密码: {config.AdminPassword}");
Console.WriteLine();
Console.WriteLine($"API访问地址: http://localhost:{config.ApiPort}");
Console.WriteLine($"管理界面: http://localhost:{config.AdminPort}");
Console.WriteLine();
Console.WriteLine("提示: 请记录管理密码，用于访问Web管理界面");
Console.WriteLine("按 Ctrl+C 停止服务器");
Console.WriteLine("=".PadRight(60, '='));
Console.WriteLine();

// 密码验证中间件
bool ValidatePassword(HttpContext context)
{
    var password = context.Request.Headers["X-Admin-Password"].FirstOrDefault();
    return password == config.AdminPassword;
}

// API: 密码验证
app.MapPost("/api/auth/verify", (HttpContext context) =>
{
    try
    {
        using var reader = new StreamReader(context.Request.Body);
        var body = reader.ReadToEndAsync().Result;
        var authRequest = JsonSerializer.Deserialize<JsonElement>(body);
        
        if (authRequest.TryGetProperty("password", out var passwordElement))
        {
            var password = passwordElement.GetString();
            if (password == config.AdminPassword)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 管理员登录成功");
                return Results.Ok(new { success = true, message = "认证成功" });
            }
        }
        
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 管理员登录失败 - 密码错误");
        return Results.Unauthorized();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 认证失败: {ex.Message}");
        return Results.BadRequest("认证请求格式错误");
    }
});

// API: 获取文件清单
app.MapGet("/api/manifest.json", async () =>
{
    try
    {
        if (!File.Exists(manifestPath))
        {
            // 如果清单不存在，自动生成
            Console.WriteLine("文件清单不存在，正在自动生成...");
            await GenerateManifest(filesDirectory, manifestPath);
        }

        var jsonContent = await File.ReadAllTextAsync(manifestPath);
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 请求文件清单");
        
        return Results.Content(jsonContent, "application/json; charset=utf-8");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"获取文件清单失败: {ex.Message}");
        return Results.Problem($"获取文件清单失败: {ex.Message}");
    }
});

// API: 下载文件
app.MapGet("/api/files/{fileName}", async (string fileName) =>
{
    try
    {
        // 防止路径遍历攻击
        fileName = Path.GetFileName(fileName);
        var filePath = Path.Combine(filesDirectory, fileName);
        
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 文件不存在: {fileName}");
            return Results.NotFound($"文件不存在: {fileName}");
        }

        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 下载文件: {fileName}");
        
        var fileBytes = await File.ReadAllBytesAsync(filePath);
        
        // 获取文件的MIME类型
        var provider = new FileExtensionContentTypeProvider();
        if (!provider.TryGetContentType(fileName, out var contentType))
        {
            contentType = "application/octet-stream";
        }
        
        return Results.File(fileBytes, contentType, fileName);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"下载文件失败 {fileName}: {ex.Message}");
        return Results.Problem($"下载文件失败: {ex.Message}");
    }
});

// 上传文件API - 只在管理端口可用
app.MapPost("/api/upload", async (IFormFile file, HttpContext context) =>
{
    try
    {
        if (file == null || file.Length == 0)
        {
            return Results.BadRequest("没有选择文件");
        }

        var fileName = Path.GetFileName(file.FileName);
        var filePath = Path.Combine(filesDirectory, fileName);
        
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }
        
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 上传文件: {fileName} ({file.Length} 字节)");
        
        // 重新生成文件清单
        await GenerateManifest(filesDirectory, manifestPath);
        
        return Results.Ok(new { message = "文件上传成功", fileName = fileName });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"上传文件失败: {ex.Message}");
        return Results.Problem($"上传文件失败: {ex.Message}");
    }
});

// 重新生成文件清单API - 只在管理端口可用
app.MapPost("/api/regenerate", async (HttpContext context) =>
{
    try
    {
        await GenerateManifest(filesDirectory, manifestPath);
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 重新生成文件清单");
        return Results.Ok(new { message = "文件清单重新生成成功" });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"重新生成文件清单失败: {ex.Message}");
        return Results.Problem($"重新生成文件清单失败: {ex.Message}");
    }
});

// 获取文件列表API - 只在管理端口可用
app.MapGet("/api/files", (HttpContext context) =>
{
    try
    {
        var searchOption = config.IncludeSubDirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        var files = Directory.GetFiles(filesDirectory, "*", searchOption)
            .Select(f => new
            {
                name = Path.GetRelativePath(filesDirectory, f),
                size = new FileInfo(f).Length,
                lastModified = new FileInfo(f).LastWriteTime
            })
            .ToArray();
            
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 请求文件列表 ({files.Length} 个文件)");
        return Results.Ok(files);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"获取文件列表失败: {ex.Message}");
        return Results.Problem($"获取文件列表失败: {ex.Message}");
    }
});

// 默认页面重定向到管理界面
app.MapGet("/", () => Results.Redirect("/admin.html"));

// 初始化：如果files目录为空，复制一些示例文件
await InitializeFiles(filesDirectory);

// 启动服务器
app.Run();

// 辅助方法：生成文件清单
async Task GenerateManifest(string directory, string manifestPath)
{
    var manifest = new
    {
        version = "1.0.0",
        timestamp = DateTime.UtcNow,
        files = new Dictionary<string, string>()
    };

    var searchOption = config.IncludeSubDirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
    var files = Directory.GetFiles(directory, "*", searchOption);
    
    foreach (var file in files)
    {
        var relativePath = Path.GetRelativePath(directory, file);
        var md5 = CalculateMD5(file);
        manifest.files[relativePath] = md5;
    }

    var jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    var json = JsonSerializer.Serialize(manifest, jsonOptions);
    await File.WriteAllTextAsync(manifestPath, json, System.Text.Encoding.UTF8);
    
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 文件清单已生成，包含 {manifest.files.Count} 个文件 (子目录: {(config.IncludeSubDirectories ? "包含" : "不包含")})");
}

// 辅助方法：计算MD5
string CalculateMD5(string filePath)
{
    using var md5 = MD5.Create();
    using var stream = File.OpenRead(filePath);
    var hash = md5.ComputeHash(stream);
    return BitConverter.ToString(hash).Replace("-", "").ToLower();
}

// 辅助方法：初始化示例文件
async Task InitializeFiles(string directory)
{
    var mainAppPath = Path.Combine(directory, "MainApp.exe");
    var configPath = Path.Combine(directory, "config.xml");
    var readmePath = Path.Combine(directory, "readme.txt");
    
    // 如果目录为空，创建一些示例文件
    if (Directory.GetFiles(directory).Length == 0)
    {
        Console.WriteLine("正在创建示例文件...");
        
        // 尝试从上级目录复制MainApp.exe
        var sourceMainApp = Path.Combine(Directory.GetCurrentDirectory(), "..", "MainApp", "bin", "Release", "net6.0-windows", "MainApp.exe");
        if (File.Exists(sourceMainApp))
        {
            File.Copy(sourceMainApp, mainAppPath);
            Console.WriteLine("✅ 复制 MainApp.exe");
        }
        else
        {
            // 创建一个虚拟的exe文件
            await File.WriteAllTextAsync(mainAppPath, "虚拟的EXE文件内容 - 用于测试");
            Console.WriteLine("✅ 创建虚拟 MainApp.exe");
        }
        
        // 创建配置文件
        await File.WriteAllTextAsync(configPath, @"<?xml version=""1.0"" encoding=""utf-8""?>
<configuration>
    <appSettings>
        <add key=""Version"" value=""1.0.0"" />
        <add key=""ServerUrl"" value=""http://localhost:5000"" />
    </appSettings>
</configuration>");
        Console.WriteLine("✅ 创建 config.xml");
        
        // 创建说明文件
        await File.WriteAllTextAsync(readmePath, @"文件更新服务器示例文件

这是一个用于测试文件更新功能的示例文件。

版本: 1.0.0
创建时间: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        Console.WriteLine("✅ 创建 readme.txt");
        
        // 生成初始文件清单
        await GenerateManifest(directory, manifestPath);
    }
}
