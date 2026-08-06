using System.Globalization;
using Vad.Scroll.Titan.Logic.DataStream;

namespace Vad.Scroll.Logic.Entry.Alliance
{
    public class AllianceFullEntry
    {
        private string _allianceDescription;

        AllianceHeaderEntry allianceHeaderEntry = new();
        List<AllianceMemberEntry> allianceMemberEntries = [];

        public void Encode(ByteStream stream)
        {
            allianceHeaderEntry.Encode(stream);
            stream.WriteString(_allianceDescription);
            if(allianceMemberEntries.Count > 0)
            {
                stream.WriteVInt(allianceMemberEntries.Count);
                for (int i = 0; i < allianceMemberEntries.Count; i++)
                {
                    allianceMemberEntries[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteVInt(-1);
            }
        }

        public void SetAllianceDescription(string description)
        {
            _allianceDescription = description;
        }

        public void SetAllianceHeaderEntry(AllianceHeaderEntry entry)
        {
            allianceHeaderEntry = entry;
        }

        public void SetAllianceMemberEntries(List<AllianceMemberEntry> entries)
        {
            allianceMemberEntries = entries;
        }
    }
}
