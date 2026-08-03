using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Message.Home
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
