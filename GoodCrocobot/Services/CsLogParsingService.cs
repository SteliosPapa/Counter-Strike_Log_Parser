using GoodCrocobot.Constants;
using GoodCrocobot.Models;
using GoodCrocobot.Services.Helpers;
using GoodCrocobot.Services.Interfaces;

namespace GoodCrocobot.Services;

public class CsLogParsingService : ICsLogParsingService
{
    public async Task<MatchStats> ParseAsync(StreamReader reader)
    {
        var allLines = new List<string>();
        while (await reader.ReadLineAsync() is { } line)
        {
            allLines.Add(line);
        }

        var stats = new MatchStats();
        if (allLines.Count == 0)
            return stats;

        // Pass 1: Rosters Initialization
        int lastMatchStartIndex = 0;
        var sideToTeamPass1 = new Dictionary<string, string>();
        var playerRegistry = new Dictionary<string, Player>();

        for (var i = allLines.Count - 1; i >= 0; i--)
        {
            if (!LogPatterns.MatchStart().IsMatch(allLines[i]))
                continue;
            lastMatchStartIndex = i;
            break;
        }

        for (var i = lastMatchStartIndex; i < allLines.Count; i++)
        {
            var l = allLines[i];

            var tp = LogPatterns.TeamPlaying().Match(l);
            if (tp.Success)
            {
                var side = tp.Groups["Side"].Value;
                var teamName = tp.Groups["TeamName"].Value;
                sideToTeamPass1[side] = teamName;
                if (string.IsNullOrEmpty(stats.TeamA.Name))
                    stats.TeamA.Name = teamName;
                else if (string.IsNullOrEmpty(stats.TeamB.Name) && stats.TeamA.Name != teamName)
                    stats.TeamB.Name = teamName;
            }

            var pref = LogPatterns.PlayerPrefix().Match(l);
            if (pref.Success)
            {
                var steamId = pref.Groups["SteamId"].Value;
                var side = pref.Groups["Side"].Value;
                if (
                    steamId != "BOT"
                    && (side == "CT" || side == "TERRORIST")
                    && sideToTeamPass1.TryGetValue(side, out var team)
                )
                {
                    if (!playerRegistry.ContainsKey(steamId))
                        playerRegistry[steamId] = new Player
                        {
                            Name = pref.Groups["Name"].Value,
                            SteamId = steamId,
                            TeamName = team,
                        };
                }
            }
            if (l.Contains("scored") && playerRegistry.Count >= 10)
                break;
        }

        foreach (var p in playerRegistry.Values)
        {
            if (p.TeamName == stats.TeamA.Name)
                stats.TeamA.Players[p.SteamId] = p;
            else if (p.TeamName == stats.TeamB.Name)
                stats.TeamB.Players[p.SteamId] = p;
        }

        // Pass 2: Timeline creation
        var currentSides = new Dictionary<string, string>();
        var eventIdCounter = 0;
        int currentRound = 0;
        DateTime? roundStartTime = null;

        for (int i = lastMatchStartIndex; i < allLines.Count; i++)
        {
            var currentLine = allLines[i];

            var prefixMatch = LogPatterns.PlayerPrefix().Match(currentLine);
            if (prefixMatch.Success)
            {
                var steamId = prefixMatch.Groups["SteamId"].Value;
                var side = prefixMatch.Groups["Side"].Value;
                if (
                    playerRegistry.TryGetValue(steamId, out var p)
                    && (side == "CT" || side == "TERRORIST")
                )
                {
                    currentSides[side] = p.TeamName;
                    var otherSide = side == "CT" ? "TERRORIST" : "CT";
                    currentSides[otherSide] =
                        p.TeamName == stats.TeamA.Name ? stats.TeamB.Name : stats.TeamA.Name;
                }
            }

            if (LogPatterns.MatchStart().IsMatch(currentLine))
            {
                stats.MapName = LogPatterns.MatchStart().Match(currentLine).Groups["Map"].Value;
                currentRound = 0;
                continue;
            }

            var roundStartMatch = LogPatterns.RoundStart().Match(currentLine);
            if (roundStartMatch.Success)
            {
                currentRound++;
                roundStartTime = LogHelper.ParseTimestamp(
                    roundStartMatch.Groups["Timestamp"].ValueSpan
                );
                foreach (var p in playerRegistry.Values)
                    p.IsAlive = true;

                stats.Timeline.Add(
                    CreateEvent(
                        eventIdCounter++,
                        EventType.RoundStart,
                        i,
                        currentLine,
                        currentRound,
                        stats,
                        currentSides
                    )
                );
                continue;
            }

            var kill = LogPatterns.Kill().Match(currentLine);
            if (kill.Success)
            {
                var kId = kill.Groups["KillerSteamId"].Value;
                var vId = kill.Groups["VictimSteamId"].Value;
                if (playerRegistry.TryGetValue(kId, out var att))
                {
                    att.Kills++;
                    if (kill.Groups["IsHeadshot"].Success)
                        att.Headshots++;
                }
                if (playerRegistry.TryGetValue(vId, out var vic))
                {
                    vic.Deaths++;
                    vic.IsAlive = false;
                }
                var ev = CreateEvent(
                    eventIdCounter++,
                    EventType.Kill,
                    i,
                    currentLine,
                    currentRound,
                    stats,
                    currentSides
                );
                ev.ActorSteamId = kId;
                ev.VictimSteamId = vId;
                ev.ActorSide = kill.Groups["KillerSide"].Value;
                stats.Timeline.Add(ev);
                continue;
            }

            var attack = LogPatterns.Attack().Match(currentLine);
            if (attack.Success)
            {
                var aId = attack.Groups["AttackerSteamId"].Value;
                var vId = attack.Groups["VictimSteamId"].Value;
                var dmg = int.Parse(attack.Groups["Damage"].Value);
                if (playerRegistry.TryGetValue(aId, out var att))
                    att.DamageDealt += dmg;
                if (playerRegistry.TryGetValue(vId, out var vic))
                    vic.DamageReceived += dmg;

                var ev = CreateEvent(
                    eventIdCounter++,
                    EventType.Attack,
                    i,
                    currentLine,
                    currentRound,
                    stats,
                    currentSides
                );
                ev.ActorSteamId = aId;
                ev.VictimSteamId = vId;
                ev.ActorSide = attack.Groups["AttackerSide"].Value;
                ev.Damage = dmg;
                stats.Timeline.Add(ev);
                continue;
            }

            var assist = LogPatterns.Assist().Match(currentLine);
            if (assist.Success)
            {
                var aId = assist.Groups["AssisterSteamId"].Value;
                if (playerRegistry.TryGetValue(aId, out var ass))
                    ass.Assists++;
                var ev = CreateEvent(
                    eventIdCounter++,
                    EventType.Assist,
                    i,
                    currentLine,
                    currentRound,
                    stats,
                    currentSides
                );
                ev.ActorSteamId = aId;
                ev.ActorSide = assist.Groups["AssisterSide"].Value;
                stats.Timeline.Add(ev);
                continue;
            }

            var blind = LogPatterns.Blind().Match(currentLine);
            if (blind.Success)
            {
                var vId = blind.Groups["VictimSteamId"].Value;
                if (playerRegistry.TryGetValue(vId, out var vic))
                    vic.BlindCount++;
                var ev = CreateEvent(
                    eventIdCounter++,
                    EventType.Blind,
                    i,
                    currentLine,
                    currentRound,
                    stats,
                    currentSides
                );
                ev.VictimSteamId = vId;
                ev.ActorSteamId = blind.Groups["AttackerSteamId"].Value;
                stats.Timeline.Add(ev);
                continue;
            }

            var grenade = LogPatterns.GrenadeThrow().Match(currentLine);
            if (grenade.Success)
            {
                var sId = grenade.Groups["PlayerSteamId"].Value;
                if (playerRegistry.TryGetValue(sId, out var p))
                    p.GrenadesThrown++;
                var ev = CreateEvent(
                    eventIdCounter++,
                    EventType.GrenadeThrow,
                    i,
                    currentLine,
                    currentRound,
                    stats,
                    currentSides
                );
                ev.ActorSteamId = sId;
                ev.ActorSide = grenade.Groups["PlayerTeam"].Value;
                stats.Timeline.Add(ev);
                continue;
            }

            var scoreMatch = LogPatterns.TeamScored().Match(currentLine);
            if (scoreMatch.Success)
            {
                var side = scoreMatch.Groups["Team"].Value;
                var score = int.Parse(scoreMatch.Groups["Score"].Value);
                if (currentSides.TryGetValue(side, out var teamName))
                {
                    var targetTeam = (teamName == stats.TeamA.Name) ? stats.TeamA : stats.TeamB;
                    if (score > targetTeam.FinalScore)
                    {
                        targetTeam.FinalScore = score;
                        stats.Rounds.Add(
                            new RoundStats
                            {
                                RoundNumber = currentRound,
                                WinningSide = side,
                                TeamAScore = stats.TeamA.FinalScore,
                                TeamBScore = stats.TeamB.FinalScore,
                                CtTeam = currentSides.GetValueOrDefault("CT", "Unknown"),
                                TTeam = currentSides.GetValueOrDefault("TERRORIST", "Unknown"),
                                DurationSeconds = roundStartTime.HasValue
                                    ? (
                                        LogHelper.ParseTimestamp(
                                            scoreMatch.Groups["Timestamp"].ValueSpan
                                        ) - roundStartTime.Value
                                    )?.TotalSeconds ?? 0
                                    : 0,
                            }
                        );
                        var ev = CreateEvent(
                            eventIdCounter++,
                            EventType.RoundEnd,
                            i,
                            currentLine,
                            currentRound,
                            stats,
                            currentSides
                        );
                        ev.ActorSide = side;
                        stats.Timeline.Add(ev);
                        roundStartTime = null;
                    }
                }
                continue;
            }
            if (LogPatterns.GameOver().IsMatch(currentLine))
                break;
        }
        return stats;
    }

    private GameEvent CreateEvent(
        int id,
        EventType type,
        int lineIndex,
        string msg,
        int round,
        MatchStats stats,
        Dictionary<string, string> sides
    ) =>
        new()
        {
            Id = id,
            Type = type,
            RoundNumber = round,
            Description = $"{lineIndex}: {msg}",
            CtTeamName = sides.GetValueOrDefault("CT", ""),
            TTeamName = sides.GetValueOrDefault("TERRORIST", ""),
            TeamAScore = stats.TeamA.FinalScore,
            TeamBScore = stats.TeamB.FinalScore,
            TeamAState = stats.TeamA.Clone(),
            TeamBState = stats.TeamB.Clone(),
        };
}
