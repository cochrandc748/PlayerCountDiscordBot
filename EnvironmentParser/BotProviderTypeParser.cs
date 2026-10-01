using DiscordPlayerCountBot.EnvironmentParser.Base;
using DiscordPlayerCountBot.Enums;

namespace DiscordPlayerCountBot.EnvironmentParser;

public class BotProviderTypeParser : EnvironmentParserBase<IEnumerable<DataProvider>>
{
    public override string GetKey() => "BOT_PROVIDERTYPES";

    public override IEnumerable<DataProvider> ParseTyped(string? environmentVariable)
    {
        return environmentVariable?.Split(";")
            .Select(value => Enum.Parse<DataProvider>(value, true))
            ?? [];
    }
}