using Newtonsoft.Json;
using Microsoft.AspNetCore.StaticFiles;
using System.Security.Cryptography;
using System.Text;
using System.Net;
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
    // 根据BindAddress配置决定监听方式
    if (config.BindAddress == "0.0.0.0")
    {
        // 监听所有网络接口
        options.ListenAnyIP(config.ApiPort);
        options.ListenAnyIP(config.AdminPort);
    }
    else if (config.BindAddress == "localhost" || config.BindAddress == "127.0.0.1")
    {
        // 只监听本地
        options.ListenLocalhost(config.ApiPort);
        options.ListenLocalhost(config.AdminPort);
    }
    else
    {
        // 监听指定IP地址
        var ipAddress = System.Net.IPAddress.Parse(config.BindAddress);
        options.Listen(ipAddress, config.ApiPort);
        options.Listen(ipAddress, config.AdminPort);
    }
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
Console.WriteLine($"绑定地址: {config.BindAddress}");
Console.WriteLine($"API端口: {config.ApiPort}");
Console.WriteLine($"管理端口: {config.AdminPort}");
Console.WriteLine($"管理密码: {config.AdminPassword}");
Console.WriteLine();

// 根据绑定地址显示访问URL
var displayAddress = config.BindAddress == "0.0.0.0" ? "localhost" : config.BindAddress;
Console.WriteLine($"API访问地址: http://{displayAddress}:{config.ApiPort}");
Console.WriteLine($"管理界面: http://{displayAddress}:{config.AdminPort}");

if (config.BindAddress == "0.0.0.0")
{
    Console.WriteLine($"注意: 服务器绑定到所有网络接口 (0.0.0.0)");
    Console.WriteLine($"      也可通过局域网IP访问，例如: http://[您的IP]:{config.ApiPort}");
}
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
        var authRequest = JsonConvert.DeserializeObject<dynamic>(body);
        
        if (authRequest?.password != null)
        {
            var password = authRequest.password.ToString();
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
// API: 下载文件
app.MapGet("/api/files/{*fileName}", async (string fileName) =>
{
    try
    {
        if (config.Debug)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 收到文件下载请求: {fileName}");
        }
        
        // 防止路径遍历攻击，但保留相对路径结构
        // 移除危险的路径组件，但保留子目录结构
        fileName = fileName.Replace("..", "").Replace(":", "");
        
        // 规范化路径分隔符
        fileName = fileName.Replace('/', Path.DirectorySeparatorChar);
        
        if (config.Debug)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 处理后的文件名: {fileName}");
        }
        
        var filePath = Path.Combine(filesDirectory, fileName);
        
        if (config.Debug)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 完整文件路径: {filePath}");
        }
        
        // 确保文件路径在允许的目录内（防止路径遍历）
        var fullFilePath = Path.GetFullPath(filePath);
        var fullFilesDirectory = Path.GetFullPath(filesDirectory);
        if (!fullFilePath.StartsWith(fullFilesDirectory))
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 非法路径访问: {fileName}");
            return Results.BadRequest("非法路径访问");
        }
        
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 文件不存在: {fileName}");
            return Results.NotFound($"文件不存在: {fileName}");
        }

        if (config.Debug)
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] 下载文件: {fileName}");
        }
        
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
        
        // 检查是否应该排除此文件
        if (ShouldExcludeFile(relativePath, config.ExcludePatterns))
        {
            if (config.Debug)
            {
                Console.WriteLine($"排除文件: {relativePath}");
            }
            continue;
        }
        
        var md5 = CalculateMD5(file);
        manifest.files[relativePath] = md5;
    }

    var json = JsonConvert.SerializeObject(manifest, Formatting.Indented);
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

// 辅助方法：检查文件是否应该被排除
static bool ShouldExcludeFile(string relativePath, string[] excludePatterns)
{
    if (excludePatterns == null || excludePatterns.Length == 0)
        return false;

    foreach (var pattern in excludePatterns)
    {
        // 支持通配符匹配
        if (IsMatch(relativePath, pattern))
            return true;
    }

    return false;
}

// 辅助方法：通配符匹配
static bool IsMatch(string input, string pattern)
{
    // 简单的通配符实现，支持 * 和 ?
    // 将通配符模式转换为正则表达式
    var regexPattern = "^" + System.Text.RegularExpressions.Regex.Escape(pattern)
        .Replace("\\*", ".*")
        .Replace("\\?", ".") + "$";
    
    return System.Text.RegularExpressions.Regex.IsMatch(input, regexPattern, 
        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
}
