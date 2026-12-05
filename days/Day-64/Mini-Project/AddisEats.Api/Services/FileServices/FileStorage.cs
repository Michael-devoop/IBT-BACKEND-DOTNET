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
}