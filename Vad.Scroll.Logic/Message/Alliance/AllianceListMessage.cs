using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Alliance;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class AllianceListMessage: PiranhaMessage
    {
        private string _searchString;
        List<AllianceHeaderEntry> allianceHeaderEntries = [];

        public override void Encode()
        {
            base.Encode();
            stream.WriteString(_searchString);
            if (allianceHeaderEntries.Count > 0)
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

        public void SetSearchString(string searchString)
        {
            _searchString = searchString;
        }

        public void SetAllianceHeaderEntries(List<AllianceHeaderEntry> entries)
        {
            allianceHeaderEntries = entries;
        }

        public override int GetMessageType()
        {
            return 24310;
        }
    }
}
