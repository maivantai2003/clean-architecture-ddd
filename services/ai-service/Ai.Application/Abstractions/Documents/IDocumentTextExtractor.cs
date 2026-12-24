namespace Ai.Application.Abstractions.Documents;

public interface IDocumentTextExtractor
{
    Task<string> ExtractTextAsync(
        Stream content,
        CancellationToken cancellationToken);
}
