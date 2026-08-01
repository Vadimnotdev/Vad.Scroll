using Vad.Scroll.Logic.Entry.Friends;
using Vad.Scroll.Titan.Logic.Message;


namespace Vad.Scroll.Logic.Message.Friends
{
    public class FriendListMessage: PiranhaMessage
    {
        private List<FriendEntry> friendsList;

        private int _listType;

        public FriendListMessage()
        {
            friendsList = [];
        }

        public override void Encode()
        {
            base.Encode();
            stream.WriteInt(_listType);
            stream.WriteInt(friendsList.Count);
            if (friendsList.Count > 0)
            {
                for (int i = 0; i < friendsList.Count; i++)
                {
                    friendsList[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteInt(-1);
            }
            

        }

        public void SetListType(int type)
        {
            _listType = type;
        }

        public void SetFriendEntry(List<FriendEntry> entry)
        {
            friendsList = entry;
        }

        public override int GetMessageType()
        {
            return 20105;
        }
    }
}