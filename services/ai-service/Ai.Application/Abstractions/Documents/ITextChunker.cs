namespace Ai.Application.Abstractions.Documents;

public interface ITextChunker
{
    IReadOnlyList<string> Chunk(string text);
}
