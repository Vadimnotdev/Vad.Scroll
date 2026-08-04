using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Ranking
{
    public class AvatarRankingEntry
    {
        RankingEntry rankingEntry = new();

        private int _expLevel;
        private int _attackWinCount;
        private int _attackLoseCount;
        private int _defenseWinCount;
        private int _defenseLoseCount;
        private string _country;
        private LogicLong _homeId;
        private bool _isInAlliance;
        private LogicLong _allianceId;
        private string _allianceName;
        private int _allianceBadgeData;

        public void Encode(ChecksumEncoder encoder)
        {
            rankingEntry.Encode(encoder);
            encoder.WriteVInt(_expLevel);
            encoder.WriteVInt(1);
            encoder.WriteVInt(2);
            encoder.WriteVInt(3);
            encoder.WriteVInt(4);
            encoder.WriteString(_country);
            encoder.WriteLong(_homeId);
            encoder.WriteBoolean(_isInAlliance);
            if (_isInAlliance == true)
            {
                encoder.WriteLong(_allianceId);
                encoder.WriteString(_allianceName);
                ByteStreamHelper.WriteDataReference(encoder, 16, _allianceBadgeData);
            }
        }

        public void SetRankingEntry(RankingEntry entry)
        {
            rankingEntry = entry;
        }

        public void SetExpLevel(int level)
        {
            _expLevel = level;
        }

        public void SetCountry(string country)
        {
            _country = country;
        }

        public void SetHomeId(LogicLong id)
        {
            _homeId = id;
        }

        public void SetIsInAlliance(bool isIn)
        {
            _isInAlliance = isIn;
        }

        public void SetAllianceId(LogicLong id)
        {
            _allianceId = id;
        }

        public void SetAllianceName(string name)
        {
            _allianceName = name;
        }

        public void SetAllianceBadge(int badge)
        {
            _allianceBadgeData = badge;
        }

    }
}
