using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class CreateAllianceMessage: PiranhaMessage
    {
        private string _allianceName;
        private string _allianceDescription;
        private int _allianceBadgeData;
        private int _allianceType;
        private int _requiredScore;
        private int _region;

        public override void Decode()
        {
            base.Decode();
            _allianceName = stream.ReadString();
            _allianceDescription = stream.ReadString();
            _allianceBadgeData = ByteStreamHelper.ReadDataReference(stream);
            _allianceType = stream.ReadVInt();
            _requiredScore = stream.ReadVInt();
            _region = ByteStreamHelper.ReadDataReference(stream);
        }

        public string GetAllianceName()
        {
            return _allianceName;
        }

        public string GetAllianceDescription()
        {
            return _allianceDescription;
        }

        public int GetAllianceBadgeData()
        {
            return _allianceBadgeData;
        }

        public int GetAllianceType()
        {
            return _allianceType;
        }

        public int GetRequiredScore()
        {
            return _requiredScore;
        }

        public int GetRegion()
        {
            return _region;
        }

        public override int GetMessageType()
        {
            return 14301;
        }
    }
}
