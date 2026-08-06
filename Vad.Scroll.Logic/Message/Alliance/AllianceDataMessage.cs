using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Alliance;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class AllianceDataMessage: PiranhaMessage
    {
        AllianceFullEntry allianceFullEntry = new();

        public override void Encode()
        {
            base.Encode();
            allianceFullEntry.Encode(stream);
        }

        public void SetAllianceFullEnry(AllianceFullEntry entry)
        {
            allianceFullEntry = entry;
        }

        public override int GetMessageType()
        {
            return 24301;
        }
    }
}
