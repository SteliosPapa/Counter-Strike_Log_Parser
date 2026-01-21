using System.ComponentModel.DataAnnotations;

namespace GoodCrocobot.Models;

public class Team
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public Dictionary<string, Player> Players { get; } = new();

    public int FinalScore { get; set; }

    public Team Clone()
    {
        var clone = new Team { Name = Name, FinalScore = FinalScore };

        foreach (var player in Players)
        {
            clone.Players.Add(player.Key, player.Value.Clone());
        }

        return clone;
    }
}
