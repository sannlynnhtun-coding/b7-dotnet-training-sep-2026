using System;
using System.Collections.Generic;

namespace Sep2026.GameShop.Database.GameShopAppDbContext;

public partial class Customer
{
    public int Id { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerPhoneNumber { get; set; }

    public string? CustomerEmail { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();

    public virtual ICollection<GameSession> GameSessions { get; set; } = new List<GameSession>();
}
