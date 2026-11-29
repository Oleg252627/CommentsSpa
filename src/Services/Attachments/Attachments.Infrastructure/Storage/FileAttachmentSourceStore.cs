using Attachments.Application.Interfaces;

namespace Attachments.Infrastructure.Storage;

public sealed class FileAttachmentSourceStore(string pendingDirectory) : IAttachmentSourceStore
{
    public async Task SaveAsync(Guid jobId, Stream source, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(pendingDirectory);

        var path = Path.Combine(pendingDirectory, $"{jobId:N}");
        var partialPath = path + ".part";

        try
        {
            await using (var destination = new FileStream(partialPath, FileMode.CreateNew, FileAccess.Write,
                             FileShare.None, bufferSize: 81920, useAsync: true))
            {
                await source.CopyToAsync(destination, cancellationToken);
            }

            File.Move(partialPath, path);
        }
        catch
        {
            File.Delete(partialPath);
            throw;
        }
    }
    
    public Stream OpenRead(Guid jobId) => File.OpenRead(Path.Combine(pendingDirectory, $"{jobId:N}"));

    public void Delete(Guid jobId) => File.Delete(Path.Combine(pendingDirectory, $"{jobId:N}"));
}