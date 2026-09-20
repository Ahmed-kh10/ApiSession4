using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : ApiBaseController
    {
        private readonly IWebHostEnvironment _environment;

        public AdminController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost("upload-image")]
        public async Task<ActionResult<string>> UploadImage(
            IFormFile file,
            CancellationToken ct)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No image was uploaded.");
            }

            var allowedExtensions = new[]
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".webp"
            };

            var extension = Path
                .GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                return BadRequest(
                    "Only JPG, JPEG, PNG and WEBP images are allowed.");
            }

            if (file.Length > 5 * 1024 * 1024)
            {
                return BadRequest(
                    "Image size cannot exceed 5MB.");
            }

            var uploadsFolder = Path.Combine(
                _environment.ContentRootPath,
                "Files",
                "images",
                "products");

            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{extension}";

            var filePath = Path.Combine(
                uploadsFolder,
                fileName);

            await using var stream = new FileStream(
                filePath,
                FileMode.Create);

            await file.CopyToAsync(stream, ct);

            // This value is stored in Product.PictureUrl
            return Ok($"images/products/{fileName}");
        }
    }
}

