using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Stream;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class AllianceStreamMessage : PiranhaMessage
    {
        List<StreamEntry> streamEntries;

        public AllianceStreamMessage()
        {
            streamEntries = new();
        }

        public override void Encode()
        {
            base.Encode();

            if (streamEntries.Count != 0)
            {
                stream.WriteVInt(streamEntries.Count);

                for (int i = 0; i < streamEntries.Count; i++)
                {
                    stream.WriteVInt(streamEntries[i].GetStreamEntryType());

                    streamEntries[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteVInt(-1);
            }
        }

        public void AddStreamEntry(StreamEntry entry)
        {
            streamEntries.Add(entry);
        }

        public override int GetMessageType()
        {
            return 24311;
        }

    }
}
