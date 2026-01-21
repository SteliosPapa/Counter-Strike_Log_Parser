using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GoodCrocobot.Models;

public class GameEvent
{
    [Required]
    public int Id { get; set; }

    [Required]
    public required EventType Type { get; set; }

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public int RoundNumber { get; set; }

    public string? ActorSteamId { get; set; }
    public string? VictimSteamId { get; set; }

    public string? ActorSide { get; set; }
    public int? Damage { get; set; }
    public int? TeamAScore { get; set; }
    public int? TeamBScore { get; set; }

    [Required]
    public required string CtTeamName { get; set; }

    [Required]
    public required string TTeamName { get; set; }

    [Required]
    public Team TeamAState { get; set; } = new();

    [Required]
    public Team TeamBState { get; set; } = new();
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EventType
{
    Kill,
    RoundStart,
    RoundEnd,
    Attack,
    Assist,
    TeamUpdate,
    Blind,
    GrenadeThrow,
}
