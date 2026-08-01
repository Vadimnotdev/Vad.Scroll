using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Message.Auth
{
    public class KeepAliveMessage : PiranhaMessage
    {
        public override void Decode()
        {
            base.Decode();

        }


        public override int GetMessageType()
        {
            return 10108;
        }
    }
}
