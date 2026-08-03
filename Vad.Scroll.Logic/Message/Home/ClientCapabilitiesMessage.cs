using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Message.Home
{
    public class ClientCapabilitiesMessage : PiranhaMessage
    {
        private int _ping;

        public override void Decode()
        {
            base.Decode();
            _ping = stream.ReadVInt();

        }

        public int GetPing()
        {
            return _ping;
        }
        public override int GetMessageType()
        {
            return 10107;
        }
    }
}
