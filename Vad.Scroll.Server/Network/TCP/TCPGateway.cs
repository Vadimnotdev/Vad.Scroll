using System.Net;
using System.Net.Sockets;
using Microsoft.VisualBasic;
using Vad.Scroll.Server.Network.Connection;
using Vad.Scroll.Server.Network.Extensions;

namespace Vad.Scroll.Server.Network.TCP;

internal class TCPGateway
{
    private Socket _socket;

    private Task _listenTask;
    private CancellationTokenSource _tokenSource;
    private ClientConnectionManager _manager;


    public TCPGateway()
    {
        _socket = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        _tokenSource = new();
        _manager = new();

    }

    public void Start()
    {
        _socket.Bind(new IPEndPoint(IPAddress.Any, 9339));
        _socket.Listen(100);

        _listenTask = HandleAsync(_tokenSource.Token);
    }

    private async Task HandleAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            Socket? client = await _socket.AcceptSocketAsync(token);
            if (client == null) break;

            _manager.OnConnect(client);
        }
    }

}