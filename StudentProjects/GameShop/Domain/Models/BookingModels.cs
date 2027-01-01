using System.ComponentModel.DataAnnotations;

namespace Sep2026.GameShop.Domain.Models;

public class BookingResponse
{
    public int Id { get; set; }
    public int ConsoleId { get; set; }
    public int CustomerId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal TotalHours { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DepositAmount { get; set; }
    public string? BookingStatus { get; set; } // Pending , Confirmed , Cancelled
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}

public class CreateBookingRequest
{
    [Range(1, int.MaxValue)]
    public int ConsoleId { get; set; }
    [Range(1, int.MaxValue)]
    public int CustomerId { get; set; }
    [Required]
    public DateTime? StartTime { get; set; }
    [Required]
    public DateTime? EndTime { get; set; }
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal DepositAmount { get; set; }
}

public class UpdateBookingRequest
{
    [Range(1, int.MaxValue)]
    public int? CustomerId { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    [StringLength(20)]
    public string? BookingStatus { get; set; } // Pending,Confirmed,Cancelled
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal? DepositAmount { get; set; }
}

public class BookingOverlapResponse
{
    public DateTime? ReqStartTime { get; set; } = null;
    public DateTime? ReqEndTime { get; set; } = null;
    public List<BookingResponse> OverlapBookings { get; set; } = new List<BookingResponse>();
    public List<GameSessionResponse> OverlapSessions { get; set; } = new List<GameSessionResponse>();
}

// BookingStatusTypes
public enum BookingStatusTypes
{
    Pending, // not sure or not paying valid deposite
    Confirmed, // after paying valid deposite
    Completed, // customer arrived (dead end)
    Cancelled // dead end
}
