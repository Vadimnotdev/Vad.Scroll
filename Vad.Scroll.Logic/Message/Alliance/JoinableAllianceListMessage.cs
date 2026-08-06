using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Alliance;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class JoinableAllianceListMessage: PiranhaMessage
    {
        List<AllianceHeaderEntry> allianceHeaderEntries = [];

        public override void Encode()
        {
            base.Encode();
            if (allianceHeaderEntries.Count > 0 )
            {
                for (int i = 0; i < allianceHeaderEntries.Count; i++)
                {
                    stream.WriteVInt(allianceHeaderEntries.Count);
                    allianceHeaderEntries[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteVInt(-1);
            }
        }

        public void SetAllianceHeaderentries(List<AllianceHeaderEntry> entries)
        {
            allianceHeaderEntries = entries;
        }

        public override int GetMessageType()
        {
            return 24304;
        }
    }
}
