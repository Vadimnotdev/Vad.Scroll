using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Message.Ranking
{
    public class AskForAvatarLocalRankingListMessage : PiranhaMessage
    {
        private LogicLong _homeId;

        public override void Decode()
        {
            base.Decode();
            bool result = stream.ReadBoolean();
            if (result == true)
            {
                _homeId = stream.ReadLong();
            }
        }

        public LogicLong GetHomeId()
        {
            return _homeId;
        }

        public override int GetMessageType()
        {
            return 14404;
        }
    }
}
