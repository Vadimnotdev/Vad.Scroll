using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Server.Network.Connection
{
    public interface IConnectionListener
    {
        public delegate ValueTask SendCallback(Memory<byte> buffer);
        public delegate Task ReceiveCallback(PiranhaMessage message);

        SendCallback OnSend { set; }
        ReceiveCallback RecvCallback { set; }

        ValueTask<int> OnReceive(Memory<byte> buffer, int size);

        Task Send(PiranhaMessage message);
    }
}
