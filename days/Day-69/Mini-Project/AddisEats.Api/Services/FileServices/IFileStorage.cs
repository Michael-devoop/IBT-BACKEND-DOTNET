namespace AddisEats.Api.Services.FileServices;

public interface IFileStorage
{
   Task SaveAsync(Stream content, string filename, CancellationToken cancellationToken);
   
    Task<Stream?> OpenAsync(string filename, CancellationToken cancellationToken );
    Task<int> DeleteOrphanedFilesAsync(IReadOnlySet<string> referencedFiles, DateTime cutoffUtc, CancellationToken cancellationToken);

}

public interface IFileService
{
    Task SaveAsync(Stream content, string filename, CancellationToken cancellationToken);
    Task<Stream?> OpenAsync(string filename, CancellationToken cancellationToken);
}
