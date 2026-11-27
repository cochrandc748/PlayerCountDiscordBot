using DiscordPlayerCountBot.Bot;
using DiscordPlayerCountBot.Enums;
using DiscordPlayerCountBot.ViewModels;

namespace DiscordPlayerCountBot.Providers.Base;

public interface IServerInformationProvider
{

    Task<BaseViewModel?> GetServerInformation(BotInformation information, Dictionary<string, string> applicationVariables);
    DataProvider GetRequiredProviderType();
}