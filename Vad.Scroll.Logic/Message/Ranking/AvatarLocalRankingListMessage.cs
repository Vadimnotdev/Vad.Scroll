using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.Ranking;

namespace Vad.Scroll.Logic.Message.Ranking
{
    public class AvatarLocalRankingListMessage : PiranhaMessage
    {
        List<AvatarRankingEntry> avatarRankingEntries = [];

        public override void Encode()
        {
            if (avatarRankingEntries.Count > 0)
            {
                stream.WriteVInt(avatarRankingEntries.Count);
                for (int i = 0; i < avatarRankingEntries.Count; i++)
                {
                    avatarRankingEntries[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteVInt(-1);
            }
        }

        public void SetAvatarRankEntries(List<AvatarRankingEntry> entries)
        {
            avatarRankingEntries = entries;
        }

        public override int GetMessageType()
        {
            return 24404;
        }
    }
}
