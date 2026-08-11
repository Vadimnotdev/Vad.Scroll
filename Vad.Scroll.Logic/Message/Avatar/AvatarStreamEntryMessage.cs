using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Stream;

namespace Vad.Scroll.Logic.Message.Avatar
{
    public class AvatarStreamEntryMessage: PiranhaMessage
    {
        AvatarStreamEntry avatarStreamEntry = new();

        public override void Encode()
        {
            base.Encode();
            stream.WriteVInt(avatarStreamEntry.GetAvatarStreamEntryType());
            avatarStreamEntry.Encode(stream);
        }

        public void SetAvatarStreanEntry(AvatarStreamEntry entry)
        {
            avatarStreamEntry = entry;
        }

        public override int GetMessageType()
        {
            return 24412;
        }
    }
}
