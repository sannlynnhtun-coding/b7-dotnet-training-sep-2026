using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sep2026.GameShop.Domain.Models;

public class CustomerResponse
{
    public int Id { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerPhoneNumber { get; set; }
    public string? CustomerEmail { get; set; }
    public bool IsDeleted { get; set; }
}

// for customer/{id}/bookings , customer/{id}/bookings/{bookingId}
public class CustomerBookingListResponse : CustomerResponse
{
    [JsonPropertyOrder(1)]
    public List<BookingResponse> bookingList { get; set; } = [];
}

// for customer/{id}/gameSessions , customer/{id}/gameSessions/{gameSessionId}
public class CustomerGameSessionListResponse : CustomerResponse
{
    [JsonPropertyOrder(1)]
    public List<GameSessionResponse> gameSessionList { get; set; } = [];
}

public class CreateCustomerRequest
{
    [StringLength(60)]
    public string? CustomerName { get; set; }

    [StringLength(30)]
    public string? CustomerPhoneNumber { get; set; }

    [EmailAddress]
    [StringLength(120)]
    public string? CustomerEmail { get; set; }
}

public class UpdateCustomerRequest
{
    [StringLength(60)]
    public string? CustomerName { get; set; }

    [StringLength(30)]
    public string? CustomerPhoneNumber { get; set; }

    [EmailAddress]
    [StringLength(120)]
    public string? CustomerEmail { get; set; }
}
