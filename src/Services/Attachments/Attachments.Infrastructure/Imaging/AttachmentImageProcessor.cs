using Attachments.Application.Interfaces;
using Attachments.Application.Models;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;

namespace Attachments.Infrastructure.Imaging;

public sealed class AttachmentImageProcessor : IAttachmentImageProcessor
{
    public async Task<ProcessedImage> ProcessAsync(Stream source, int maxWidth, int maxHeight,
        Func<string, int, Task> reportProgress, CancellationToken cancellationToken)
    {
        try
        {
            var format = await Image.DetectFormatAsync(source, cancellationToken);

            IImageEncoder encoder = format switch
            {
                JpegFormat => new JpegEncoder(),
                GifFormat => new GifEncoder(),
                PngFormat => new PngEncoder(),
                _ => throw new InvalidDataException("Only JPG, GIF, and PNG are supported.")
            };

            source.Position = 0;
            await reportProgress("Decoding", 1);

            using var image = await Image.LoadAsync(source, cancellationToken);
            await reportProgress("Resizing", 2);

            if (image.Width > maxWidth || image.Height > maxHeight)
            {
                image.Mutate(context => context.Resize(new ResizeOptions
                {
                    Size = new Size(maxWidth, maxHeight),
                    Mode = ResizeMode.Max
                }));
            }

            await reportProgress("Encoding", 3);

            using var output = new MemoryStream();
            await image.SaveAsync(output, encoder, cancellationToken);

            await reportProgress("Saving", 4);

            return new ProcessedImage(format.DefaultMimeType, output.ToArray());
        }
        catch (UnknownImageFormatException exception)
        {
            throw new InvalidDataException("Only JPG, GIF, and PNG are supported.", exception);
        }
        catch (InvalidImageContentException exception)
        {
            throw new InvalidDataException("The image is damaged or incomplete.", exception);
        }
    }
}