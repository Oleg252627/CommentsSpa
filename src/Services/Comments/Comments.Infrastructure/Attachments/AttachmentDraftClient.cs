using System.Net;
using System.Net.Http.Json;
using Comments.Application.Comments.Interfaces;
using Comments.Application.Comments.Models;

namespace Comments.Infrastructure.Attachments;

public sealed class AttachmentDraftClient(HttpClient httpClient) : IAttachmentDraftClient
{
    public async Task<bool> ReserveAsync(Guid reservationId, IReadOnlyList<CommentAttachmentInput> drafts,
        CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsJsonAsync("/internal/attachment-drafts/reserve",
            new { reservationId, drafts }, cancellationToken);

        if (response.StatusCode is HttpStatusCode.Conflict or HttpStatusCode.BadRequest)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();

        return true;
    }

    public async Task ReleaseAsync(Guid reservationId, CancellationToken cancellationToken)
    {
        using var response = await httpClient.PostAsync($"/internal/attachment-drafts/{reservationId}/release",
            content: null, cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}