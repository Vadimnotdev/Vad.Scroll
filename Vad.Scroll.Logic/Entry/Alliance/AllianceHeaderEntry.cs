using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Alliance
{
    public class AllianceHeaderEntry
    {
        private LogicLong _allianceId;
        private string _allianceName;
        private int _allianceBadgeData;
        private int _allianceType;
        private int _numberOfMembers;
        private int _score;
        private int _requiredScore;
        private int _donations;
        private int _locale;
        private int _region;

        public void Encode(ByteStream stream)
        {
            stream.WriteLong(_allianceId);
            stream.WriteString(_allianceName);
            ByteStreamHelper.WriteDataReference(stream, 16, _allianceBadgeData);
            stream.WriteVInt(_allianceType);
            stream.WriteVInt(_numberOfMembers);
            stream.WriteVInt(_score);
            stream.WriteVInt(_requiredScore);
            stream.WriteVInt(0);
            stream.WriteVInt(0);
            stream.WriteVInt(0);
            stream.WriteVInt(0);
            stream.WriteVInt(_donations);
            stream.WriteVInt(0);
            ByteStreamHelper.WriteDataReference(stream, 1, _locale);
            ByteStreamHelper.WriteDataReference(stream, 57, _region);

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

        public void SetAllianceType(int type)
        {
            _allianceType = type;
        }

        public void SetNumberOfMembers(int count)
        {
            _numberOfMembers = count;
        }

        public void SetScore(int score)
        {
            _score = score;
        }

        public void SetRequiredScore(int score)
        {
            _requiredScore = score;
        }

        public void SetDonations(int count)
        {
            _donations = count;
        }

        public void SetLocale(int locale)
        {
            _locale = locale;
        }

        public void SetRegion(int region)
        {
            _region = region;
        }

    }
}
