using DiscordPlayerCountBot.Attributes;
using DiscordPlayerCountBot.Bot;
using DiscordPlayerCountBot.Enums;
using DiscordPlayerCountBot.Providers.Base;
using DiscordPlayerCountBot.Services.A2S;
using DiscordPlayerCountBot.ViewModels;

namespace DiscordPlayerCountBot.Providers;

[Name("A2S")]
public class A2SProvider(A2SService service) : ServerInformationProvider
{
    public override DataProvider GetRequiredProviderType()
    {
        return DataProvider.A2S;
    }

    public async override Task<BaseViewModel?> GetServerInformation(BotInformation information, Dictionary<string, string> applicationVariables)
    {
        try
        {
            var addressAndPort = information.GetAddressAndPort();
            var response = await service.GetQueryResponse(addressAndPort.Item1, addressAndPort.Item2);

            if (response == null)
            {
                throw new ApplicationException($" Failed to get a Server Information response from Steam Query.");
            }

            HandleLastException(information);

            return response;
        }
        catch (Exception e)
        {
            HandleException(information, e);
            return null;
        }
    }
}