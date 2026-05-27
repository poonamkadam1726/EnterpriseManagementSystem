using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        //Upload Image to wwwroot folder
        [HttpPost("UploadImage")]
        public async Task<IActionResult> UploadImages(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            var folderpath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images");
            if (!Directory.Exists(folderpath))
            {
                Directory.CreateDirectory(folderpath);
            }

            var filepath = Path.Combine(folderpath, file.FileName);
            using (var stream = new FileStream(filepath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new
            {
                Message = "Image uploaded successfully",
                FileName = file.FileName
            });
        }
        //Image Download API
        [HttpGet("DownloadImage/{fileName}")]
        public async Task<IActionResult> DownloadImage(string fileName)
        {
            var folderpath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Images");
            var filepath = Path.Combine(folderpath, fileName);
            if (!System.IO.File.Exists(filepath))
            {
                return NotFound("File not found.");
            }
            var fileBytes = System.IO.File.ReadAllBytes(filepath);
            return File(fileBytes, "image/jpeg", fileName);
        }
    }

}