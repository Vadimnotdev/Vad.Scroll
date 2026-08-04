using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Home;
using Vad.Scroll.Logic.Avatar;

namespace Vad.Scroll.Logic.Message.Home
{
    public class VisitedHomeDataMessage: PiranhaMessage
    {
        private int _secondsSinceLastSave;
        LogicClientHome logicClientHome = new();
        LogicClientAvatar logicClientAvatar = new();
        LogicClientAvatar visitorAvatar = new();

        public override void Encode()
        {
            base.Encode();
            stream.WriteVInt(_secondsSinceLastSave);
            logicClientHome.Encode(stream);
            logicClientAvatar.Encode(stream);
            if (visitorAvatar == null)
            {
                stream.WriteBoolean(false);
            }
            else
            {
                stream.WriteBoolean(true);
                visitorAvatar.Encode(stream);
            }
            

        }

        public void SetSecondsSinceLastSave(int seconds)
        {
            _secondsSinceLastSave = seconds;
        }

        public void SetLogicClientHome(LogicClientHome home)
        {
            logicClientHome = home;
        }

        public void SetLogicClientAvatar(LogicClientAvatar avatar)
        {
            logicClientAvatar = avatar;
        }

        public void SetVisitorAvatar(LogicClientAvatar avatar)
        {
            visitorAvatar = avatar;
        }

        public override int GetMessageType()
        {
            return 24113;
        }
    }
}
