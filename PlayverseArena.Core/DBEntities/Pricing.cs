namespace PlayverseArena.Infrastructure;

public partial class Pricing
{
    public int PricingId { get; set; }

    public int ConsoleId { get; set; }

    public byte NumberOfPlayers { get; set; }

    public decimal PricePerPersonPerHour { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Console Console { get; set; } = null!;
}
