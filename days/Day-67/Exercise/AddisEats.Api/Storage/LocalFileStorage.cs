namespace AddisEats.Api.Storage;

public sealed class LocalFileStorage : IFileStorage
{
    private readonly string _root;

    public LocalFileStorage(IHostEnvironment environment)
    {
        _root = Path.Combine(environment.ContentRootPath, "..", "uploads");
        Directory.CreateDirectory(_root);
    }

    public async Task<string> SaveAsync(Stream content, string storedName, CancellationToken ct)
    {
        var path = GetPath(storedName);
        await using var destination = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(destination, ct);
        return storedName;
    }

    public Task<Stream?> OpenAsync(string storedName, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var path = GetPath(storedName);
        Stream? stream = File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read)
            : null;
        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string storedName, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var path = GetPath(storedName);
        if (File.Exists(path))
            File.Delete(path);
        return Task.CompletedTask;
    }

    private string GetPath(string storedName)
    {
        var root = Path.GetFullPath(_root) + Path.DirectorySeparatorChar;
        var fullPath = Path.GetFullPath(Path.Combine(_root, storedName));
        if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Invalid file reference.", nameof(storedName));
        return fullPath;
    }
}
