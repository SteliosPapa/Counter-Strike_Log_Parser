using GoodCrocobot.Models;
using GoodCrocobot.Services;

namespace GoodCrocobot.Tests;

public class ParserTests
{
    private async Task<MatchStats> GetParsedStatsAsync()
    {
        var service = new CsLogParsingService();
        var logPath = Path.Combine("..", "..", "..", "..", "GoodCrocobot", "NAVIvsVitaGF-Nuke.txt");

        Assert.True(File.Exists(logPath), $"Log file not found at {Path.GetFullPath(logPath)}");

        await using var fileStream = File.OpenRead(logPath);
        using var streamReader = new StreamReader(fileStream);
        return await service.ParseAsync(streamReader);
    }

    [Fact]
    public async Task ParseLog_ShouldMaintainStableTeamsAndScores()
    {
        // Act
        var stats = await GetParsedStatsAsync();

        // Assert
        Assert.NotNull(stats.TeamA.Name);
        Assert.NotNull(stats.TeamB.Name);

        var rounds = stats.Timeline.Where(x => x.RoundNumber >= 1).ToList();

        foreach (var snapshot in rounds)
        {
            Assert.True(snapshot.TeamAState.Players.Count == 5);
            Assert.True(snapshot.TeamBState.Players.Count == 5);
        }
        var prevScoreA = 0;
        var prevScoreB = 0;

        foreach (var snapshot in rounds)
        {
            var currentScoreA = snapshot.TeamAScore ?? 0;
            var currentScoreB = snapshot.TeamBScore ?? 0;

            Assert.True(
                currentScoreA >= prevScoreA,
                $"Round {snapshot.RoundNumber}: TeamA Score decreased"
            );
            Assert.True(
                currentScoreB >= prevScoreB,
                $"Round {snapshot.RoundNumber}: TeamB Score decreased"
            );

            prevScoreA = currentScoreA;
            prevScoreB = currentScoreB;
        }

        // Verify stats are reset at the beginning of the match (Direct check)
        var matchStartSnapshot = stats.Timeline.FirstOrDefault(x =>
            x is { RoundNumber: 1, Type: EventType.RoundStart }
        );
        if (matchStartSnapshot != null)
        {
            var allPlayers = matchStartSnapshot.TeamAState.Players.Values.Concat(
                matchStartSnapshot.TeamBState.Players.Values
            );

            foreach (var p in allPlayers)
            {
                Assert.Equal(0, p.Kills);
                Assert.Equal(0, p.Deaths);
                Assert.Equal(0, p.Assists);
                Assert.Equal(0, p.Headshots);
                Assert.Equal(0, p.DamageDealt);
                Assert.Equal(0, p.DamageReceived);
                Assert.True(p.IsAlive);
            }
        }
    }

    [Fact]
    public async Task ParseLog_HalftimeSwap_ShouldMaintainScoreAndSwapSides()
    {
        // Act
        var stats = await GetParsedStatsAsync();

        // Assert
        var round15End = stats.Timeline.LastOrDefault(x =>
            x is { RoundNumber: 15, Type: EventType.RoundEnd }
        );
        var round16Action = stats.Timeline.FirstOrDefault(x =>
            x is { RoundNumber: 16, Type: EventType.Kill }
        );

        Assert.NotNull(round15End);
        Assert.NotNull(round16Action);

        // Scores should be preserved
        Assert.Equal(round15End.TeamAScore, round16Action.TeamAScore);
        Assert.Equal(round15End.TeamBScore, round16Action.TeamBScore);

        // Sides MUST be swapped
        Assert.Equal(round15End.CtTeamName, round16Action.TTeamName);
        Assert.Equal(round15End.TTeamName, round16Action.CtTeamName);
        Assert.NotEqual(round15End.CtTeamName, round16Action.CtTeamName);
    }
}
