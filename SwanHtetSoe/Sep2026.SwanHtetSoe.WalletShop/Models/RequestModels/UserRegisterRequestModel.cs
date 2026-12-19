namespace Sep2026.SwanHtetSoe.WalletShop.Models.RequestModels;

public class UserRegisterRequestModel
{
    public string FullName { get; set; } = null!;
    public string Mobile { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
