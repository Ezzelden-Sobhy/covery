using Application.Service.Helpers;
using Data.Service;
using IoC.Services.Filters;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IoC
{
    [Produces("application/json")]
    [Route("api/Uploader/[action]")]
    public class UploaderController : Controller
    {
        private IWebHostEnvironment _environment;

        public UploaderController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }


        [HttpPost]
        [RequestSizeLimit(10L * 1024L * 1024L * 1024L)]
        [RequestFormLimits(MultipartBodyLengthLimit = 10L * 1024L * 1024L * 1024L)]
        public async Task<IActionResult> Upload(IFormFile file, string? size = null)
        {
            try
            {

                var keyFile = Guid.NewGuid().ToString().Replace("-", "");
                var fileName = keyFile + Path.GetExtension(file.FileName);

                var resizeFileName = keyFile + Path.GetExtension(file.FileName);
                if (!string.IsNullOrWhiteSpace(size))
                    size += "/";
                var result = await HelperMethods.PutObject(file, Config.AWSImagePath + size + fileName, Config.AWSBucketAssets);
                if (result)
                {
                    Uploader upload = new Uploader();

                    var _link = Config.AWSImagePath + resizeFileName;
                    var _tempLink = Config.AWSImagePath + size + fileName;

                    upload.link = _link;
                    upload.tempLink = _tempLink;

                    if (string.IsNullOrWhiteSpace(upload.tempLink))
                    {
                        upload.tempLink = upload.link;
                    }
                    return Json(upload);
                }
                else
                {
                    return Json(new { error = "error" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { ex });
            }

        }

        [HttpPost]
        [TypeFilter(typeof(AllowedExtensionsFilterAttribute), Arguments = new object[] { new string[] { ".png", ".jpg", ".jpeg", ".webp", ".pdf", ".bmp", ".svg", ".gif", ".psd", ".doc", ".docx", ".xls", ".xlsx", ".csv" } })]
        [RequestSizeLimit(10L * 1024L * 1024L * 1024L)]
        [RequestFormLimits(MultipartBodyLengthLimit = 10L * 1024L * 1024L * 1024L)]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            try
            {
                var fileName = Guid.NewGuid().ToString().Replace("-", "") + Path.GetExtension(file.FileName);
                var result = await HelperMethods.PutObject(file, Config.AWSFilePath + fileName, Config.AWSBucketAssets);
                if (result)
                {
                    var _link = Config.AWSFilePath + fileName;
                    Uploader upload = new Uploader();
                    upload.ex = Path.GetExtension(_link);
                    upload.link = _link;
                    if (string.IsNullOrWhiteSpace(upload.tempLink))
                    {
                        upload.tempLink = upload.link;
                    }
                    return Json(upload);
                }
                else
                {
                    return Json(new { error = "error" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { ex });
            }

        }


















        //[HttpPost("/api/Uploader/Upload")]
        //[Produces("application/json")]
        //[TypeFilter(typeof(AllowedExtensionsFilterAttribute), Arguments = new object[] { new string[] { ".webp", ".jpeg", ".jpg", ".png" } })]
        //[RequestSizeLimit(10L * 1024L * 1024L * 1024L)]
        //[RequestFormLimits(MultipartBodyLengthLimit = 10L * 1024L * 1024L * 1024L)]
        //public async Task<JsonResult> Upload(IFormFile file)
        //{
        //    string imagePath = "uploads/images";

        //    string originalFileName = Path.GetFileName(file.FileName);
        //    FileInfo fi = new FileInfo(file.FileName);
        //    var date = DateTime.Now.ToString("hhmmssffffff");
        //    var uploads = Path.Combine(_environment.WebRootPath, imagePath);
        //    var setFilename = "Image" + date + originalFileName.ToSlug() + fi.Extension;
        //    var filePath = Path.Combine(uploads, setFilename);
        //    FileStream fileStream = new FileStream(filePath,
        //    FileMode.OpenOrCreate,
        //    FileAccess.ReadWrite,
        //    FileShare.None);
        //    await file.CopyToAsync(fileStream);
        //    try
        //    {
        //        await fileStream.DisposeAsync();
        //        fileStream.Close();
        //        Uploader upload = new Uploader();

        //        upload.link = imagePath + "/" + setFilename;
        //        return Json(upload);
        //    }
        //    catch (Exception e)
        //    {
        //        return Json(e);
        //    }
        //}



        //[HttpPost]
        //[TypeFilter(typeof(AllowedExtensionsFilterAttribute), Arguments = new object[] { new string[] { ".webp", ".jpeg", ".jpg", ".csv", ".xlsx", ".xls", ".psd", ".doc", ".docx", ".png", ".pdf", ".bmp", ".svg", ".gif" } })]
        //[RequestSizeLimit(10L * 1024L * 1024L * 1024L)]
        //[RequestFormLimits(MultipartBodyLengthLimit = 10L * 1024L * 1024L * 1024L)]
        //public async Task<IActionResult> UploadFile(IFormFile file)
        //{
        //    string filePath = "uploads/files";
        //    FileInfo fi = new FileInfo(file.FileName);

        //    string originalFileName = Path.GetFileName(file.FileName);
        //    var date = DateTime.Now.ToString("hhmmssffffff");
        //    var uploads = Path.Combine(_environment.WebRootPath, filePath);
        //    var setFilename = "File" + date + originalFileName.ToSlug() + fi.Extension;
        //    var setFilePath = Path.Combine(uploads, setFilename);

        //    if (file.Length > 0)
        //    {

        //        using (var stream = new FileStream(setFilePath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
        //        {
        //            await file.CopyToAsync(stream);
        //            await stream.DisposeAsync();
        //            stream.Close();
        //        }
        //    }

        //    try
        //    {
        //        Uploader upload = new Uploader();
        //        upload.ex = Path.GetExtension(originalFileName);
        //        upload.link =  filePath + "/" + setFilename;
        //        return Json(upload);
        //    }
        //    catch (Exception e)
        //    {
        //        return Json(e);
        //    }
        //}




    }

    public class Uploader
    {
        public string? link { get; set; }
        public string? tempLink { get; set; }
        public string? ex { get; set; }
    }
}
