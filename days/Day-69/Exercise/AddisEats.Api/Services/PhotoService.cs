using AddisEats.Api.Common;
using AddisEats.Api.Storage;

namespace AddisEats.Api.Services;

public sealed record UploadedPhoto(string StoredName, string OriginalName);

public sealed class PhotoService
{
    private const long MaximumFileSize = 5 * 1024 * 1024;
    private static readonly Dictionary<string, (string ContentType, byte[] Signature)> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = ("image/jpeg", [0xFF, 0xD8, 0xFF]),
        [".jpeg"] = ("image/jpeg", [0xFF, 0xD8, 0xFF]),
        [".png"] = ("image/png", [0x89, 0x50, 0x4E, 0x47]),
        [".webp"] = ("image/webp", [0x52, 0x49, 0x46, 0x46])
    };

    private readonly IFileStorage _storage;

    public PhotoService(IFileStorage storage)
    {
        _storage = storage;
    }

    public async Task<Result<UploadedPhoto>> SaveAsync(IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0)
            return Result<UploadedPhoto>.Fail("FILE_EMPTY", "The file is empty.", 400);
        if (file.Length > MaximumFileSize)
            return Result<UploadedPhoto>.Fail("FILE_TOO_LARGE", "Maximum size is 5 MB.", 400);

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedTypes.TryGetValue(extension, out var allowed))
            return Result<UploadedPhoto>.Fail("FILE_TYPE_NOT_ALLOWED", "Only JPEG, PNG and WebP images are accepted.", 400);
        if (!string.Equals(file.ContentType, allowed.ContentType, StringComparison.OrdinalIgnoreCase))
            return Result<UploadedPhoto>.Fail("CONTENT_TYPE_NOT_ALLOWED", "The declared content type does not match the file extension.", 400);

        await using var stream = file.OpenReadStream();
        var header = new byte[12];
        var bytesRead = 0;
        while (bytesRead < header.Length)
        {
            var read = await stream.ReadAsync(header.AsMemory(bytesRead), ct);
            if (read == 0)
                break;
            bytesRead += read;
        }
        stream.Position = 0;

        var signatureMatches = extension == ".webp"
            ? bytesRead >= 12
                && header.AsSpan(0, 4).SequenceEqual(allowed.Signature)
                && header.AsSpan(8, 4).SequenceEqual("WEBP"u8)
            : bytesRead >= allowed.Signature.Length
                && header.AsSpan(0, allowed.Signature.Length).SequenceEqual(allowed.Signature);
        if (!signatureMatches)
            return Result<UploadedPhoto>.Fail("FILE_SIGNATURE_INVALID", "The file contents are not a supported image.", 400);

        var storedName = $"{Guid.NewGuid():N}{extension}";
        await _storage.SaveAsync(stream, storedName, ct);
        return Result<UploadedPhoto>.Ok(new UploadedPhoto(storedName, Path.GetFileName(file.FileName)));
    }

    public Task<Stream?> OpenAsync(string storedName, CancellationToken ct)
        => _storage.OpenAsync(storedName, ct);

    public Task DeleteAsync(string? storedName, CancellationToken ct)
        => string.IsNullOrEmpty(storedName) ? Task.CompletedTask : _storage.DeleteAsync(storedName, ct);
}
