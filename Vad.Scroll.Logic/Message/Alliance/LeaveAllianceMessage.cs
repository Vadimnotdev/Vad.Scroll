using Vad.Scroll.Titan.Logic.Message;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class LeaveAllianceMessage: PiranhaMessage
    {
        public override void Decode()
        {
            base.Decode();
        }

        public override int GetMessageType()
        {
            return 14308;
        }
    }
}
