using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Logic.Helper;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Entry.Stream
{
    public class AllianceEventStreamEntry: StreamEntry
    {
        private int _eventType;
        private LogicLong _eventActionerId;
        private string _eventUserName;

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(_eventType); //1 = Kick 2 = user accepted 3 =  user joined 4 = user left 5 = user promoted 6 = user demoted
            ByteStreamHelper.EncodeLogicLong(encoder, _eventActionerId);
            encoder.WriteString(_eventUserName);
        }

        public void SetEventType(int type)
        {
            _eventType = type;
        }

        public void SetEventActionerId(LogicLong id)
        {
            _eventActionerId = id;
        }

        public void SetEventUserName(string name)
        {
            _eventUserName = name;
        }

        public override int GetStreamEntryType()
        {
            return 4;
        }
    }
}
