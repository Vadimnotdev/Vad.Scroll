using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Message.Home
{
    public class VisitHomeMessage: PiranhaMessage
    {
        private LogicLong _homeId;

        public override void Decode()
        {
            base.Decode();
            _homeId = stream.ReadLong();
        }

        public LogicLong GetHomeId()
        {
            return _homeId;
        }

        public override int GetMessageType()
        {
            return 14113;
        }
    }
}
