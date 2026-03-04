using Microsoft.AspNetCore.Mvc;
using IngestionEngine.Api.Models;
using IngestionEngine.Api.Services;

namespace IngestionEngine.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UploadController : ControllerBase
    {
        private readonly IFileStorage _fileStorage;

        public UploadController(IFileStorage fileStorage)
        {
            _fileStorage = fileStorage;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] FileUpload file)
        {
            if (file?.File == null || file.File.Length == 0)
                return BadRequest("No file uploaded");

            if (!file.File.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only CSV files are allowed");

            try
            {
                using (var stream = file.File.OpenReadStream())
                {
                    string savedPath = await _fileStorage.SaveFileAsync(stream, file.File.FileName);
                    return Ok(new
                    {
                        success = true,
                        filePath = savedPath,
                        fileName = file.File.FileName,
                        message = "File uploaded successfully"
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, error = ex.Message });
            }
        }
    }
}
