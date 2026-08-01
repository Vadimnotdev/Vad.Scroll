namespace Vad.Scroll.Logic.Message
{
    using Vad.Scroll.Logic.Message;
    using Vad.Scroll.Titan.Logic.Message;
    using Vad.Scroll.Logic.Message.Auth;
    using Vad.Scroll.Logic.Message.Friends;
    public class LogicGameMessageFactory : LogicMessageFactory
    {
        public static LogicGameMessageFactory Instance;

        static LogicGameMessageFactory()
        {
            Instance = new LogicGameMessageFactory();
        }


        private readonly Dictionary<int, Type> _allMessages;
        public LogicGameMessageFactory() : base()
        {
            _allMessages = new Dictionary<int, Type> {
                { 10101, typeof(LoginMessage) },
                { 10108, typeof(KeepAliveMessage)},
                {10513, typeof(AskForPlayingFacebookFriendsMessage)}
            };
        }

        public override PiranhaMessage? CreateMessageByType(int messageType)
        {
            if (_allMessages.ContainsKey(messageType))
            {
                return Activator.CreateInstance(_allMessages[messageType]) as PiranhaMessage;
            }
            else
            {
                return null;
            }
        }

        public void Destruct()
        {
            throw new NotImplementedException();
        }
    }
}