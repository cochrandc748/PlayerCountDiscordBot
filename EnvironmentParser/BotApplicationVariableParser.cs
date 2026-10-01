using DiscordPlayerCountBot.EnvironmentParser.Base;

namespace DiscordPlayerCountBot.EnvironmentParser;

public class BotApplicationVariableParser
    : EnvironmentParserBase<Dictionary<string, string>>
{
    public override string GetKey() => "BOT_APPLICATION_VARIABLES";

    public override Dictionary<string, string> ParseTyped(
        string? environmentVariable)
    {
        if (string.IsNullOrWhiteSpace(environmentVariable))
            return [];

        var result = new Dictionary<string, string>();

        foreach (var pair in environmentVariable.Split(
            ';',
            StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split(',', 2);

            if (parts.Length != 2 || string.IsNullOrWhiteSpace(parts[0]))
            {
                throw new FormatException(
                    "Application variables must use the format Key,Value;Key,Value.");
            }

            result[parts[0].Trim()] = parts[1].Trim();
        }

        return result;
    }
}