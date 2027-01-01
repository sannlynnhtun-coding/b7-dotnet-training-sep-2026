using Sep2026.GameShop.Domain.Models;

namespace Sep2026.GameShop.Domain.Features.GameConsoleCategoryFeature;

public interface IGameConsoleCategoryService
{
    Task<ConsoleCategoryResponse> CreateCosoleCategoryAsync(CreateConsoleCategoryRequest createRequest);
    Task<bool> DeleteConsoleCategoryAsync(int id, bool isHardDelete = false);
    Task<List<ConsoleCategoryResponse>> GetAllGameConsoleCategoriesAsync();
    Task<ConsoleCategoryResponse?> GetGameConsoleCategoryByIdAsync(int id);
    Task<ConsoleCategoryResponse> UpdateConsoleCategoryAsync(int id, UpdateConsoleCategoryRequest updateRequest);
}
