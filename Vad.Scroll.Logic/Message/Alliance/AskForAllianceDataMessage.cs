using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class AskForAllianceDataMessage: PiranhaMessage
    {
        private LogicLong _allianceId;

        public override void Decode()
        {
            base.Decode();
            _allianceId = stream.ReadLong();
        }

        public LogicLong GetAllianceId()
        {
            return _allianceId;
        }

        public override int GetMessageType()
        {
            return 14302;
        }
    }
}
