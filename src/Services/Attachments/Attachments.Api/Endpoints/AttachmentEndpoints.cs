using System.Security.Cryptography;
using Attachments.Application.Interfaces;
using Attachments.Application.Models;
using Attachments.Application.Services;
using Attachments.Contracts.Requests;

namespace Attachments.Api.Endpoints;

public static class AttachmentEndpoints
{
    public static void MapAttachmentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/attachments", UploadAsync);
        endpoints.MapGet("/api/attachments/jobs/{jobId:guid}", GetJobAsync);
        endpoints.MapGet("/api/attachments/{attachmentId:guid}", GetAttachmentAsync);
        endpoints.MapDelete("/api/attachments/{attachmentId:guid}", DeleteDraftAsync);
        endpoints.MapPost("/internal/attachment-drafts/reserve", ReserveDraftsAsync);
        endpoints.MapGet("/api/attachments/metadata", GetMetadataAsync);
        endpoints.MapPost("/internal/attachment-drafts/{reservationId:guid}/release", ReleaseDraftsAsync);
    }

    private static async Task<IResult> UploadAsync(HttpRequest request, IAttachmentUploadService service,
        CancellationToken cancellationToken)
    {
        if (request.Headers["X-Requested-With"] != "XMLHttpRequest")
        {
            return TypedResults.BadRequest("Missing upload request header.");
        }

        if (!request.HasFormContentType)
        {
            return TypedResults.BadRequest("Send a multipart form with a file.");
        }

        var form = await request.ReadFormAsync(cancellationToken);
        var file = form.Files.GetFile("file");

        if (form.Files.Count != 1 || file is null || file.Length == 0)
        {
            return TypedResults.BadRequest("Select one non-empty file.");
        }

        var fileName = Path.GetFileName(file.FileName.Replace('\\', '/'));

        await using var source = file.OpenReadStream();
        var result = await service.UploadAsync(source, fileName, cancellationToken);

        return TypedResults.Accepted($"/api/attachments/jobs/{result.JobId}", result);
    }

    private static async Task<IResult> GetJobAsync(Guid jobId, IAttachmentJobStatusStore statusStore,
        HttpContext httpContext)
    {
        httpContext.Response.Headers.CacheControl = "no-store";

        var status = await statusStore.GetAsync(jobId);

        if (status is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(status);
    }

    private static async Task<IResult> GetAttachmentAsync(Guid attachmentId, IAttachmentRepository repository,
        HttpContext httpContext, CancellationToken cancellationToken)
    {
        var attachment = await repository.GetAsync(attachmentId, cancellationToken);

        if (attachment is null)
        {
            return TypedResults.NotFound();
        }

        httpContext.Response.Headers["X-Content-Type-Options"] = "nosniff";

        return TypedResults.File(attachment.Content, attachment.ContentType);
    }

    private static async Task<IResult> DeleteDraftAsync(Guid attachmentId, HttpRequest request,
        IAttachmentRepository repository, CancellationToken cancellationToken)
    {
        var token = request.Headers["X-Attachment-Draft-Token"].ToString();

        if (token.Length != 64)
        {
            return TypedResults.BadRequest("Invalid attachment draft token.");
        }

        byte[] tokenBytes;

        try
        {
            tokenBytes = Convert.FromHexString(token);
        }
        catch (FormatException)
        {
            return TypedResults.BadRequest("Invalid attachment draft token.");
        }

        var tokenHash = Convert.ToHexString(SHA256.HashData(tokenBytes));

        var deleted = await repository.DeleteDraftAsync(
            attachmentId, tokenHash, cancellationToken);

        return deleted
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }

    private static async Task<IResult> ReserveDraftsAsync(ReserveDraftsRequest request,
        IAttachmentRepository repository, CancellationToken cancellationToken)
    {
        if (request.ReservationId == Guid.Empty)
        {
            return TypedResults.BadRequest("Reservation ID is required.");
        }

        var drafts = new List<AttachmentDraftKey>();

        foreach (var draft in request.Drafts)
        {
            if (draft.AttachmentId == Guid.Empty || draft.DraftToken?.Length != 64)
            {
                return TypedResults.BadRequest("Invalid attachment draft.");
            }

            try
            {
                var tokenBytes = Convert.FromHexString(draft.DraftToken);
                var tokenHash = Convert.ToHexString(SHA256.HashData(tokenBytes));

                drafts.Add(new AttachmentDraftKey(draft.AttachmentId, tokenHash));
            }
            catch (FormatException)
            {
                return TypedResults.BadRequest("Invalid attachment draft token.");
            }
        }

        var reserved = await repository.ReserveDraftsAsync(request.ReservationId, drafts, cancellationToken);

        return reserved
            ? TypedResults.NoContent()
            : TypedResults.Conflict("One or more attachments are unavailable.");
    }

    private static async Task<IResult> GetMetadataAsync(Guid[] ids, IAttachmentRepository repository,
        CancellationToken cancellationToken)
    {
        var attachments = await repository.GetMetadataAsync(ids, cancellationToken);

        return TypedResults.Ok(attachments);
    }

    private static async Task<IResult> ReleaseDraftsAsync(Guid reservationId, IAttachmentRepository repository,
        CancellationToken cancellationToken)
    {
        await repository.ReleaseDraftsAsync(reservationId, cancellationToken);
        
        return TypedResults.NoContent();
    }
}