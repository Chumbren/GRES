using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace GRES.Services.PreInitilization.Network;

public class NetworkService : IPreInitilizationService
{

    #pragma warning disable CA1822
    public async Task<string?> GetLocalAddressAsync()
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
        await socket.ConnectAsync("8.8.8.8", 65530);
        
        var endpoint = socket.LocalEndPoint as IPEndPoint;
        var address = endpoint?.Address.ToString();

        return address;
    }
    #pragma warning restore CA1822
}
