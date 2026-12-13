using Book.DataAccess.AppDbContextModels;

namespace BookNLayer.Domain.Features.BookFeature
{
    public interface IBookService
    {
        Task<TblBook> CreateBook(TblBook book);
        Task<TblBook?> DeleteBook(int id);
        Task<TblBook?> GetBook(int id);
        Task<List<TblBook>> GetBooks();
        Task<TblBook?> PatchBook(int id, TblBook book);
        Task<TblBook?> UpdateBook(int id, TblBook book);
    }
}