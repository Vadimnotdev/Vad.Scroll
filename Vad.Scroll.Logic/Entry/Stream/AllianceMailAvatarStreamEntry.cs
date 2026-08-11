using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Stream
{
    public class AllianceMailAvatarStreamEntry: AvatarStreamEntry
    {
        private string _message;
        private LogicLong _senderHomeId;
        private string _title;
        private LogicLong _allainceId;
        private string _allainceName;
        private int _allianceBadgeData;

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteString(_message);
            if (_senderHomeId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(_senderHomeId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
            encoder.WriteString(_title);
            encoder.WriteLong(_allainceId);
            encoder.WriteString(_allainceName);
            ByteStreamHelper.WriteDataReference(encoder, 16, _allianceBadgeData);
        }

        public void SetMessage(string message)
        {
            _message = message;
        }

        public void SetSenderHomeId(LogicLong id)
        {
            _senderHomeId = id;
        }

        public void SetTitle(string title)
        {
            _title = title;
        }

        public void SetAllianceId(LogicLong id)
        {
            _allainceId = id;
        }

        public void SetAllianceName(string name)
        {
            _allainceName = name;
        }

        public void SetAllianceBadge(int badge)
        {
            _allianceBadgeData = badge;
        }

        public override int GetAvatarStreamEntryType()
        {
            return 6;
        }
    }
}
