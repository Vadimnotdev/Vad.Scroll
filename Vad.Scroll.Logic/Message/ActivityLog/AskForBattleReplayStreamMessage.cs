using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;

namespace Vad.Scroll.Logic.Message.ActivityLog
{
    public class AskForBattleReplayStreamMessage : PiranhaMessage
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
            return 14406;
        }
    }
}
