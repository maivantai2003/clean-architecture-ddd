using Ai.Application.Abstractions.Documents;

namespace Ai.Infrastructure.DocumentProcessing;

public sealed class TextChunker : ITextChunker
{
    private const int ChunkSize = 1_200;
    private const int Overlap = 150;

    public IReadOnlyList<string> Chunk(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var normalized = string.Join(
            ' ',
            text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        var chunks = new List<string>();
        var offset = 0;

        while (offset < normalized.Length)
        {
            var length = Math.Min(ChunkSize, normalized.Length - offset);
            var end = offset + length;
            if (end < normalized.Length)
            {
                var boundary = normalized.LastIndexOf(' ', end - 1, length);
                if (boundary > offset)
                {
                    end = boundary;
                }
            }

            var chunk = normalized[offset..end].Trim();
            if (chunk.Length > 0)
            {
                chunks.Add(chunk);
            }

            if (end >= normalized.Length)
            {
                break;
            }

            var nextOffset = end - Overlap;
            while (nextOffset < end &&
                   normalized[nextOffset] != ' ')
            {
                nextOffset++;
            }

            offset = nextOffset < end
                ? nextOffset + 1
                : end - Overlap;
        }

        return chunks;
    }
}
