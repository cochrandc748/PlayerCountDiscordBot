using DiscordPlayerCountBot.ViewModels;
using System.Net.Sockets;
using System.Text;

namespace DiscordPlayerCountBot.Services.A2S;

public class A2SService : IA2SService
{
    public async Task<BaseViewModel> GetQueryResponse(string address, int port)
    {
        var response = await QueryA2SInfo(address, port);

        var model = new BaseViewModel()
        {
            Address = address,
            Port = port,
            Players = response.Players,
            MaxPlayers = response.MaxPlayers,
            QueuedPlayers = 0
        };

        return model;
    }

    private static async Task<A2SInfoResponse> QueryA2SInfo(string address, int port)
    {
        using var udp = new UdpClient();

        udp.Client.ReceiveTimeout = 5000;

        byte[] request = BuildInfoRequest();

        await udp.SendAsync(request, request.Length, address, port);

        var receiveTask = udp.ReceiveAsync();
        var timeoutTask = Task.Delay(5000);

        var completed = await Task.WhenAny(receiveTask, timeoutTask);

        if (completed == timeoutTask)
            throw new TimeoutException("Steam Query timed out.");

        var result = await receiveTask;
        byte[] data = result.Buffer;

        if (data.Length < 5)
            throw new Exception("Invalid A2S response.");

        // A2S challenge response: FF FF FF FF 41 <challenge>
        if (data[4] == 0x41)
        {
            if (data.Length < 9)
                throw new Exception("Invalid A2S challenge response.");

            byte[] challenge = new byte[4];
            Array.Copy(data, 5, challenge, 0, 4);

            request = BuildInfoRequest(challenge);

            await udp.SendAsync(request, request.Length, address, port);

            receiveTask = udp.ReceiveAsync();
            timeoutTask = Task.Delay(5000);

            completed = await Task.WhenAny(receiveTask, timeoutTask);

            if (completed == timeoutTask)
                throw new TimeoutException("Steam Query timed out after challenge.");

            result = await receiveTask;
            data = result.Buffer;
        }

        // Standard A2S_INFO response type is 0x49
        if (data.Length < 6 || data[4] != 0x49)
            throw new Exception(
                $"Unexpected A2S response type: 0x{(data.Length > 4 ? data[4] : 0):X2}");

        int offset = 5;

        // Protocol byte
        offset++;

        string serverName = ReadNullTerminatedString(data, ref offset);
        string map = ReadNullTerminatedString(data, ref offset);
        string folder = ReadNullTerminatedString(data, ref offset);
        string game = ReadNullTerminatedString(data, ref offset);

        // AppID - UInt16
        if (offset + 2 > data.Length)
            throw new Exception("A2S response ended before AppID.");

        offset += 2;

        if (offset + 2 > data.Length)
            throw new Exception("A2S response ended before player counts.");

        int players = data[offset++];
        int maxPlayers = data[offset++];

        return new A2SInfoResponse
        {
            Players = players,
            MaxPlayers = maxPlayers
        };
    }

    private static byte[] BuildInfoRequest(byte[]? challenge = null)
    {
        var request = new List<byte>
        {
            0xFF, 0xFF, 0xFF, 0xFF,
            0x54
        };

        request.AddRange(Encoding.ASCII.GetBytes("Source Engine Query"));
        request.Add(0x00);

        if (challenge != null)
            request.AddRange(challenge);

        return request.ToArray();
    }

    private static string ReadNullTerminatedString(byte[] data, ref int offset)
    {
        int start = offset;

        while (offset < data.Length && data[offset] != 0)
            offset++;

        if (offset >= data.Length)
            throw new Exception("Malformed A2S string response.");

        string value = Encoding.UTF8.GetString(data, start, offset - start);

        offset++;

        return value;
    }

    private class A2SInfoResponse
    {
        public int Players { get; set; }
        public int MaxPlayers { get; set; }
    }
}