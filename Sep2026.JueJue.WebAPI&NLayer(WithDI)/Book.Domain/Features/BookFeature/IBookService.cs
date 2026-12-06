using Book.DataAccess.AppDbContextModels;

namespace BookNLayer.Domain.Features.BookFeature
{
    public interface IBookService
    {
        Task<BookWriteResult> CreateBook(TblBook book);
        Task<TblBook?> DeleteBook(int id);
        Task<TblBook?> GetBook(int id);
        Task<List<TblBook>> GetBooks();
        Task<BookWriteResult> PatchBook(int id, PatchBookRequest book);
        Task<BookWriteResult> UpdateBook(int id, TblBook book);
    }
}
