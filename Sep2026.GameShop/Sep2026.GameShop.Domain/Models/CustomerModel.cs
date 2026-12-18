using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Sep2026.GameShop.Domain.Models;

public class CustomerModel
{
    public class Response
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
        public string? CustomerPhoneNumber { get; set; }
        public string? CustomerEmail { get; set; }
        public bool IsDeleted { get; set; }

        
    }

    //for customer/{id}/bookings , customer/{id}/bookings/{bookingId}
    public class BookingListResponse : Response
    {
        [JsonPropertyOrder(1)]
        public List<BookingModel.Response> bookingList { get; set; } = [];
    }

    //for customer/{id}/gameSessions , customer/{id}/gameSessions/{gameSessionId}
    public class GameSessionListResponse : Response
    {
        [JsonPropertyOrder(1)]
        public List<GameSessionModel.Response> gameSessionList { get; set; } = [];
    }
   
    public class CreateRequest
    {
        [StringLength(60)]
        public string? CustomerName { get; set; }

        [StringLength(30)]
        public string? CustomerPhoneNumber { get; set; }

        [EmailAddress]
        [StringLength(120)]
        public string? CustomerEmail { get; set; }
    }

    public class UpdateRequest
    {
        [StringLength(60)]
        public string? CustomerName { get; set; }

        [StringLength(30)]
        public string? CustomerPhoneNumber { get; set; }

        [EmailAddress]
        [StringLength(120)]
        public string? CustomerEmail { get; set; }
    }
}
