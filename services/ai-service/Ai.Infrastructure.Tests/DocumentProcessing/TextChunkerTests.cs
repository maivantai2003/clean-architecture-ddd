using Ai.Infrastructure.DocumentProcessing;

namespace Ai.Infrastructure.Tests.DocumentProcessing;

public sealed class TextChunkerTests
{
    private readonly TextChunker _chunker = new();

    [Theory]
    [InlineData("")]
    [InlineData("  \r\n\t ")]
    public void Chunk_EmptyText_ReturnsNoChunks(string text)
    {
        Assert.Empty(_chunker.Chunk(text));
    }

    [Fact]
    public void Chunk_LongText_PreservesEveryWordAndRespectsChunkLimit()
    {
        var words = Enumerable.Range(0, 1_500)
            .Select(index => $"word{index:D4}")
            .ToArray();
        var text = string.Join(' ', words);

        var chunks = _chunker.Chunk(text);
        var actualWords = chunks
            .SelectMany(chunk => chunk.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Distinct()
            .ToHashSet();

        Assert.True(chunks.Count > 1);
        Assert.All(chunks, chunk => Assert.InRange(chunk.Length, 1, 1_200));
        Assert.Equal(words.Length, actualWords.Count);
        Assert.All(words, word => Assert.Contains(word, actualWords));
    }

    [Fact]
    public void Chunk_UnbrokenText_ContinuesAcrossChunkBoundaries()
    {
        var text = new string('x', 2_500);

        var chunks = _chunker.Chunk(text);

        Assert.Equal(3, chunks.Count);
        Assert.Equal(2_800, chunks.Sum(chunk => chunk.Length));
        Assert.All(chunks, chunk => Assert.InRange(chunk.Length, 1, 1_200));
    }
}
