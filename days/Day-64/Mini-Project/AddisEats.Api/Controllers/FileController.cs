using AddisEats.Api.DTOs;
using AddisEats.Api.Services.FileServices;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class FileController : ControllerBase
{
    private readonly IFileService _storage;
    public FileController(IFileService storage)
    {
        _storage = storage;
    }
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken cancellationToken)
    {

        if (file is null || file.Length == 0)
        {
            return BadRequest("please select a file .");
        }
        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest("File size exceeds the limit of 5 MB.");
        }
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var allowedExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".gif"
        };
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("Invalid file type. Only image files are allowed.");
        }

        var allowedContentTypes = new[]
        {
            "image/jpeg", "image/png", "image/gif"
        };
        if (!allowedContentTypes.Contains(file.ContentType))
        {
            return BadRequest("Invalid file type. Only image files are allowed.");
        }

        await using var stream = file.OpenReadStream();
        var header = new byte[12];

        var bytesRead = await stream.ReadAsync(header.AsMemory(), cancellationToken);

        var isValidImage = extension switch
        {
            ".jpg" or ".jpeg" =>
            bytesRead >= 3 &&
            header.Take(3).SequenceEqual(
                new byte[] { 0xFF, 0xD8, 0xFF }),
            ".png" =>
            bytesRead >= 4 &&
            header.Take(4).SequenceEqual(
                new byte[] { 0x89, 0x50, 0x4E, 0x47 }),
            ".gif" =>
            bytesRead >= 6 &&
            header.Take(6).SequenceEqual(
                new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 }) ||
                header.Take(6).SequenceEqual(
                    new byte[] { 0x47, 0x49, 0x46, 0x38, 0x37, 0x61 }),
            _ => false

        };

        if (!isValidImage)
        {
            return BadRequest("Invalid file content. The file does not match the expected image format.");
        }

        var storedFileName = $"{Guid.NewGuid():N}{extension}";

        stream.Position = 0;

        await _storage.SaveAsync(stream, storedFileName, cancellationToken);
        var response = new UploadFileResponseDTO
        {
            FileName = storedFileName
        };
        return CreatedAtAction(nameof(GetFile), new { filename = storedFileName }, response);

    }

    [HttpGet("{filename}")]
    public async Task<IActionResult> GetFile(string filename, CancellationToken cancellationToken)
    {

        var extension = Path.GetExtension(filename).ToLowerInvariant();
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };

        var nameWithoutExtension = Path.GetFileNameWithoutExtension(filename);

        if (!Guid.TryParseExact(nameWithoutExtension, "N", out _) ||
            !allowedExtensions.Contains(extension))

        {
            return BadRequest("Invalid file reference.");
        }

        var stream = await _storage.OpenAsync(filename, cancellationToken);
        if (stream is null)
        {
            return NotFound();
        }
        var contentType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            _ => "application/octet-stream"
        };
        Response.Headers.CacheControl = "public,max-age=31536000";

        return File(stream, contentType);
    }


}