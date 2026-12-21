namespace PlayverseArena.Infrastructure;

public partial class Console
{
    public int ConsoleId { get; set; }

    public string ConsoleName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<Game> Games { get; set; } = new List<Game>();

    public virtual ICollection<Pricing> Pricings { get; set; } = new List<Pricing>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
