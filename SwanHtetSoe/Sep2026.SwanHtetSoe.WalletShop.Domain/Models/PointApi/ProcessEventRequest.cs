namespace Sep2026.WalletShop.Domain.Models.PointApi;

public class ProcessEventRequest
{
    public string   ExternalUserId  { get; set; } = string.Empty;  // UserCode value
    public string   FullName        { get; set; } = string.Empty;
    public string   Mobile          { get; set; } = string.Empty;
    public string   Email           { get; set; } = string.Empty;
    public string   EventKey        { get; set; } = string.Empty;
    public decimal CustomerAmount  { get; set; }
    public string   ReferenceId     { get; set; } = string.Empty;
}
