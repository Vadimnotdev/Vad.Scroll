namespace Vad.Scroll.Logic.Message
{
    using Vad.Scroll.Logic.Message;
    using Vad.Scroll.Logic.Message.ActivityLog;
    using Vad.Scroll.Logic.Message.Alliance;
    using Vad.Scroll.Logic.Message.Auth;
    using Vad.Scroll.Logic.Message.Avatar;
    using Vad.Scroll.Logic.Message.Friends;
    using Vad.Scroll.Logic.Message.GameCenter;
    using Vad.Scroll.Logic.Message.Home;
    using Vad.Scroll.Logic.Message.Mission;
    using Vad.Scroll.Logic.Message.Ranking;
    using Vad.Scroll.Logic.Message.RoyalTV;
    using Vad.Scroll.Titan.Logic.Message;

    public class LogicScrollMessageFactory : LogicMessageFactory
    {
        public static LogicScrollMessageFactory Instance;

        static LogicScrollMessageFactory()
        {
            Instance = new LogicScrollMessageFactory();
        }


        private readonly Dictionary<int, Type> _allMessages;
        public LogicScrollMessageFactory() : base()
        {
            _allMessages = new Dictionary<int, Type> {
                { 10101, typeof(LoginMessage) },
                { 10108, typeof(KeepAliveMessage)},
                {10513, typeof(AskForPlayingFacebookFriendsMessage)},
                {14405, typeof(AskForAvatarStreamMessage) },
                {10107, typeof(ClientCapabilitiesMessage) },
                {14402, typeof(AskForTVContentMessage) },
                {14406, typeof (AskForBattleReplayStreamMessage) },
                {10113, typeof(SetDeviceTokenMessage) },
                {14212, typeof(BindGamecenterAccountMessage) },
                {14113, typeof(VisitHomeMessage) },
                {14104, typeof(StartMissionMessage) },
                {14403, typeof(AskForAvatarRankingListMessage) },
                {14404, typeof(AskForAvatarLocalRankingListMessage) },
                {14401, typeof(AskForAllianceRankingListMessage) },
                {14303, typeof(AskForJoinableAlliancesListMessage) },
                {14302, typeof(AskForAllianceDataMessage) },
                {14324, typeof(SearchAlliancesMessage) },
                {14305, typeof(JoinAllianceMessage) },
                {14102, typeof(EndClientTurnMessage) },
                {14315, typeof(ChatToAllianceStreamMessage) },
                {14308, typeof(LeaveAllianceMessage) },
                {14301, typeof(CreateAllianceMessage) },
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