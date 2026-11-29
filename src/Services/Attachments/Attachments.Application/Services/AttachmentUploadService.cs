using System.Security.Cryptography;
using Attachments.Application.Interfaces;
using Attachments.Application.Models;

namespace Attachments.Application.Services;

public sealed class AttachmentUploadService(IAttachmentSourceStore sourceStore, IAttachmentJobQueue jobQueue, IAttachmentJobStatusStore statusStore)
    : IAttachmentUploadService
{
    public async Task<AttachmentUploadResult> UploadAsync(Stream source, string fileName, CancellationToken cancellationToken)
    {
        var jobId = Guid.NewGuid();
        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        var draftToken = Convert.ToHexString(tokenBytes);
        var tokenHash = Convert.ToHexString(SHA256.HashData(tokenBytes));

        await sourceStore.SaveAsync(jobId, source, cancellationToken);
        await statusStore.SetAsync(jobId, new AttachmentJobStatus("Queued"));
        await jobQueue.EnqueueAsync(jobId, fileName, tokenHash, cancellationToken);

        return new AttachmentUploadResult(jobId, draftToken);
    }
}