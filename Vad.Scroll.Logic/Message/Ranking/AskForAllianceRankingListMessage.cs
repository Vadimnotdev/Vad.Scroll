using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Message.Ranking
{
    public class AskForAllianceRankingListMessage: PiranhaMessage
    {
        private bool _localRanking;
        private LogicLong _allianceId;

        public override void Decode()
        {
            base.Decode();
            _localRanking = stream.ReadBoolean();
            bool result = stream.ReadBoolean();
            if (result == true)
            {
                _allianceId = stream.ReadLong();
            }
        }

        public LogicLong GetAllianceId(LogicLong id)
        {
            return _allianceId;
        }

        public bool GetLocalRanking()
        {
            return _localRanking;
        }

        public override int GetMessageType()
        {
            return 14401;
        }
    }
}
