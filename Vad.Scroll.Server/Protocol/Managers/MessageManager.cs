using Microsoft.VisualBasic;
using Vad.Scroll.Logic.Avatar;
using Vad.Scroll.Logic.Entry.Alliance;
using Vad.Scroll.Logic.Entry.Friends;
using Vad.Scroll.Logic.Entry.Ranking;
using Vad.Scroll.Logic.Entry.RoyalTV;
using Vad.Scroll.Logic.Entry.Stream;
using Vad.Scroll.Logic.Home;
using Vad.Scroll.Logic.Message.ActivityLog;
using Vad.Scroll.Logic.Message.Alliance;
using Vad.Scroll.Logic.Message.Auth;
using Vad.Scroll.Logic.Message.Avatar;
using Vad.Scroll.Logic.Message.Friends;
using Vad.Scroll.Logic.Message.Home;
using Vad.Scroll.Logic.Message.Ranking;
using Vad.Scroll.Logic.Message.RoyalTV;
using Vad.Scroll.Logic.Spell;
using Vad.Scroll.Logic.Timer;
using Vad.Scroll.Logic.Command;
using Vad.Scroll.Server.Network.Connection;
using Vad.Scroll.Titan.Logic.Debug;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Server.Protocol.Managers;

class MessageManager
{
    private ClientConnection _connection;

    public int _messageCount = 0;

    public MessageManager(ClientConnection connection)
    {
        this._connection = connection;
    }

    public async Task ReceiveMessage(PiranhaMessage message)
    {
        int messageType = message.GetMessageType();

        if (messageType != 10108)
        {
            Debugger.Log($"MessageManager.ReceiveMessage: type={messageType}, name: "  + message.GetType().Name);
        }

        switch (messageType)
        {
            case 10101:
                await this.OnLoginMessageReceived((LoginMessage)message);
                break;
            case 10108:
                await OnKeepAliveMessage();
                break;
            case 10513:
                await OnAskForPlayingFacebookFriendsMessage();
                break;
            case 14405:
                await OnAskForAvatarStreamMessage();
                break;
            case 14402:
                await OnAskForTVContentMessage();
                break;
            case 14406:
                await OnAskForBattleReplayStreamMessage((AskForBattleReplayStreamMessage)message);
                break;
            case 14113:
                await OnVisitHomeMessage((VisitHomeMessage)message);
                break;
            case 14403:
                await OnAskForAvatarRankingListMessage((AskForAvatarRankingListMessage)message);
                break;
            case 14404:
                await OnAskForAvatarLocalRankingListMessage((AskForAvatarLocalRankingListMessage)message);
                break;
            case 14401:
                await OnAskForAllianceRankingListMessage((AskForAllianceRankingListMessage)message);
                break;
            case 14303:
                await OnAskForJoinableAlliancesListMessage();
                break;
            case 14302:
                await OnAskForAllianceDataMessage((AskForAllianceDataMessage)message);
                break;
            case 14324:
                await OnSearchAlliancesMessage((SearchAlliancesMessage)message);
                break;
            case 14305:
                await OnJoinAllianceMessage((JoinAllianceMessage)message);
                break;
            case 14315:
                await OnChatToAllianceStreamMessage((ChatToAllianceStreamMessage)message);
                break;
            case 14308:
                await OnLeaveAllianceMessage();
                break;
            case 14301:
                await OnCreateAllianceMessage((CreateAllianceMessage)message);
                break;
            case 14102:
                OnEndClientTurnMessage((EndClientTurnMessage)message);
                break;
        }
    }

    private async Task OnLoginMessageReceived(LoginMessage loginMessage)
    {

        Debugger.Log($"New connection! id={loginMessage.GetAccountId()}, passToken={loginMessage.GetPassToken()}, client version={loginMessage.GetMajorVersion()}.{loginMessage.GetBuild()}.{loginMessage.GetMinorVersion()}, device={loginMessage.GetDevice()}, OsVersion={loginMessage.GetOSVersion()}");
        Debugger.Log($"client sha={loginMessage.GetResourceSHA()}");

        LoginOkMessage loginOkMessage = new();
        loginOkMessage.SetId(new LogicLong(0, 1));

        OwnHomeDataMessage ownHomeDataMessage = new OwnHomeDataMessage();

        LogicClientHome logicClientHome = new();

        LogicTimer logicTimer = new();
        logicTimer.SetTicksTotal(0);
        logicTimer.SetTicksRemaining(0);
        logicTimer.SetEndTimeStamp(0);

        logicClientHome.SetHomeId(new LogicLong(0, 1));
        logicClientHome.SetChecksum(0);
        logicClientHome.SetMaxChestCount(0);
        logicClientHome.SetTimer(logicTimer);
        logicClientHome.SetDonationCapacity(0);

        List<LogicSpellDeck> spellDecks = [];
        List<LogicSpell> spells = [];

        LogicSpell spell1 = new();
        spell1.SetSpellType(26);
        spell1.SetSpellId(0);
        spell1.SetLevelIndex(2);
        spell1.SetCreateTieme(1);
        spell1.SetMaterialCount(1);
        spell1.SetShowNewCount(1);
        spell1.SetRecentUseCount(1);
        spell1.SetNewUpgradeAvailable(false);
        spell1.SetIsShowNewIcon(true);

        LogicSpell spell2 = new();
        spell2.SetSpellType(26);
        spell2.SetSpellId(1);
        spell2.SetLevelIndex(2);
        spell1.SetCreateTieme(1);
        spell2.SetMaterialCount(1);
        spell2.SetShowNewCount(1);
        spell2.SetRecentUseCount(1);
        spell2.SetNewUpgradeAvailable(false);
        spell2.SetIsShowNewIcon(true);

        LogicSpell spell3 = new();
        spell3.SetSpellType(26);
        spell3.SetSpellId(13);
        spell3.SetLevelIndex(2);
        spell3.SetCreateTieme(1);
        spell3.SetMaterialCount(1);
        spell3.SetShowNewCount(1);
        spell3.SetRecentUseCount(1);
        spell3.SetNewUpgradeAvailable(false);
        spell3.SetIsShowNewIcon(true);

        LogicSpell spell4 = new();
        spell4.SetSpellType(28);
        spell4.SetSpellId(1);
        spell4.SetLevelIndex(2);
        spell4.SetCreateTieme(1);
        spell4.SetMaterialCount(1);
        spell4.SetShowNewCount(1);
        spell4.SetRecentUseCount(1);
        spell4.SetNewUpgradeAvailable(false);
        spell4.SetIsShowNewIcon(true);

        LogicSpell spell5 = new();
        spell5.SetSpellType(28);
        spell5.SetSpellId(0);
        spell5.SetLevelIndex(2);
        spell5.SetCreateTieme(1);
        spell5.SetMaterialCount(1);
        spell5.SetShowNewCount(1);
        spell5.SetRecentUseCount(1);
        spell5.SetNewUpgradeAvailable(false);
        spell5.SetIsShowNewIcon(true);

        LogicSpell spell6 = new();
        spell6.SetSpellType(26);
        spell6.SetSpellId(3);
        spell6.SetLevelIndex(2);
        spell6.SetCreateTieme(1);
        spell6.SetMaterialCount(1);
        spell6.SetShowNewCount(1);
        spell6.SetRecentUseCount(1);
        spell6.SetNewUpgradeAvailable(false);
        spell6.SetIsShowNewIcon(true);

        spells.AddRange(spell1, spell2, spell3, spell4, spell5, spell6);

        LogicSpellDeck logicSpellDeck1 = new();
        logicSpellDeck1.SetLogicSpell(spells);
        spellDecks.Add(logicSpellDeck1);

        logicClientHome.SetSpellDecks(spellDecks);

        LogicSpellCollection logicSpellCollection = new();
        logicSpellCollection.SetLogicSpell(spells);
        logicSpellCollection.SetCurrentSort(0);

        logicClientHome.SetSpellCollection(logicSpellCollection);
        logicClientHome.SetSelectedDeck(0);
        logicClientHome.SetChestCount(0);
        logicClientHome.SetIsFreeChestAvailable(false);
        logicClientHome.SetIsPurchasedChest(false);
        logicClientHome.SetStarsToStarChest(1);
        logicClientHome.SetIsStartStarChestTimer(false);
        logicClientHome.SetIsCrownChestAvailable(false);
        logicClientHome.SetPageOpened(2);
        logicClientHome.SetLastShownLevelUp(10);
        logicClientHome.SetArena(1);
        logicClientHome.SetShopSeed(1);
        logicClientHome.SetShopWeekday(1);
        logicClientHome.SetShopWeekdaySeen(1);
        logicClientHome.SetShopAvailableSpellCount(0);
        logicClientHome.SetFreeChestDiamondIndex(0);
        logicClientHome.SetCrownChestDiamondLoopLength(0);
        logicClientHome.SetBattleCount(999);
        logicClientHome.SetRoyalTVflag1(0);
        logicClientHome.SetRoyalTVflag2(0);
        logicClientHome.SetRoyalTVflag3(0);
        logicClientHome.SetReplaySeenCount(0);
        logicClientHome.SetSpellListCount(0);

        LogicClientAvatar logicClientAvatar = new();
        logicClientAvatar.SetId(new LogicLong(0, 1));
        logicClientAvatar.SetName("VadimNotDev");
        logicClientAvatar.SetIsNameByUser(true);
        logicClientAvatar.SetNameChangeState(0);
        logicClientAvatar.SetArena(1);
        logicClientAvatar.SetScore(999);
        logicClientAvatar.SetGold(99);
        logicClientAvatar.SetDiamonds(999);
        logicClientAvatar.SetFreeDiamonds(0);
        logicClientAvatar.SetExpPoints(20);
        logicClientAvatar.SetExpLevel(10);
        logicClientAvatar.SetCumulativePurchasedDiamonds(0);
        logicClientAvatar.SetIsInAlliance(false);
        logicClientAvatar.SetBattleCount(999);
        logicClientAvatar.SetWinCount(990);
        logicClientAvatar.SetLoseCount(0);
        logicClientAvatar.SetWinLoseStreak(0);
        logicClientAvatar.SetNpcWinCount(9);
        logicClientAvatar.SetNpcLoseCount(0);
        logicClientAvatar.SetIsStartingArena(false);

        ownHomeDataMessage.SetLogicClientHome(logicClientHome);
        ownHomeDataMessage.SetLogicClientAvatar(logicClientAvatar);

        ownHomeDataMessage.SetRandomSeed(0);


        await _connection.SendMessage(loginOkMessage);
        await _connection.SendMessage(ownHomeDataMessage);
    }

    private async Task OnKeepAliveMessage()
    {
        KeepAliveServerMessage keepAliveServerMessage = new();
        await _connection.SendMessage(keepAliveServerMessage);
    }

    private async Task OnAskForPlayingFacebookFriendsMessage()
    {
        List<FriendEntry> friendList = [];
        FriendEntry friend1 = new();
        friend1.SetId(new LogicLong(0, 2));
        friend1.SetName("Friend1");
        friend1.SetFacebookId("FacebookId");
        friend1.SetGameCenterId("GameCenterId");
        friend1.SetExpLevel(9);
        friend1.SetScore(99);
        friend1.SetIsInAlliance(false);
        friend1.SetProfilePictureUrl("");

        friendList.Add(friend1);

        FriendListMessage friendListMessage = new();
        friendListMessage.SetListType(2);
        friendListMessage.SetFriendEntry(friendList);

        await _connection.SendMessage(friendListMessage);
    }

    private async Task OnAskForAvatarStreamMessage()
    {
        List<AvatarStreamEntry> avatarStreamEntries = [];
        AvatarStreamMessage avatarStreamMessage = new();
        avatarStreamMessage.SetAvatarStreamEntry(avatarStreamEntries);
        await _connection.SendMessage(avatarStreamMessage);
    }

    private async Task OnAskForTVContentMessage()
    {
        List<RoyalTVEntry> royalTVEntries = [];
        RoyalTVContentMessage royalTVContentMessage = new();
        royalTVContentMessage.SetRoyalTVEntries(royalTVEntries);
        await _connection.SendMessage(royalTVContentMessage);
    }

    private async Task OnAskForBattleReplayStreamMessage(AskForBattleReplayStreamMessage message)
    {
        List<AvatarStreamEntry> avatarStreamEntries = [];
        AvatarStreamMessage avatarStreamMessage = new();
        avatarStreamMessage.SetAvatarStreamEntry(avatarStreamEntries);
        await _connection.SendMessage(avatarStreamMessage);
    }

    private async Task OnVisitHomeMessage(VisitHomeMessage message)
    {
        VisitedHomeDataMessage visitedHomeDataMessage = new();
        visitedHomeDataMessage.SetSecondsSinceLastSave(0);

        LogicClientHome logicClientHome = new();

        LogicTimer logicTimer = new();
        logicTimer.SetTicksTotal(0);
        logicTimer.SetTicksRemaining(0);
        logicTimer.SetEndTimeStamp(0);

        logicClientHome.SetHomeId(message.GetHomeId());
        logicClientHome.SetChecksum(0);
        logicClientHome.SetMaxChestCount(0);
        logicClientHome.SetTimer(logicTimer);
        logicClientHome.SetDonationCapacity(0);

        List<LogicSpellDeck> spellDecks = [];
        List<LogicSpell> spells = [];

        LogicSpell spell1 = new();
        spell1.SetSpellType(26);
        spell1.SetSpellId(0);
        spell1.SetLevelIndex(2);
        spell1.SetCreateTieme(1);
        spell1.SetMaterialCount(1);
        spell1.SetShowNewCount(1);
        spell1.SetRecentUseCount(1);
        spell1.SetNewUpgradeAvailable(false);
        spell1.SetIsShowNewIcon(true);

        LogicSpell spell2 = new();
        spell2.SetSpellType(26);
        spell2.SetSpellId(1);
        spell2.SetLevelIndex(2);
        spell1.SetCreateTieme(1);
        spell2.SetMaterialCount(1);
        spell2.SetShowNewCount(1);
        spell2.SetRecentUseCount(1);
        spell2.SetNewUpgradeAvailable(false);
        spell2.SetIsShowNewIcon(true);

        LogicSpell spell3 = new();
        spell3.SetSpellType(26);
        spell3.SetSpellId(13);
        spell3.SetLevelIndex(2);
        spell3.SetCreateTieme(1);
        spell3.SetMaterialCount(1);
        spell3.SetShowNewCount(1);
        spell3.SetRecentUseCount(1);
        spell3.SetNewUpgradeAvailable(false);
        spell3.SetIsShowNewIcon(true);

        LogicSpell spell4 = new();
        spell4.SetSpellType(28);
        spell4.SetSpellId(1);
        spell4.SetLevelIndex(2);
        spell4.SetCreateTieme(1);
        spell4.SetMaterialCount(1);
        spell4.SetShowNewCount(1);
        spell4.SetRecentUseCount(1);
        spell4.SetNewUpgradeAvailable(false);
        spell4.SetIsShowNewIcon(true);

        LogicSpell spell5 = new();
        spell5.SetSpellType(28);
        spell5.SetSpellId(0);
        spell5.SetLevelIndex(2);
        spell5.SetCreateTieme(1);
        spell5.SetMaterialCount(1);
        spell5.SetShowNewCount(1);
        spell5.SetRecentUseCount(1);
        spell5.SetNewUpgradeAvailable(false);
        spell5.SetIsShowNewIcon(true);

        LogicSpell spell6 = new();
        spell6.SetSpellType(26);
        spell6.SetSpellId(3);
        spell6.SetLevelIndex(2);
        spell6.SetCreateTieme(1);
        spell6.SetMaterialCount(1);
        spell6.SetShowNewCount(1);
        spell6.SetRecentUseCount(1);
        spell6.SetNewUpgradeAvailable(false);
        spell6.SetIsShowNewIcon(true);

        spells.AddRange(spell1, spell2, spell3, spell4, spell5, spell6);

        LogicSpellDeck logicSpellDeck1 = new();
        logicSpellDeck1.SetLogicSpell(spells);
        spellDecks.Add(logicSpellDeck1);

        logicClientHome.SetSpellDecks(spellDecks);

        LogicSpellCollection logicSpellCollection = new();
        logicSpellCollection.SetLogicSpell(spells);
        logicSpellCollection.SetCurrentSort(0);

        logicClientHome.SetSpellCollection(logicSpellCollection);
        logicClientHome.SetSelectedDeck(0);
        logicClientHome.SetChestCount(0);
        logicClientHome.SetIsFreeChestAvailable(false);
        logicClientHome.SetIsPurchasedChest(false);
        logicClientHome.SetStarsToStarChest(1);
        logicClientHome.SetIsStartStarChestTimer(false);
        logicClientHome.SetIsCrownChestAvailable(false);
        logicClientHome.SetPageOpened(2);
        logicClientHome.SetLastShownLevelUp(10);
        logicClientHome.SetArena(1);
        logicClientHome.SetShopSeed(1);
        logicClientHome.SetShopWeekday(1);
        logicClientHome.SetShopWeekdaySeen(1);
        logicClientHome.SetShopAvailableSpellCount(0);
        logicClientHome.SetFreeChestDiamondIndex(0);
        logicClientHome.SetCrownChestDiamondLoopLength(0);
        logicClientHome.SetBattleCount(999);
        logicClientHome.SetRoyalTVflag1(0);
        logicClientHome.SetRoyalTVflag2(0);
        logicClientHome.SetRoyalTVflag3(0);
        logicClientHome.SetReplaySeenCount(0);
        logicClientHome.SetSpellListCount(0);

        LogicClientAvatar logicClientAvatar = new();
        logicClientAvatar.SetId(message.GetHomeId());
        logicClientAvatar.SetName("VadimNotDev");
        logicClientAvatar.SetIsNameByUser(true);
        logicClientAvatar.SetNameChangeState(0);
        logicClientAvatar.SetArena(1);
        logicClientAvatar.SetScore(999);
        logicClientAvatar.SetGold(99);
        logicClientAvatar.SetDiamonds(999);
        logicClientAvatar.SetFreeDiamonds(0);
        logicClientAvatar.SetExpPoints(20);
        logicClientAvatar.SetExpLevel(10);
        logicClientAvatar.SetCumulativePurchasedDiamonds(0);
        logicClientAvatar.SetIsInAlliance(false);
        logicClientAvatar.SetBattleCount(999);
        logicClientAvatar.SetWinCount(990);
        logicClientAvatar.SetLoseCount(0);
        logicClientAvatar.SetWinLoseStreak(0);
        logicClientAvatar.SetNpcWinCount(9);
        logicClientAvatar.SetNpcLoseCount(0);
        logicClientAvatar.SetIsStartingArena(false);

        visitedHomeDataMessage.SetLogicClientHome(logicClientHome);
        visitedHomeDataMessage.SetLogicClientAvatar(logicClientAvatar);
        visitedHomeDataMessage.SetVisitorAvatar(logicClientAvatar);

        await _connection.SendMessage(visitedHomeDataMessage);
    }

    private async Task OnAskForAvatarRankingListMessage(AskForAvatarRankingListMessage message)
    {
        List<RankingEntry> rankingEntries = [];

        RankingEntry rankingEntry1 = new();
        rankingEntry1.SetId(new LogicLong(0, 2));
        rankingEntry1.SetName("Default_Name");
        rankingEntry1.SetScore(110);
        rankingEntry1.SetPreviousOrder(0);

        rankingEntries.Add(rankingEntry1);

        List<AvatarRankingEntry> avatarankingEntries = [];

        for (int i = 0; i < rankingEntries.Count; i++)
        {
            AvatarRankingEntry avatarRankingEntry =  new();
            avatarRankingEntry.SetRankingEntry(rankingEntries[i]);
            avatarRankingEntry.SetExpLevel(10);
            avatarRankingEntry.SetCountry("US");
            avatarRankingEntry.SetHomeId(new LogicLong(0, 2));
            avatarRankingEntry.SetIsInAlliance(false);

            avatarankingEntries.Add(avatarRankingEntry);
        }

        AvatarRankingListMessage avatarRankingListMessage = new();
        avatarRankingListMessage.SetAvatarRankEntries(avatarankingEntries);

        await _connection.SendMessage(avatarRankingListMessage);
    }

    private async Task OnAskForAvatarLocalRankingListMessage(AskForAvatarLocalRankingListMessage message)
    {
        List<RankingEntry> rankingEntries = [];

        RankingEntry rankingEntry1 = new();
        rankingEntry1.SetId(new LogicLong(0, 2));
        rankingEntry1.SetName("Default_Name");
        rankingEntry1.SetScore(110);
        rankingEntry1.SetPreviousOrder(0);

        rankingEntries.Add(rankingEntry1);

        List<AvatarRankingEntry> avatarankingEntries = [];

        for (int i = 0; i < rankingEntries.Count; i++)
        {
            AvatarRankingEntry avatarRankingEntry = new();
            avatarRankingEntry.SetRankingEntry(rankingEntries[i]);
            avatarRankingEntry.SetExpLevel(10);
            avatarRankingEntry.SetCountry("US");
            avatarRankingEntry.SetHomeId(new LogicLong(0, 2));
            avatarRankingEntry.SetIsInAlliance(false);

            avatarankingEntries.Add(avatarRankingEntry);
        }

        AvatarLocalRankingListMessage avatarLocalRankingListMessage = new();
        avatarLocalRankingListMessage.SetAvatarRankEntries(avatarankingEntries);

        await _connection.SendMessage(avatarLocalRankingListMessage);
    }

    private async Task OnAskForAllianceRankingListMessage(AskForAllianceRankingListMessage message)
    {

        if (message.GetLocalRanking() == true)
        {
            List<RankingEntry> rankingEntries = [];

            RankingEntry rankingEntry1 = new();
            rankingEntry1.SetId(new LogicLong(0, 2));
            rankingEntry1.SetName("Local_Clan");
            rankingEntry1.SetScore(110);
            rankingEntry1.SetOrder(1);
            rankingEntry1.SetPreviousOrder(1);

            rankingEntries.Add(rankingEntry1);

            List<AllianceRankingEntry> allianceRankingEntries = [];

            for (int i = 0; i < rankingEntries.Count; i++)
            {
                AllianceRankingEntry allianceRankingEntry = new();
                allianceRankingEntry.SetRankingentry(rankingEntries[i]);
                allianceRankingEntry.SetAllianceBadge(0);
                allianceRankingEntry.SetRegion(2);
                allianceRankingEntry.SetNumberOfMembers(0);

                allianceRankingEntries.Add(allianceRankingEntry);
            }
            AllianceLocalRankingListMessage allianceLocalRankingListMessage = new();
            allianceLocalRankingListMessage.SetAllianceRankingEntrues(allianceRankingEntries);
            await _connection.SendMessage(allianceLocalRankingListMessage);
        }
        else
        {
            List<RankingEntry> rankingEntries = [];

            RankingEntry rankingEntry1 = new();
            rankingEntry1.SetId(new LogicLong(0, 2));
            rankingEntry1.SetName("Global_Clan");
            rankingEntry1.SetScore(110);
            rankingEntry1.SetOrder(1);
            rankingEntry1.SetPreviousOrder(1);

            rankingEntries.Add(rankingEntry1);

            List<AllianceRankingEntry> allianceRankingEntries = [];

            for (int i = 0; i < rankingEntries.Count; i++)
            {
                AllianceRankingEntry allianceRankingEntry = new();
                allianceRankingEntry.SetRankingentry(rankingEntries[i]);
                allianceRankingEntry.SetAllianceBadge(0);
                allianceRankingEntry.SetRegion(0);
                allianceRankingEntry.SetNumberOfMembers(0);

                allianceRankingEntries.Add(allianceRankingEntry);
            }
            AllianceRankingListMessage allianceRankingListMessage = new();
            allianceRankingListMessage.SetAllianceRankingEntrues(allianceRankingEntries);
            await _connection.SendMessage(allianceRankingListMessage);
        }

    }

    private async Task OnAskForJoinableAlliancesListMessage()
    {
        List<AllianceHeaderEntry> allianceHeaderEntries = [];

        AllianceHeaderEntry allianceHeaderEntry1 = new();
        allianceHeaderEntry1.SetAllianceId(new LogicLong(0, 1));
        allianceHeaderEntry1.SetAllianceName("Wise Team");
        allianceHeaderEntry1.SetAllianceBadge(0);
        allianceHeaderEntry1.SetAllianceType(0);
        allianceHeaderEntry1.SetNumberOfMembers(0);
        allianceHeaderEntry1.SetScore(999);
        allianceHeaderEntry1.SetRequiredScore(0);
        allianceHeaderEntry1.SetDonations(10);
        allianceHeaderEntry1.SetLocale(0);
        allianceHeaderEntry1.SetRegion(0);

        allianceHeaderEntries.Add(allianceHeaderEntry1);

        JoinableAllianceListMessage joinableAllianceListMessage = new();
        joinableAllianceListMessage.SetAllianceHeaderentries(allianceHeaderEntries);

        await _connection.SendMessage(joinableAllianceListMessage);
    }

    private async Task OnAskForAllianceDataMessage(AskForAllianceDataMessage message)
    {
        List<AllianceMemberEntry> allianceMemberEntries = [];

        AllianceMemberEntry allianceMember1 = new();
        allianceMember1.SetAvatarId(new LogicLong(0, 2));
        allianceMember1.SetFacebookId("id");
        allianceMember1.SetName("default_name");
        allianceMember1.SetLocale(0);
        allianceMember1.SetRole(2);
        allianceMember1.SetExpLevel(10);
        allianceMember1.SetScore(777);
        allianceMember1.SetDonations(10);
        allianceMember1.SetCurrentRank(2);
        allianceMember1.SetPreviousRank(1);
        allianceMember1.SetBoolResult(true);
        allianceMember1.SetHomeId(new LogicLong(0, 2));

        allianceMemberEntries.Add(allianceMember1);

        AllianceHeaderEntry allianceHeaderEntry = new();
        allianceHeaderEntry.SetAllianceId(message.GetAllianceId());
        allianceHeaderEntry.SetAllianceName("Wise Team");
        allianceHeaderEntry.SetAllianceBadge(0);
        allianceHeaderEntry.SetAllianceType(1);
        allianceHeaderEntry.SetNumberOfMembers(1);
        allianceHeaderEntry.SetScore(999);
        allianceHeaderEntry.SetRequiredScore(0);
        allianceHeaderEntry.SetDonations(10);
        allianceHeaderEntry.SetLocale(0);
        allianceHeaderEntry.SetRegion(0);

        AllianceFullEntry allianceFullEntry = new();
        allianceFullEntry.SetAllianceDescription("In wise we trust");
        allianceFullEntry.SetAllianceHeaderEntry(allianceHeaderEntry);
        allianceFullEntry.SetAllianceMemberEntries(allianceMemberEntries);

        AllianceDataMessage allianceDataMessage = new();
        allianceDataMessage.SetAllianceFullEnry(allianceFullEntry);

        await _connection.SendMessage(allianceDataMessage);
    }

    private async Task OnSearchAlliancesMessage(SearchAlliancesMessage message)
    {
        List<AllianceHeaderEntry> allianceHeaderEntries = [];

        AllianceHeaderEntry allianceHeaderEntry1 = new();
        allianceHeaderEntry1.SetAllianceId(new LogicLong(0, 1));
        allianceHeaderEntry1.SetAllianceName("Wise Team");
        allianceHeaderEntry1.SetAllianceBadge(0);
        allianceHeaderEntry1.SetAllianceType(1);
        allianceHeaderEntry1.SetNumberOfMembers(1);
        allianceHeaderEntry1.SetScore(999);
        allianceHeaderEntry1.SetRequiredScore(0);
        allianceHeaderEntry1.SetDonations(10);
        allianceHeaderEntry1.SetLocale(0);
        allianceHeaderEntry1.SetRegion(0);

        allianceHeaderEntries.Add(allianceHeaderEntry1);

        AllianceListMessage allianceListMessage = new();
        allianceListMessage.SetSearchString(message.GetSearchString());
        allianceListMessage.SetAllianceHeaderEntries(allianceHeaderEntries);

        await _connection.SendMessage(allianceListMessage);
    }

    private async Task OnJoinAllianceMessage(JoinAllianceMessage message)
    {
        List<AvatarStreamEntry> avatarStreamEntries = [];

        JoinAllianceResponseAvatarStreamEntry joinAllianceResponseAvatarStreamEntry = new();
        joinAllianceResponseAvatarStreamEntry.SetId(new LogicLong(0, 1));
        joinAllianceResponseAvatarStreamEntry.SetSenderAvatarId(new LogicLong(0, 1));
        joinAllianceResponseAvatarStreamEntry.SetSenderExpLevel(10);
        joinAllianceResponseAvatarStreamEntry.SetIsRemoved(false);
        joinAllianceResponseAvatarStreamEntry.SetIsNew(true);

        joinAllianceResponseAvatarStreamEntry.SetAllianceId(message.GetAllianceId());
        joinAllianceResponseAvatarStreamEntry.SetAllianceName("Wise Team");
        joinAllianceResponseAvatarStreamEntry.SetAllianceBadge(0);
        joinAllianceResponseAvatarStreamEntry.SetMessage("Ok ok ok");
        joinAllianceResponseAvatarStreamEntry.SetSenderHomeId(new LogicLong(0, 1));

        avatarStreamEntries.Add(joinAllianceResponseAvatarStreamEntry);

        AvatarStreamMessage avatarStreamMessage = new();
        avatarStreamMessage.SetAvatarStreamEntry(avatarStreamEntries);

        LogicJoinAllianceCommand logicJoinAllianceCommand = new();

        logicJoinAllianceCommand.SetTickWhenGiven(1);
        logicJoinAllianceCommand.SetExecuteTick(1);
        logicJoinAllianceCommand.SetExecutorAccountId(new LogicLong(0, 1));
        logicJoinAllianceCommand.SetId(1);

        logicJoinAllianceCommand.SetAllianceId(message.GetAllianceId());
        logicJoinAllianceCommand.SetAllainceName("Wise Team");
        logicJoinAllianceCommand.SetAllainceBadge(0);
        logicJoinAllianceCommand.SetIsAllianceOwner(false);

        AvailableServerCommandMessage availableServerCommandMessage = new();
        availableServerCommandMessage.SetServerCommand(logicJoinAllianceCommand);

        AllianceEventStreamEntry allianceEventStreamEntry = new();
        allianceEventStreamEntry.SetId(new LogicLong(0, MessageCounter.GetCount()));
        allianceEventStreamEntry.SetSenderAvatarId(new LogicLong(0, 1));
        allianceEventStreamEntry.SetHomeid(new LogicLong(0, 1));
        allianceEventStreamEntry.SetSenderName("VadimNotDev");
        allianceEventStreamEntry.SetSenderLevel(10);
        allianceEventStreamEntry.SetSenderRole(1);
        allianceEventStreamEntry.SetAgeSeconds(1);
        allianceEventStreamEntry.SetIsRemoved(false);

        allianceEventStreamEntry.SetEventType(3);
        allianceEventStreamEntry.SetEventActionerId(new LogicLong(0, 1));
        allianceEventStreamEntry.SetEventUserName("BadRandom");

        AllianceStreamMessage allianceStreamMessage = new();
        allianceStreamMessage.AddStreamEntry(allianceEventStreamEntry);

        
        await _connection.SendMessage(availableServerCommandMessage);
        await _connection.SendMessage(allianceStreamMessage);
        await _connection.SendMessage(avatarStreamMessage);

        _messageCount++;

    }

    private async Task OnChatToAllianceStreamMessage(ChatToAllianceStreamMessage message)
    {
        ChatStreamEntry chatStreamEntry = new();
        chatStreamEntry.SetId(new LogicLong(0, MessageCounter.GetCount()));
        chatStreamEntry.SetSenderAvatarId(new LogicLong(0, 1));
        chatStreamEntry.SetHomeid(new LogicLong(0, 1));
        chatStreamEntry.SetSenderName("VadimNotDev");
        chatStreamEntry.SetSenderLevel(10);
        chatStreamEntry.SetSenderRole(1);
        chatStreamEntry.SetAgeSeconds(1);
        chatStreamEntry.SetIsRemoved(false);

        chatStreamEntry.SetMessage(message.GetMessage());

        AllianceStreamMessage allianceStreamMessage = new();
        allianceStreamMessage.AddStreamEntry(chatStreamEntry);

        await _connection.SendMessage(allianceStreamMessage);

        _messageCount++;

    }

    private async Task OnLeaveAllianceMessage()
    {
        LogicLeaveAllianceCommand logicLeaveAllianceCommand = new();
        logicLeaveAllianceCommand.SetTickWhenGiven(1);
        logicLeaveAllianceCommand.SetExecuteTick(1);
        logicLeaveAllianceCommand.SetExecutorAccountId(new LogicLong(0, 1));
        logicLeaveAllianceCommand.SetId(2);

        logicLeaveAllianceCommand.SetAllianceId(new LogicLong(0, 1));
        logicLeaveAllianceCommand.SetIsKick(true);

        AvailableServerCommandMessage availableServerCommandMessage = new();
        availableServerCommandMessage.SetServerCommand(logicLeaveAllianceCommand);

        await _connection.SendMessage(availableServerCommandMessage);
    }

    private async Task OnCreateAllianceMessage(CreateAllianceMessage message)
    {

        LogicJoinAllianceCommand logicJoinAllianceCommand = new();

        logicJoinAllianceCommand.SetTickWhenGiven(1);
        logicJoinAllianceCommand.SetExecuteTick(1);
        logicJoinAllianceCommand.SetExecutorAccountId(new LogicLong(0, 1));
        logicJoinAllianceCommand.SetId(1);

        logicJoinAllianceCommand.SetAllianceId(new LogicLong(0, 1));
        logicJoinAllianceCommand.SetAllainceName(message.GetAllianceName());
        logicJoinAllianceCommand.SetAllainceBadge(message.GetAllianceBadgeData());
        logicJoinAllianceCommand.SetIsAllianceOwner(true);

        AvailableServerCommandMessage availableServerCommandMessage = new();
        availableServerCommandMessage.SetServerCommand(logicJoinAllianceCommand);

        AllianceEventStreamEntry allianceEventStreamEntry = new();
        allianceEventStreamEntry.SetId(new LogicLong(0, MessageCounter.GetCount()));
        allianceEventStreamEntry.SetSenderAvatarId(new LogicLong(0, 1));
        allianceEventStreamEntry.SetHomeid(new LogicLong(0, 1));
        allianceEventStreamEntry.SetSenderName("VadimNotDev");
        allianceEventStreamEntry.SetSenderLevel(10);
        allianceEventStreamEntry.SetSenderRole(1);
        allianceEventStreamEntry.SetAgeSeconds(1);
        allianceEventStreamEntry.SetIsRemoved(false);

        allianceEventStreamEntry.SetEventType(3);
        allianceEventStreamEntry.SetEventActionerId(new LogicLong(0, 1));
        allianceEventStreamEntry.SetEventUserName("BadRandom");

        AllianceStreamMessage allianceStreamMessage = new();
        allianceStreamMessage.AddStreamEntry(allianceEventStreamEntry);


        await _connection.SendMessage(availableServerCommandMessage);
        await _connection.SendMessage(allianceStreamMessage);

        _messageCount++;
    }

    private async Task OnEndClientTurnMessage(EndClientTurnMessage message)
    {
        foreach (PiranhaMessage response in message.GetResponseMessages())
        {
            await _connection.SendMessage(response);
        }
    }


}