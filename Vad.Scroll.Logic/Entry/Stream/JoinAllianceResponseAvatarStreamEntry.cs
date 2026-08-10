using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Stream
{
    public class JoinAllianceResponseAvatarStreamEntry: AvatarStreamEntry
    {
        private LogicLong _allianceId;
        private string _allianceName;
        private int _allianceBadgeData;
        private string _message;
        private LogicLong _senderHomeId;

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteLong(_allianceId);
            encoder.WriteString(_allianceName);
            ByteStreamHelper.WriteDataReference(encoder, 16, _allianceBadgeData);
            encoder.WriteString(_message);
            if (_senderHomeId  != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(_senderHomeId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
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

        public void SetMessage(string message)
        {
            _message = message;
        }

        public void SetSenderHomeId(LogicLong id)
        {
            _senderHomeId = id;
        }

        public override int GetAvatarStreamEntryType()
        {
            return 3;
        }
    }
}
