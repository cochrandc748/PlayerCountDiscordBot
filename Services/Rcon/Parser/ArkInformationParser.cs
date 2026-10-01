using DiscordPlayerCountBot.Exceptions;
using DiscordPlayerCountBot.ViewModels;
using System.Text.RegularExpressions;

namespace DiscordPlayerCountBot.Services.Rcon.Parser;

public class ArkInformationParser : IRconInformationParser
{
    public BaseViewModel Parse(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ParsingException("ARK RCON returned an empty response.");
        }

        message = message.Trim();

        if (message.Equals("No Players Connected", StringComparison.OrdinalIgnoreCase))
        {
            return new BaseViewModel()
            {
                Players = 0,
                MaxPlayers = 0,
                QueuedPlayers = 0
            };
        }

        var oldFormatMatch = Regex.Match(
            message,
            @"There are (\d+)/(\d+) players online(?:.*\nQueue:\s+(\d+)\s+players waiting)?",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);

        if (oldFormatMatch.Success)
        {
            var players = int.Parse(oldFormatMatch.Groups[1].Value);
            var maxPlayers = int.Parse(oldFormatMatch.Groups[2].Value);
            var queuedPlayers =
                string.IsNullOrEmpty(oldFormatMatch.Groups[3].Value)
                    ? 0
                    : int.Parse(oldFormatMatch.Groups[3].Value);

            return new BaseViewModel()
            {
                Players = players,
                MaxPlayers = maxPlayers,
                QueuedPlayers = queuedPlayers
            };
        }

        // ASA ListPlayers returns one line per connected player.
        // We'll improve this once we capture a response with players online.
        var playerLines = message
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(line => Regex.IsMatch(line.Trim(), @"^\d+\.\s+"))
            .ToList();

        if (playerLines.Count > 0)
        {
            return new BaseViewModel()
            {
                Players = playerLines.Count,
                MaxPlayers = 0,
                QueuedPlayers = 0
            };
        }

        throw new ParsingException(
            $"Could not parse ARK/ASA RCON player response: {message}");
    }
}