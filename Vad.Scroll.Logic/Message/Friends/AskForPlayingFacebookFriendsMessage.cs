using Vad.Scroll.Titan.Logic.Message;

namespace Vad.Scroll.Logic.Message.Friends
{
    public class AskForPlayingFacebookFriendsMessage : PiranhaMessage
    {
        private int _facebookIds;
        private string _name;
        public override void Decode()
        {
            base.Decode();
            _facebookIds = stream.ReadVInt();
            for (int i = 0; i < _facebookIds; i++)
            {
                _name = stream.ReadString();
            }
        }


        public override int GetMessageType()
        {
            return 10513;
        }
    }
}
