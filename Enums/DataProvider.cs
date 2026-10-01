using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace DiscordPlayerCountBot.Enums;

[JsonConverter(typeof(StringEnumConverter))]
public enum DataProvider
{
    A2S,
    RCON
}
