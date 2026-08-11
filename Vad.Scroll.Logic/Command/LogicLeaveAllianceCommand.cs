using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Command
{
    public class LogicLeaveAllianceCommand: LogicServerCommand
    {
        private LogicLong _allianceId;
        private bool _isKick;

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(_allianceId);
            encoder.WriteBoolean(_isKick);
            base.Encode(encoder);
        }

        public void SetAllianceId(LogicLong id)
        {
            _allianceId = id;
        }

        public void SetIsKick(bool isKick)
        {
            _isKick = isKick;
        }


        public override int GetCommandType()
        {
            return 208;
        }
    }
}
