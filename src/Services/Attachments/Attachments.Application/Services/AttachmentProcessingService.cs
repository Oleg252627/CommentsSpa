using Attachments.Application.Interfaces;
using Attachments.Application.Models;
using Attachments.Domain.Entities;

namespace Attachments.Application.Services;

public sealed class AttachmentProcessingService(
    IAttachmentSourceStore sourceStore,
    IAttachmentJobStatusStore statusStore,
    IAttachmentImageProcessor imageProcessor,
    IAttachmentRepository repository) : IAttachmentProcessingService
{
    private const int MaxImageWidth = 320;
    private const int MaxImageHeight = 240;
    private const int MaxTextBytes = 100 * 1024;

    public async Task ProcessAsync(Guid jobId, string fileName, string? draftTokenHash, CancellationToken cancellationToken)
    {
        var isText = string.Equals(Path.GetExtension(fileName), ".txt", StringComparison.OrdinalIgnoreCase);

        var totalSteps = isText ? 2 : 5;
        var completedSteps = 0;

        async Task ReportProgress(string stage, int completed)
        {
            completedSteps = completed;
            await statusStore.SetAsync(jobId, new AttachmentJobStatus("Processing", stage, completed, totalSteps));
        }

        if (!await repository.ExistsAsync(jobId, cancellationToken))
        {
            await ReportProgress("Validating", 0);

            Attachment attachment;

            try
            {
                await using var source = sourceStore.OpenRead(jobId);

                if (isText)
                {
                    if (source.Length > MaxTextBytes)
                    {
                        throw new InvalidDataException("TXT files must be 100 KB or smaller.");
                    }

                    await ReportProgress("Saving", 1);

                    using var buffer = new MemoryStream();
                    await source.CopyToAsync(buffer, cancellationToken);

                    attachment = new Attachment
                    {
                        Id = jobId,
                        FileName = fileName,
                        ContentType = "text/plain",
                        Content = buffer.ToArray()
                    };
                }
                else
                {
                    var image = await imageProcessor.ProcessAsync(source, MaxImageWidth, MaxImageHeight, ReportProgress,
                        cancellationToken);

                    attachment = new Attachment
                    {
                        Id = jobId,
                        FileName = fileName,
                        ContentType = image.ContentType,
                        Content = image.Content
                    };
                }
            }
            catch (InvalidDataException exception)
            {
                await statusStore.SetAsync(jobId,
                    new AttachmentJobStatus("Failed", CompletedSteps: completedSteps, TotalSteps: totalSteps,
                        Error: exception.Message));

                sourceStore.Delete(jobId);
                return;
            }

            await repository.SaveAsync(attachment, draftTokenHash, cancellationToken);
        }

        await statusStore.SetAsync(jobId,
            new AttachmentJobStatus("Ready", CompletedSteps: totalSteps, TotalSteps: totalSteps, AttachmentId: jobId));

        sourceStore.Delete(jobId);
    }
}