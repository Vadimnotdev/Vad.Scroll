using Vad.Scroll.Titan.Logic.DataStream;

namespace Vad.Scroll.Logic.Entry.Stream
{
    public class ChatStreamEntry: StreamEntry
    {
        private string _message;

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteString(_message);
        }

        public void SetMessage(string message)
        {
            _message = message;
        }

        public override int GetStreamEntryType()
        {
            return 2;
        }
    }
}
