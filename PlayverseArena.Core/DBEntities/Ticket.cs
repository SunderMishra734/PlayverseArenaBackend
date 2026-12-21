namespace PlayverseArena.Infrastructure;

public partial class Ticket
{
    public int TicketId { get; set; }

    public string TicketNumber { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public int ConsoleId { get; set; }

    public int GameId { get; set; }

    public byte NumberOfPlayers { get; set; }

    public int Duration { get; set; }

    public decimal PricePerPersonPerHour { get; set; }

    public decimal TotalAmount { get; set; }

    public byte TicketStatus { get; set; }

    public byte PaymentStatus { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? EndedAt { get; set; }

    public virtual Console Console { get; set; } = null!;

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual Game Game { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
