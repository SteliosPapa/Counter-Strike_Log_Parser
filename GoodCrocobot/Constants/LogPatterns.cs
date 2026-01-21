using System.Text.RegularExpressions;

namespace GoodCrocobot.Constants;

public static partial class LogPatterns
{
    #region Reusable Patterns
    private const string Timestamp = @"^(?<Timestamp>\d{2}\/\d{2}\/\d{4}\s-\s\d{2}:\d{2}:\d{2}):\s";
    private const string Killer =
        @"""(?<KillerName>.*?)<(?<KillerId>\d+)><(?<KillerSteamId>.*?)><(?<KillerSide>.*?)>""";
    private const string Victim =
        @"""(?<VictimName>.*?)<(?<VictimId>\d+)><(?<VictimSteamId>.*?)><(?<VictimSide>.*?)>""";
    private const string Attacker =
        @"""(?<AttackerName>.*?)<(?<AttackerId>\d+)><(?<AttackerSteamId>.*?)><(?<AttackerSide>.*?)>""";
    private const string Assister =
        @"""(?<AssisterName>.*?)<(?<AssisterId>\d+)><(?<AssisterSteamId>.*?)><(?<AssisterSide>.*?)>""";
    private const string GenericPlayer =
        @"""(?<PlayerName>.*?)<(?<PlayerId>\d+)><(?<PlayerSteamId>.*?)>(<(?<PlayerTeam>.*?)>)?\s*""";
    private const string Coords = @"\[(?<X>-?\d+)\s(?<Y>-?\d+)\s(?<Z>-?\d+)\]";
    #endregion

    [GeneratedRegex(Timestamp + @"World triggered ""Round_Start""")]
    public static partial Regex RoundStart();

    [GeneratedRegex(
        Timestamp + @"Team ""(?<Team>CT|TERRORIST)"" scored ""(?<Score>\d+)"" with ""\d+"" players"
    )]
    public static partial Regex TeamScored();

    [GeneratedRegex(Timestamp + @"Team playing ""(?<Side>CT|TERRORIST)"": (?<TeamName>.*)")]
    public static partial Regex TeamPlaying();

    [GeneratedRegex(Timestamp + @"World triggered ""Match_Start"" on ""(?<Map>.*)""")]
    public static partial Regex MatchStart();

    [GeneratedRegex(
        Timestamp
            + @"Game Over: (?<Mode>.*?) (?<Version>.*?) (?<Map>.*?) score (?<ScoreCT>\d+):(?<ScoreT>\d+) after (?<Duration>\d+) min"
    )]
    public static partial Regex GameOver();

    [GeneratedRegex(
        Timestamp
            + @"(?<AttackerString>"
            + Attacker
            + @")\s(?<AttackerPos>"
            + Coords
            + @")\sattacked\s(?<VictimString>"
            + Victim
            + @")\s(?<VictimPos>"
            + Coords
            + @")\swith\s""(?<Weapon>.*?)""\s\(damage\s""(?<Damage>\d+)""\)\s\(damage_armor\s""(?<DamageArmor>\d+)""\)\s\(health\s""(?<Health>\d+)""\)\s\(armor\s""(?<Armor>\d+)""\)\s\(hitgroup\s""(?<Hitgroup>.*?)""\)"
    )]
    public static partial Regex Attack();

    [GeneratedRegex(
        Timestamp
            + @"(?<KillerString>"
            + Killer
            + @")\s(?<KillerPos>"
            + Coords
            + @")\skilled\s(?<VictimString>"
            + Victim
            + @")\s(?<VictimPos>"
            + Coords
            + @")\swith\s""(?<Weapon>.*?)""(?<IsHeadshot>\s\(headshot\))?"
    )]
    public static partial Regex Kill();

    [GeneratedRegex(Timestamp + @"(?<AssisterString>" + Assister + @") assisted killing " + Victim)]
    public static partial Regex Assist();

    [GeneratedRegex(
        Timestamp
            + Victim
            + @" blinded for (?<Duration>[\d.]+) by "
            + Attacker
            + @" from flashbang.*"
    )]
    public static partial Regex Blind();

    [GeneratedRegex(Timestamp + GenericPlayer + @" threw (?<Grenade>.*?) (?<Pos>" + Coords + @")")]
    public static partial Regex GrenadeThrow();

    [GeneratedRegex(@"""(?<Name>.+?)<\d+><(?<SteamId>[^>]+)>(<(?<Side>[^>]+)>)?""")]
    public static partial Regex PlayerPrefix();

    [GeneratedRegex(@"^\d{2}/\d{2}/\d{4} - \d{2}:\d{2}:\d{2}:")]
    public static partial Regex LogTimestamp();
}
