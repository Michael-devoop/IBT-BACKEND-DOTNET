namespace AddisEats.Api.Services.FileServices;

public class FileStorage : IFileStorage, IFileService
{
    private readonly string _uploadFolder;

    public FileStorage(IWebHostEnvironment environment)
    {
        _uploadFolder = Path.Combine(environment.ContentRootPath, "Uploads");
        Directory.CreateDirectory(_uploadFolder);
    }

    public async Task SaveAsync(Stream content, string filename, CancellationToken cancellationToken)
    {
        var filePath = Path.Combine(_uploadFolder, filename);
        await using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        await content.CopyToAsync(fileStream, cancellationToken);
    }

    public Task<Stream?> OpenAsync(string filename, CancellationToken cancellationToken)
    {
        var filePath = Path.Combine(_uploadFolder, filename);
        if (!File.Exists(filePath))
        {
            return Task.FromResult<Stream?>(null);
        }
        Stream stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        return Task.FromResult<Stream?>(stream);
    }

    public Task<int> DeleteOrphanedFilesAsync(IReadOnlySet<string> referencedFiles, DateTime cutoffUtc, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var removed = 0;
        foreach (var filePath in Directory.EnumerateFiles(_uploadFolder))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var fileName = Path.GetFileName(filePath);
            if (!referencedFiles.Contains(fileName) && File.GetLastWriteTimeUtc(filePath) < cutoffUtc)
            {
                File.Delete(filePath);
                removed++;
            }
        }

        return Task.FromResult(removed);
    }
}