using DiscordPlayerCountBot.ViewModels;

namespace DiscordPlayerCountBot.Services.A2S;

public interface IA2SService
{
    Task<BaseViewModel> GetQueryResponse(string address, int port);
}
