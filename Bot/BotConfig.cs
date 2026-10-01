using DiscordPlayerCountBot.Enums;
namespace DiscordPlayerCountBot.Bot;

public class BotConfig
{
    public int UpdateTime { get; set; }
    public List<BotInformation> ServerInformation { get; set; } = [];
    public Dictionary<string, string> ApplicationTokens { get; set; } = [];
    public void CreateDefaults()
    {
    ServerInformation.Add(new()
    {
        Name = "Example Server",
        Address = "127.0.0.1:27015",
        Token = "DiscordTokenHere",
        Status = 0,
        UseNameAsLabel = false,
        ProviderType = DataProvider.A2S
    });

    UpdateTime = 30;

    ApplicationTokens.Add("RconPassword", "RconPasswordHere");
    }
}