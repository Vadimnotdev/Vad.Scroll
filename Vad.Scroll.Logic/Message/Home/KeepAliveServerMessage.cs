using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;

namespace Vad.Scroll.Logic.Message.Home
{
    public class KeepAliveServerMessage : PiranhaMessage
    {

        public override void Encode()
        {

        }

        public override int GetMessageType()
        {
            return 20108;
        }

    }
}