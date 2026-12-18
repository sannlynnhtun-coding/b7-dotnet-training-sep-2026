using Sep2026.GameShop.Domain.Models;

namespace Sep2026.GameShop.Domain.Features.GameConsoleCategoryFeature
{
    public interface IGameConsoleCategoryService
    {
        Task<ConsoleCategoryModel.Response> CreateCosoleCategoryAsync(ConsoleCategoryModel.CreateRequest createRequest);
        Task<bool> DeleteConsoleCategoryAsync(int id, bool isHardDelete = false);
        Task<List<ConsoleCategoryModel.Response>> GetAllGameConsoleCategoriesAsync();
        Task<ConsoleCategoryModel.Response?> GetGameConsoleCategoryByIdAsync(int id);
        Task<ConsoleCategoryModel.Response> UpdateConsoleCategoryAsync(int id, ConsoleCategoryModel.UpdateRequest updateRequest);
    }
}