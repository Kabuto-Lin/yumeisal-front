using KSIKernel_Core;
using Microsoft.AspNetCore.Hosting; // 必須加入這個引用
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace yumeisal.Controllers
{
    // 建議補上 Route 屬性，確保路由正確
    [Route("api/[controller]/[action]")]
    public class UploadController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        // 注入環境設定，為了取得正確的伺服器路徑
        public UploadController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            MyLogger myLogger = new MyLogger(LoggerType.SYSTEM, "Upload");
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("未接收到檔案 (File is null)");
                }

                List<string> l_result = new List<string>();

                // 1. 使用 ContentRootPath 取得專案根目錄，確保路徑正確
                var l_root = Path.Combine(_env.ContentRootPath, "zTmpUp");

                // 2. 檢查並建立資料夾 
                if (!Directory.Exists(l_root))
                {
                    Directory.CreateDirectory(l_root);
                }

                var tempFileName = Path.GetRandomFileName(); // 隨機檔名
                // 為了保留副檔名(jpg/png)
                // var tempFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

                var filePath = Path.Combine(l_root, tempFileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await file.CopyToAsync(stream);
                }

                myLogger.WriteLog(LogType.Info, string.Format("[UploadFile][原始名稱:{0}][存檔名稱:{1}]", file.FileName, tempFileName));
                l_result.Add(tempFileName);

                return Ok(l_result);
            }
            catch (Exception ex)
            {
                // 3. 回傳真正的錯誤訊息，方便除錯
                myLogger.WriteLog(LogType.Error, "[UploadFile Error] " + ex.ToString());
                return BadRequest("上傳失敗：" + ex.Message);
            }
        }
    }
}