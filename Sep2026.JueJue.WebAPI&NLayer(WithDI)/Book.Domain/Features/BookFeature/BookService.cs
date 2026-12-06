using Book.DataAccess.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace BookNLayer.Domain.Features.BookFeature;

public class BookService : IBookService
{
    private readonly AppDbContext _db;

    public BookService(AppDbContext db)
    {
        _db = db;
    }

    //private readonly AppDbContext _db = new AppDbContext();

    public async Task<List<TblBook>> GetBooks()
    {
        List<TblBook> lst = await _db.TblBooks
            .AsNoTracking()
            .Where(x => x.DeleteFlag == false)
            .ToListAsync();

        return lst;
    }

    public async Task<TblBook?> GetBook(int id)
    {
        var item = await _db.TblBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);

        return item;
    }

    public async Task<BookWriteResult> CreateBook(TblBook book)
    {
        #region Validate the selected author

        var authorExists = await AuthorExists(book.AuthorId);
        if (!authorExists)
        {
            return BookWriteResult.Failure(BookWriteError.AuthorNotFound);
        }

        #endregion

        #region Insert the book

        var item = new TblBook
        {
            Title = book.Title,
            AuthorId = book.AuthorId,
            Price = book.Price
        };

        _db.TblBooks.Add(item);
        await _db.SaveChangesAsync();

        return BookWriteResult.Success(item);

        #endregion
    }

    public async Task<BookWriteResult> UpdateBook(int id, TblBook book)
    {
        #region Find the book and validate the selected author

        var item = await _db.TblBooks.FirstOrDefaultAsync(x => x.BookId == id && !x.DeleteFlag);
        if (item is null)
        {
            return BookWriteResult.Failure(BookWriteError.BookNotFound);
        }

        if (item.AuthorId != book.AuthorId)
        {
            var authorExists = await AuthorExists(book.AuthorId);
            if (!authorExists)
            {
                return BookWriteResult.Failure(BookWriteError.AuthorNotFound);
            }
        }

        #endregion

        #region Save the replacement values

        item.Title = book.Title;
        item.AuthorId = book.AuthorId;
        item.Price = book.Price;

        await _db.SaveChangesAsync();

        return BookWriteResult.Success(item);

        #endregion
    }

    public async Task<BookWriteResult> PatchBook(int id, PatchBookRequest book)
    {
        #region Find the book and validate an author change

        var item = await _db.TblBooks.FirstOrDefaultAsync(x => x.BookId == id && !x.DeleteFlag);
        if (item is null)
        {
            return BookWriteResult.Failure(BookWriteError.BookNotFound);
        }

        if (book.AuthorId > 0 && item.AuthorId != book.AuthorId)
        {
            var authorExists = await AuthorExists(book.AuthorId);
            if (!authorExists)
            {
                return BookWriteResult.Failure(BookWriteError.AuthorNotFound);
            }
        }

        #endregion

        #region Save only changed fields

        if (!string.IsNullOrEmpty(book.Title))
        {
            item.Title = book.Title;
        }

        if (book.AuthorId > 0)
        {
            item.AuthorId = book.AuthorId;
        }

        if (book.Price > 0)
        {
            item.Price = book.Price;
        }

        await _db.SaveChangesAsync();

        return BookWriteResult.Success(item);

        #endregion
    }

    public async Task<TblBook?> DeleteBook(int id)
    {
        var item = await _db.TblBooks.FirstOrDefaultAsync(x => x.BookId == id && !x.DeleteFlag);
        if (item is null)
        {
            return null;
        }

        item.DeleteFlag = true;

        await _db.SaveChangesAsync();

        return item;
    }

    private Task<bool> AuthorExists(int id) =>
        _db.TblAuthors.AnyAsync(author => author.AuthorId == id && !author.DeleteFlag);
}
