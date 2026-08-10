using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Stream;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class AllianceStreamEntryMessage : PiranhaMessage
    {
        StreamEntry streamEntry = new();

        public override void Encode()
        {
            base.Encode();
            stream.WriteVInt(streamEntry.GetStreamEntryType());
            streamEntry.Encode(stream);
        }

        public void SetAllianceStreamEntry(StreamEntry entry)
        {
            streamEntry = entry;
        }

        public override int GetMessageType()
        {
            return 24312;
        }
    }
}