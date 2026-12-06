namespace HnitThitMayKyaw.SupermarketPos.NLayer.Domain.Features.Category;

public interface ICategoryService
{
    Task<List<CreateCategoryResponseModel>> GetAllAsync();

    Task<CreateCategoryResponseModel?> GetByIdAsync(int id);
    Task<CreateCategoryResponseModel> CreateAsync(CreateCategoryRequestModel request);
    Task<CreateCategoryResponseModel?> UpdateAsync(int id, CreateCategoryRequestModel request);
    Task<CreateCategoryResponseModel?> DeleteAsync(int id);
}