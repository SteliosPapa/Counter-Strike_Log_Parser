using System.Globalization;
using GoodCrocobot.Constants;

namespace GoodCrocobot.Services.Helpers;

public static class LogHelper
{
    public static bool IsValidLogFile(Stream stream)
    {
        try
        {
            if (!stream.CanSeek)
                return true;

            var initialPos = stream.Position;
            using var reader = new StreamReader(stream, leaveOpen: true);

            for (int i = 0; i < 20; i++)
            {
                var line = reader.ReadLine();
                if (line == null)
                    break;
                if (LogPatterns.LogTimestamp().IsMatch(line))
                {
                    stream.Position = initialPos;
                    return true;
                }
            }

            stream.Position = initialPos;
            return false;
        }
        catch
        {
            return false;
        }
    }

    public static DateTime? ParseTimestamp(ReadOnlySpan<char> timestampSpan)
    {
        return DateTime.TryParseExact(
            timestampSpan,
            "MM/dd/yyyy - HH:mm:ss",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var dt
        )
            ? dt
            : null;
    }
}
