using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace Sep2026.GameShop.Domain.Models
{
    public class GameSessionModel
    {
        public class Response

        {
            public string? LoyaltyPointMessage { get; set; } = "";
            public int Id { get; set; }
            public int? BookingId { get; set; }
            public int CustomerId { get; set; }
            public int ConsoleId { get; set; }
            public int? GameId { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
            public decimal TotalHours { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal PaidAmount { get; set; }
            public DateTime CreatedAt { get; set; }
            public DateTime UpdatedAt { get; set; }
            public bool IsActive { get; set; }
            public bool IsDeleted { get; set; }
        }

        public class CreateRequest
        {
            [Range(1, int.MaxValue)]
            public int? BookingId { get; set; }
            public string? EventKey { get; set; } = "";
            [Required]
            [Range(1, int.MaxValue)]
            public int? CustomerId { get; set; }
            [Required]
            [Range(1, int.MaxValue)]
            public int? ConsoleId { get; set; }
            [Range(1, int.MaxValue)]
            public int? GameId { get; set; } = null;
            [Required]
            public DateTime? StartTime { get; set; }
            [Required]
            public DateTime? EndTime { get; set; }
            [Range(typeof(decimal), "0", "9999999999999999.99")]
            public decimal PaidAmount { get; set; }
        }

        public class UpdateRequest
        {
            public string EventKey { get; set; } = "";
            [Range(1, int.MaxValue)]
            public int? CustomerId { get; set; }
            [Range(1, int.MaxValue)]
            public int? GameId { get; set; }
            public DateTime? StartTime { get; set; }
            public DateTime? EndTime { get; set; }
            [Range(typeof(decimal), "0", "9999999999999999.99")]
            public decimal? PaidAmount { get; set; }
            public bool? IsActive { get; set; }
        }
    }
}
