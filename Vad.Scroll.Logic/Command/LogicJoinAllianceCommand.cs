using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Command
{
    public class LogicJoinAllianceCommand : LogicServerCommand
    {
        private LogicLong _allianceId;
        private string _allianceName;
        private int _allianceBadgeData;
        private bool _isAllianceOwner;

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(_allianceId);
            encoder.WriteString(_allianceName);
            ByteStreamHelper.WriteDataReference(encoder, 16, _allianceBadgeData);
            encoder.WriteBoolean(_isAllianceOwner);
            base.Encode(encoder);
        }

        public void SetAllianceId(LogicLong id)
        {
            _allianceId = id;
        }

        public void SetAllainceName(string name)
        {
            _allianceName = name;
        }

        public void SetAllainceBadge(int badge)
        {
            _allianceBadgeData = badge;
        }

        public void SetIsAllianceOwner(bool isOwner)
        {
            _isAllianceOwner = isOwner;
        }

        public override int GetCommandType()
        {
            return 209;
        }
    }
}
