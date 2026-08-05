using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Ranking;

namespace Vad.Scroll.Logic.Message.Ranking
{
    public class AllianceLocalRankingListMessage : PiranhaMessage
    {
        List<AllianceRankingEntry> allianceRankingEntries = [];

        public override void Encode()
        {
            base.Encode();
            if (allianceRankingEntries.Count > 0)
            {
                stream.WriteInt(allianceRankingEntries.Count);
                for (int i = 0; i < allianceRankingEntries.Count; i++)
                {
                    allianceRankingEntries[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteInt(-1);
            }

        }

        public void SetAllianceRankingEntrues(List<AllianceRankingEntry> entry)
        {
            allianceRankingEntries = entry;
        }

        public override int GetMessageType()
        {
            return 24402;
        }
    }
}
