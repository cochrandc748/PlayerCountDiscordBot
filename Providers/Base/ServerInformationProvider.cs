using DiscordPlayerCountBot.Attributes;
using DiscordPlayerCountBot.Bot;
using DiscordPlayerCountBot.Enums;
using DiscordPlayerCountBot.ViewModels;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace DiscordPlayerCountBot.Providers.Base;

public abstract class ServerInformationProvider : LoggableClass, IServerInformationProvider
{
    // One provider instance is shared by every bot, so failure state is kept per bot.
    // Key: bot Id. Value: message of the last error logged for that bot.
    private readonly ConcurrentDictionary<Guid, string> LastErrors = new();

    public abstract Task<BaseViewModel?> GetServerInformation(BotInformation information, Dictionary<string, string> applicationVariables);

    protected void HandleLastException(BotInformation information)
    {
        if (LastErrors.TryRemove(information.Id, out _))
        {
            Info($"{information.Name} ({information.Address}) recovered.");
        }
    }

    protected void HandleException(BotInformation information, Exception e)
    {
        var server = $"{information.Name} ({information.Address})";
        var label = AttributeHelper.GetNameFromAttribute(this);

        string message;
        Exception? detail = null;

        switch (e)
        {
            case TimeoutException:
            case TaskCanceledException:
                message = $"{server} timed out.";
                break;
            case SocketException socketException:
                message = $"{server} is not responding ({socketException.SocketErrorCode}).";
                break;
            case KeyNotFoundException:
                message = $"{server}: an application variable is missing from configuration.";
                break;
            case HttpRequestException requestException:
                message = $"{server}: {label} has failed to respond. {requestException.Message}";
                break;
            case WebException { Status: WebExceptionStatus.Timeout }:
                message = $"{server} timed out.";
                break;
            case WebException { Status: WebExceptionStatus.ConnectFailure }:
                message = $"{server}: could not connect to {label}.";
                break;
            case ApplicationException applicationException:
                message = $"{server}: {applicationException.Message.Trim()}";
                break;
            default:
                message = $"{server}: error speaking with {label}. {e.Message}";
                detail = e;
                break;
        }

        // Log each distinct problem once per server until it recovers.
        if (LastErrors.TryGetValue(information.Id, out var last) && last == message)
            return;

        LastErrors[information.Id] = message;

        if (detail == null && message.EndsWith("timed out."))
            Warn(message);
        else
            Error(message, null, detail);
    }

    public abstract DataProvider GetRequiredProviderType();
}
