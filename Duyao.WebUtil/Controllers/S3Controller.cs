using Amazon.S3;
using Amazon.S3.Model;
using System.Net;
using Duyao.ApiBase;
using Duyao.WebUtil.Entity;
using Microsoft.AspNetCore.Mvc;

namespace Duyao.WebUtil.Controllers;

[ApiController]
[Route("[controller]")]
public class S3Controller : CustomBaseController
{
    private readonly ILogger<S3Controller> _logger;
    private readonly IConfiguration _configuration;

    public S3Controller(
        ILogger<S3Controller> logger
        , IConfiguration opt
    )
    {
        _logger = logger;
        _configuration = opt;
    }

    [HttpGet("")]
    public Task<IActionResult> S3Version()
    {
        return GetVersion("S3 Presign");
    }

    private string? ExtractS3KeyFromPath(string? fullPath, string configName)
    {
        // fullPath 示例: /api/s3/wsb/MyFolder/MyFile.txt
        // 需要提取: MyFolder/MyFile.txt

        var prefix = $"/api/s3/{configName}/";

        if (fullPath?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ?? false)
        {
            // 使用 OrdinalIgnoreCase 匹配前缀，但保留后续部分的原始大小写
            var key = fullPath.Substring(prefix.Length);
            return Uri.UnescapeDataString(key); // 处理 URL 编码
        }

        return fullPath;
    }

    [HttpPost("{name}")]
    public Task<IActionResult> GetConfig(string name)
    {
        var s3ConfigList = _configuration.GetSection("S3List").Get<List<S3Config>>();
        var s3Config = s3ConfigList?.FirstOrDefault(x => x.Name == name);
        return Task.FromResult<IActionResult>(Ok(s3Config?.Bkt));
    }

    [HttpGet("{name}/{**path}")]
    [HttpHead("{name}/{**path}")]
    public async Task<IActionResult> DefaultRoot(string name, string path)
    {
        var fullPath = HttpContext.Request.Path.Value;

        var s3KeyFromPath = ExtractS3KeyFromPath(fullPath, name);
        var prefix = $"/s3/{name}";
        var resultPath = "/";
        if (s3KeyFromPath?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ?? false)
        {
            resultPath = s3KeyFromPath.Remove(0, prefix.Length);
        }

        var s3ConfigList = _configuration.GetSection("S3List").Get<List<S3Config>>();
        var s3Config = s3ConfigList?.FirstOrDefault(x => x.Name == name);
        if (s3Config == null)
        {
            _logger.LogInformation($"s3={name},not found");
            return Ok(new ApiResponse
            {
                Ok = false,
                Message = "NotFound"
            });
        }

        if (string.IsNullOrEmpty(resultPath.TrimStart('/')))
        {
            return Ok(new ApiResponse
            {
                Ok = false,
                Message = "NotFound"
            });
        }

        if (!string.IsNullOrEmpty(s3Config.PathPrefix)
            && !resultPath.StartsWith(s3Config.PathPrefix)
           )
        {
            return Ok(new ApiResponse
            {
                Ok = false,
                Message = "Forbidden Path"
            });
            
        }

        var config = new AmazonS3Config
        {
            ServiceURL = s3Config.Url,
            ForcePathStyle = true
        };

        using var client = new AmazonS3Client(s3Config.Key, s3Config.Secret, config);
        var testFile = new GetObjectMetadataRequest
        {
            BucketName = s3Config.Bkt,
            Key = resultPath.TrimStart('/'),
        };
        try
        {
            var testResp = await client.GetObjectMetadataAsync(testFile);
            if (testResp.ContentLength == 0)
            {
                return Ok(new ApiResponse
                {
                    Ok = false,
                    Message = "Forbidden"
                });
            }
        }
        catch
        {
            return Ok(new ApiResponse
            {
                Ok = false,
                Message = "Forbidden"
            });
        }

        _logger.LogInformation($"s3={name},path={resultPath}");
        var request = new GetPreSignedUrlRequest
        {
            BucketName = s3Config.Bkt,
            Key = resultPath.TrimStart('/'),
            Expires = DateTime.UtcNow.AddSeconds(300),
            Verb = HttpVerb.GET
        };

        var url = await client.GetPreSignedURLAsync(request);
        _logger.LogInformation(url);

        // Redirect 配置为 0 时走代理流式转发，否则 302 重定向
        if (s3Config.Redirect == "0")
        {
            return await ProxyFileAsync(url);
        }

        return Redirect(url);
    }

    private static readonly HttpClient ProxyHttpClient = new(new SocketsHttpHandler
    {
        UseProxy = false,
        AllowAutoRedirect = true,
        AutomaticDecompression = DecompressionMethods.None // 保持原始流，避免解压占用内存
    })
    {
        Timeout = Timeout.InfiniteTimeSpan // 大文件下载可能很久，不设超时，用 RequestAborted 控制取消
    };

    /// <summary>
    /// 流式代理 S3 预签名 URL 的文件内容（类似 nodejs fetch 后 pipe），不缓冲整个文件到内存
    /// </summary>
    private async Task<IActionResult> ProxyFileAsync(string url)
    {
        try
        {
            // ResponseHeadersRead: 拿到响应头即返回，body 按需流式读取
            using var resp = await ProxyHttpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead);
            if (!resp.IsSuccessStatusCode)
            {
                return Ok(new ApiResponse
                {
                    Ok = false,
                    Message = "Forbidden"
                });
            }

            // 大文件必须分块传输
            var contentType = resp.Content.Headers.ContentType?.ToString() 
                              ?? "application/octet-stream";
            Response.StatusCode = (int)resp.StatusCode;
            Response.ContentType = contentType;

            if (resp.Content.Headers.ContentLength is { } len)
            {
                Response.ContentLength = len;
            }
            else if (resp.Headers.TryGetValues("Transfer-Encoding", out _))
            {
                Response.Headers["Transfer-Encoding"] = "chunked";
            }

            if (resp.Content.Headers.ContentRange != null)
            {
                Response.Headers["Content-Range"] = resp.Content.Headers.ContentRange.ToString();
            }

            // 8KB 缓冲区逐块拷贝，内存占用恒定
            await using var src = await resp.Content.ReadAsStreamAsync();
            await src.CopyToAsync(Response.Body, 81920, HttpContext.RequestAborted);
            await Response.Body.FlushAsync(HttpContext.RequestAborted);
            return new EmptyResult();
        }
        catch (OperationCanceledException)
        {
            // 客户端中断下载
            return new EmptyResult();
        }
    }
}