using Vad.Scroll.Logic.Avatar;
using Vad.Scroll.Logic.Home;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Message.Home
{
    public class OwnHomeDataMessage : PiranhaMessage
    {
        public LogicClientHome _logicClientHome = new();
        public LogicClientAvatar _logicClientAvatar = new();
        private int _RandomSeed;

        public OwnHomeDataMessage() : base(0)
        {
        }

        public override void Encode()
        {
            base.Encode();
            _logicClientHome.Encode(stream);
            _logicClientAvatar.Encode(stream);
            this.stream.WriteVInt(_RandomSeed);
        }

        public void SetLogicClientHome(LogicClientHome logicClientHome)
        {
            _logicClientHome = logicClientHome;
        }

        public void SetLogicClientAvatar(LogicClientAvatar logicClientAvatar)
        {
            _logicClientAvatar = logicClientAvatar;
        }

        public void SetRandomSeed(int seed)
        {
            _RandomSeed = seed;
        }

        public override int GetMessageType()
        {
            return 24101;
        }

    }
}
