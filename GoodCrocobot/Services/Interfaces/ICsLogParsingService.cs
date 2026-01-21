using GoodCrocobot.Models;

namespace GoodCrocobot.Services.Interfaces;

public interface ICsLogParsingService
{
    Task<MatchStats> ParseAsync(StreamReader reader);
}
