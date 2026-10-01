using DiscordPlayerCountBot.ViewModels;

namespace DiscordPlayerCountBot.Services.Rcon.Parser;

public interface IRconInformationParser
{
    public BaseViewModel Parse(string message);
}