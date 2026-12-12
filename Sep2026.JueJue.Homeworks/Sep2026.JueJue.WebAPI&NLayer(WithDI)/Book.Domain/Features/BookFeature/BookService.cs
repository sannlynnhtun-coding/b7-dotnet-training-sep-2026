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

    public async Task<TblBook> CreateBook(TblBook book)
    {
        book.DeleteFlag = false;
        await _db.TblBooks.AddAsync(book);
        await _db.SaveChangesAsync();

        return book;
    }

    public async Task<TblBook?> UpdateBook(int id, TblBook book)
    {
        var item = await _db.TblBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);
        if (item is null)
        {
            return null;
        }

        item.Title = book.Title;
        item.AuthorId = book.AuthorId;
        item.Price = book.Price;

        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return item;
    }

    public async Task<TblBook?> PatchBook(int id, TblBook book)
    {
        var item = await _db.TblBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);
        if (item is null)
        {
            return null;
        }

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

        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return item;
    }

    public async Task<TblBook?> DeleteBook(int id)
    {
        var item = await _db.TblBooks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.BookId == id && x.DeleteFlag == false);
        if (item is null)
        {
            return null;
        }

        item.DeleteFlag = true;
        _db.Entry(item).State = EntityState.Modified;
        await _db.SaveChangesAsync();

        return item;
    }
}