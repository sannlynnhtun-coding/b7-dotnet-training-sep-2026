namespace Sep2026.WalletShop.Domain.Models.PointApi;

public class PointApiSettings
{
    public bool Enabled { get; set; }
    public string SystemId { get; set; }
    public string BaseUrl { get; set; } = string.Empty;
    public string ApiKey  { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 5;
}
