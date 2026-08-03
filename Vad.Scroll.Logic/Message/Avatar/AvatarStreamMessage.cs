using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Stream;

namespace Vad.Scroll.Logic.Message.Avatar
{
    public class AvatarStreamMessage: PiranhaMessage
    {
        private List<AvatarStreamEntry> avatarStreamEntries;

        public AvatarStreamMessage() 
        {
            avatarStreamEntries = [];
        } 

        public override void Encode()
        {
            base.Encode();
            if (avatarStreamEntries.Count == 0)
            {
                stream.WriteVInt(0);
            }
            else
            {
                stream.WriteVInt(avatarStreamEntries.Count);
                for(int i = 0; i < avatarStreamEntries.Count; i++)
                {
                    stream.WriteVInt(avatarStreamEntries[i].GetAvatarStreamEntryType());
                    avatarStreamEntries[i].Encode(stream);
                }
            }
        }

        public void SetAvatarStreamEntry(List<AvatarStreamEntry> entries) 
        {
            avatarStreamEntries = entries;
        }

        public override int GetMessageType()
        {
            return 24411;
        }
    }
}
