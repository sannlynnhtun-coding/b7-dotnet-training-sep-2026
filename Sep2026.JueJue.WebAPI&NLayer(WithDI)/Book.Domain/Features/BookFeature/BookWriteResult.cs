using Book.DataAccess.AppDbContextModels;

namespace BookNLayer.Domain.Features.BookFeature;

public enum BookWriteError
{
    BookNotFound,
    AuthorNotFound
}

public sealed class BookWriteResult
{
    private BookWriteResult(TblBook? book, BookWriteError? error)
    {
        Book = book;
        Error = error;
    }

    public TblBook? Book { get; }

    public BookWriteError? Error { get; }

    public static BookWriteResult Success(TblBook book) => new(book, null);

    public static BookWriteResult Failure(BookWriteError error) => new(null, error);
}
