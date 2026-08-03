using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Entry.Stream;
using System.Diagnostics.CodeAnalysis;

namespace Vad.Scroll.Logic.Message.ActivityLog
{
    public class BattleReportStreamMessage: PiranhaMessage
    {
        private List<BattleReportStreamEntry> battleReportStreamEntries = [];
        private LogicLong _homeId;

        public override void Encode()
        {
            base.Encode();
            stream.WriteLong(_homeId);
            if (battleReportStreamEntries.Count > 0 )
            {
                stream.WriteVInt(battleReportStreamEntries.Count);
                for (int i = 0; i < battleReportStreamEntries.Count; i++)
                {
                    stream.WriteVInt(battleReportStreamEntries[i].GetStreamEntryType());
                    battleReportStreamEntries[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteVInt(-1);
            }
        }

        public void SetBattleReportsEntries(List<BattleReportStreamEntry> entries)
        {
            battleReportStreamEntries = entries;
        }

        public void SetHomeId(LogicLong id)
        {
            _homeId = id;
        }

        public override int GetMessageType()
        {
            return 24413;
        }
    }
}
