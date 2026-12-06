namespace BookNLayer.Domain.Features.BookFeature;

public sealed class PatchBookRequest
{
    public string? Title { get; init; }

    public int AuthorId { get; init; }

    public decimal Price { get; init; }
}
