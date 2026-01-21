using System.ComponentModel.DataAnnotations;

namespace GoodCrocobot.Models;

public class Player
{
    [Required]
    public required string Name { get; set; }

    [Required]
    public required string SteamId { get; set; }

    [Required]
    public int Kills { get; set; }

    [Required]
    public int Deaths { get; set; }

    [Required]
    public int Assists { get; set; }

    [Required]
    public int Headshots { get; set; }

    [Required]
    public int DamageDealt { get; set; }

    [Required]
    public int DamageReceived { get; set; }

    [Required]
    public int BlindCount { get; set; }

    [Required]
    public int GrenadesThrown { get; set; }

    [Required]
    public bool IsAlive { get; set; } = true;

    [Required]
    public required string TeamName { get; set; }

    public Player Clone()
    {
        return new Player
        {
            Name = Name,
            SteamId = SteamId,
            Kills = Kills,
            Deaths = Deaths,
            Assists = Assists,
            Headshots = Headshots,
            DamageDealt = DamageDealt,
            DamageReceived = DamageReceived,
            BlindCount = BlindCount,
            GrenadesThrown = GrenadesThrown,
            IsAlive = IsAlive,
            TeamName = TeamName
        };
    }
}