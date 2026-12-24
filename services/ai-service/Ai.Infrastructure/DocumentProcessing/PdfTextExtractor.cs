using Ai.Application.Abstractions.Documents;
using UglyToad.PdfPig;

namespace Ai.Infrastructure.DocumentProcessing;

public sealed class PdfTextExtractor : IDocumentTextExtractor
{
    public Task<string> ExtractTextAsync(
        Stream content,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!content.CanSeek)
        {
            throw new InvalidOperationException(
                "PDF stream phải hỗ trợ seek để đọc an toàn.");
        }

        content.Position = 0;
        using var document = PdfDocument.Open(content);
        var text = string.Join(
            Environment.NewLine,
            document.GetPages().Select(page => page.Text));

        content.Position = 0;
        return Task.FromResult(text);
    }
}
