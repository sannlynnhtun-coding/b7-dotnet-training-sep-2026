using Sep2026_NL_DI.DataAccess.AppDbContextModels;

namespace Sep2026_NL_DI.Domain.Features.StoreFeature
{
    public interface IStoreService
    {
        Task<List<TbKhstore>> storeList();
        // Must have the method - eg:  storeList();
        // and return this data - eg: Task<List<TbKhstore>>
    }
}