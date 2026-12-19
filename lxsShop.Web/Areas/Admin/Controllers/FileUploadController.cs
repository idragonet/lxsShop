using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FineUICore;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;

namespace lxsShop.Web.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize]
    public class FileUploadController : Controller
    {
        private static readonly HashSet<string> AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp"
        };

        private const long MaxUploadSizeBytes = 10 * 1024 * 1024;

        private readonly IHostEnvironment hostingEnv;

        public FileUploadController(IHostEnvironment env)
        {
            hostingEnv = env;
        }

        [HttpPost]
        public async Task UeditorUpload([FromForm] IFormCollection formData)
        {
            var files = formData?.Files;
            long size = files?.Sum(f => f.Length) ?? 0;

            Response.ContentType = "text/plain; charset=utf-8";

            if (files == null || files.Count == 0 || size <= 0)
            {
                await Response.WriteAsync(JsonSerializer.Serialize(new { state = "请选择上传文件" }));
                return;
            }

            var file = files[0];
            if (file.Length <= 0 || file.Length > MaxUploadSizeBytes)
            {
                await Response.WriteAsync(JsonSerializer.Serialize(new { state = "文件大小超出限制" }));
                return;
            }

            string fileExt = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(fileExt) || !AllowedExtensions.Contains(fileExt))
            {
                await Response.WriteAsync(JsonSerializer.Serialize(new { state = "不允许的文件类型" }));
                return;
            }

            string monthFolder = DateTime.Now.ToString("yyyyMM");
            string fileDir = Path.Combine(PageContext.MapWebPath("~/uploads/"), monthFolder);
            if (!Directory.Exists(fileDir))
            {
                Directory.CreateDirectory(fileDir);
            }

            string safeFileExt = fileExt.ToLowerInvariant();
            string newFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + Guid.NewGuid().ToString("N").Substring(0, 8) + safeFileExt;
            string filePath = Path.Combine(fileDir, newFileName);
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }

            string url = "/uploads/" + monthFolder + "/" + newFileName;
            var payload = new
            {
                state = "SUCCESS",
                url,
                originalName = Path.GetFileName(file.FileName),
                name = newFileName,
                size = file.Length,
                type = safeFileExt
            };

            await Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }
}