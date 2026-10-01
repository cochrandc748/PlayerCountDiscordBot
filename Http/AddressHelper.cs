namespace DiscordPlayerCountBot.Http;

public static class AddressHelper
{
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(10)
    };

    public static async Task<string> GetHostAddress()
    {
        var ipAddress = (await HttpClient
            .GetStringAsync("https://ifconfig.me/ip"))
            .Trim();

        if (string.IsNullOrWhiteSpace(ipAddress))
            throw new ApplicationException(
                "IP Address cannot be null. Host failed to resolve address.");

        return ipAddress;
    }

    public static async Task<string> ResolveAddress(string address)
    {
        var splitAddress = address.Split(':', 2);

        if (splitAddress.Length != 2)
            throw new FormatException(
                $"Address '{address}' must contain a port.");

        var resolvedAddress = await GetHostAddress();

        return $"{resolvedAddress}:{splitAddress[1]}";
    }
}