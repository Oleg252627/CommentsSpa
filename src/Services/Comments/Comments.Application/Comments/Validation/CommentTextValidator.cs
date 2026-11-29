using System.ComponentModel.DataAnnotations;
using System.Xml;
using System.Xml.Linq;

namespace Comments.Application.Comments.Validation;

public sealed class CommentTextValidator
{
    public string ValidateAndNormalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ValidationException("Enter a comment.");
        }

        text = text.Trim();

        if (!text.Contains('<'))
        {
            return new XText(text).ToString(SaveOptions.DisableFormatting);
        }

        var root = ParseFragment(text);

        foreach (var node in root.DescendantNodes())
        {
            switch (node)
            {
                case XElement element:
                    ValidateElement(element);
                    break;

                case XText when node is not XCData:
                    break;

                default:
                    throw new ValidationException("Only text and the tags <i>, <strong>, <code>, and <a> are allowed.");
            }
        }
        
        foreach (var element in root.Descendants().Where(element => element.IsEmpty))
        {
            element.Add(new XText(string.Empty));
        }

        return string.Concat(root.Nodes().Select(node => node.ToString(SaveOptions.DisableFormatting)));
    }

    private static XElement ParseFragment(string text)
    {
        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };

        try
        {
            using var input = new StringReader($"<fragment>{text}</fragment>");
            using var reader = XmlReader.Create(input, settings);

            return XDocument.Load(reader, LoadOptions.PreserveWhitespace).Root!;
        }
        catch (XmlException)
        {
            throw new ValidationException("Invalid XHTML. Check tag nesting, closing tags, and quoted attributes.");
        }
    }

    private static void ValidateElement(XElement element)
    {
        if (element.Name == "a")
        {
            ValidateLink(element);
            return;
        }

        if (element.Name != "i" && element.Name != "strong" && element.Name != "code")
        {
            throw new ValidationException($"Tag <{element.Name.LocalName}> is not allowed.");
        }

        if (element.HasAttributes)
        {
            throw new ValidationException($"Attributes are not allowed on <{element.Name.LocalName}>.");
        }
    }

    private static void ValidateLink(XElement element)
    {
        if (element.Attributes().Any(attribute =>
                attribute.Name != "href" && attribute.Name != "title"))
        {
            throw new ValidationException("Links only support href and title.");
        }

        if (element.Ancestors("a").Any())
        {
            throw new ValidationException("A link cannot contain another link.");
        }

        var href = element.Attribute("href")?.Value;

        if (!Uri.TryCreate(href, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
            string.IsNullOrEmpty(uri.Host))
        {
            throw new ValidationException("Links must use an absolute HTTP or HTTPS URL.");
        }
    }
}