using Book.DataAccess.AppDbContextModels;

namespace Book.Domain.Features.AuthorFeature
{
    public interface IAuthorService
    {
        Task<TblAuthor> CreateAuthor(TblAuthor author);
        Task<TblAuthor?> DeleteAuthor(int id);
        Task<TblAuthor?> GetAuthor(int id);
        Task<List<TblAuthor>> GetAuthors();
        Task<TblAuthor?> PatchAuthor(int id, TblAuthor author);
        Task<TblAuthor?> UpdateAuthor(int id, TblAuthor author);
    }
}