using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Ranking
{
    public class AllianceRankingEntry
    {
        RankingEntry rankingEntry = new();
        private int _allianceBadgeData;
        private int _region;
        private int _numberOfMembers;

        public void Encode(ChecksumEncoder encoder)
        {
            rankingEntry.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, 16, _allianceBadgeData);
            ByteStreamHelper.WriteDataReference(encoder, 57, _region);
            encoder.WriteVInt(_numberOfMembers);

        }

        public void SetRankingentry(RankingEntry entry)
        {
            rankingEntry = entry;
        }

        public void SetAllianceBadge(int badge)
        {
            _allianceBadgeData = badge;
        }

        public void SetRegion(int region)
        {
            _region = region;
        }

        public void SetNumberOfMembers(int count)
        {
            _numberOfMembers = count;
        }
    }
}
