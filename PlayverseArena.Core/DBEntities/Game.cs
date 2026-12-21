namespace PlayverseArena.Infrastructure;

public partial class Game
{
    public int GameId { get; set; }

    public int ConsoleId { get; set; }

    public string GameName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual Console Console { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
