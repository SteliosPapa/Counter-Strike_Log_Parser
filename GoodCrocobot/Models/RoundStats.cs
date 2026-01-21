using System.ComponentModel.DataAnnotations;

namespace GoodCrocobot.Models;

public class RoundStats
{
    [Required]
    public int RoundNumber { get; set; }

    [Required]
    public string WinningSide { get; set; } = string.Empty; // "CT" or "TERRORIST"

    [Required]
    public double DurationSeconds { get; set; }

    [Required]
    public int TeamAScore { get; set; }
    
    [Required]
    public int TeamBScore { get; set; }
    
    [Required]
    public string CtTeam { get; set; } = string.Empty;
    
    [Required]
    public string TTeam { get; set; } = string.Empty;
}