using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Stream;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class AllianceStreamMessage: PiranhaMessage
    {
        AllianceEventStreamEntry allianceEventStreamEntry = new();

        public override void Encode()
        {
            base.Encode();
            stream.WriteVInt(allianceEventStreamEntry.GetStreamentryType());
            allianceEventStreamEntry.Encode(stream);
        }

        public void SetAllianceEventStreamEntry(AllianceEventStreamEntry entry)
        {
            allianceEventStreamEntry = entry;
        }

        public override int GetMessageType()
        {
            return 24312;
        }
    }
}
