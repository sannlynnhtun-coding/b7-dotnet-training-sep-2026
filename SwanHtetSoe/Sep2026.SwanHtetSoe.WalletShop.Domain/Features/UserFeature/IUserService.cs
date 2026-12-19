namespace Sep2026.WalletShop.Features.UserFeature
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsers();

        Task<UserDto> Register(UserRegisterDto dto);

        Task<bool> EmailExists(string email);

        Task<UserDto?> GetById(int userId);

        Task<UserDto?> GetByUserCode(string userCode);
    }
}
