using System.ComponentModel.DataAnnotations;

namespace GoodCrocobot.Models;

public class MatchStats
{
    [Required]
    public string MapName { get; set; } = string.Empty;

    [Required]
    public Team TeamA { get; set; } = new();

    [Required]
    public Team TeamB { get; set; } = new();

    [Required]
    public List<RoundStats> Rounds { get; set; } = new();

    [Required]
    public List<GameEvent> Timeline { get; set; } = new();
}
