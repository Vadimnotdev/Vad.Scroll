using Vad.Scroll.Logic.Timer;
using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Spell;
using Vad.Scroll.Logic.Helper;
namespace Vad.Scroll.Logic.Home
{
    public class LogicClientHome
    {
        private LogicLong _homeId;
        private int _checksum;
        private int _maxChestCount;
        private int _donationCapacity;
        private int _selectedDeckIdx;
        private int _chestCount;
        private bool _isFreeChestAvailable;
        private bool _isPurchasedChest;
        private int _starsToStarChest;
        private bool _isStartStarChestTimer;
        private bool _isCrownChestAvailable;
        private int _pageOpened;
        private int _lastShownLevelUp;
        private int _arena;
        private int _shopSeed;
        private int _shopWeekdayIndex;
        private int _shopWeekdayIndexSeen;
        private int _shopAvailableSpellCount;
        private int _freeChestDiamondIndex;
        private int _crownChestDiamondLoopLength;
        private int _battleCount;
        private int _royalTVflag1;
        private int _royalTVflag2;
        private int _royalTVflag3;
        private int _replaySeenCount;
        private string _homeJson = "";
        private int _spellListCout;
        LogicTimer _logicTimer = new();
        List<LogicSpellDeck> _logicSpellDeck;
        LogicSpellCollection _logicSpellCollection = new();

        public LogicClientHome()
        {
            _logicSpellDeck = [];
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(_homeId);
            encoder.WriteVInt(_checksum);
            encoder.WriteVInt(_maxChestCount);
            _logicTimer.Encode(encoder); // DonationCapacityTimer
            encoder.WriteVInt(_donationCapacity);

            // DeckCount
            encoder.WriteVInt(_logicSpellDeck.Count);
            for (int i = 0; i < _logicSpellDeck.Count; i++)
            {
                _logicSpellDeck[i].Encode(encoder);
            }

            _logicSpellCollection.Encode(encoder);
            encoder.WriteVInt(_selectedDeckIdx);

            encoder.WriteVInt(_chestCount);


            _logicTimer.Encode(encoder); // AvailableFreeChestCountTimer
            _logicTimer.Encode(encoder); // RemainingSecondsTimer

            encoder.WriteBoolean(_isFreeChestAvailable);

            encoder.WriteBoolean(_isPurchasedChest);

            encoder.WriteVInt(_starsToStarChest);
            encoder.WriteBoolean(_isStartStarChestTimer);
            _logicTimer.Encode(encoder); // StarChestTimer

            encoder.WriteBoolean(_isCrownChestAvailable);

            _logicTimer.Encode(encoder); // RequestSpellsCooldownTimer

            // 8 cards slots
            for (int i = 0; i < 8; i++)
                encoder.WriteVInt(0);

            encoder.WriteVInt(_pageOpened);
            encoder.WriteVInt(_lastShownLevelUp);

            // Arena: DataReference (TableNumber=5, ArenaNumber 0-6)
            ByteStreamHelper.WriteDataReference(encoder, 5, _arena);

            encoder.WriteVInt(_shopSeed);
            encoder.WriteVInt(_shopWeekdayIndex);
            encoder.WriteVInt(_shopWeekdayIndexSeen);
            _logicTimer.Encode(encoder); // ShopTimer

            // ShopAvailableSpellCount + LogicDataSlot
            encoder.WriteVInt(_shopAvailableSpellCount);

            _logicTimer.Encode(encoder); // ShareReplayCooldownTime
            _logicTimer.Encode(encoder); // SendTeamMailCooldownTime

            encoder.WriteVInt(_freeChestDiamondIndex);
            encoder.WriteVInt(_crownChestDiamondLoopLength);
            encoder.WriteVInt(_battleCount);
            encoder.WriteVInt(_royalTVflag1);
            encoder.WriteVInt(_royalTVflag2);
            encoder.WriteVInt(_royalTVflag3);

            encoder.WriteVInt(_replaySeenCount);

 
            encoder.WriteStringReference(_homeJson);

            // encodeSpellList
            encoder.WriteVInt(_spellListCout);

        }

        public void SetHomeId(LogicLong id)
        {
            _homeId = id;
        }

        public void SetChecksum(int checksum)
        {
            _checksum = checksum;
        }

        public void SetMaxChestCount(int count)
        {
            _maxChestCount = count;
        }

        public void SetTimer(LogicTimer timer)
        {
            _logicTimer = timer;
        }

        public void SetDonationCapacity(int capacity)
        {
            _donationCapacity = capacity;
        }

        public void SetSpellDecks(List<LogicSpellDeck> deck)
        {
            _logicSpellDeck = deck;
        }

        public void SetSpellCollection(LogicSpellCollection collection)
        {
            _logicSpellCollection = collection;
        }

        public void SetSelectedDeck(int index)
        {
            _selectedDeckIdx = index;
        }

        public void SetChestCount(int count)
        {
            _chestCount = count;
        }

        public void SetIsFreeChestAvailable(bool isAvailable)
        {
            _isFreeChestAvailable = isAvailable;
        }

        public void SetIsPurchasedChest(bool isPurchased)
        {
            _isPurchasedChest = isPurchased;
        }

        public void SetStarsToStarChest(int stars)
        {
            _starsToStarChest = stars;
        }

        public void SetIsStartStarChestTimer(bool isStart)
        {
            _isStartStarChestTimer = isStart;
        }

        public void SetIsCrownChestAvailable(bool isAvailable)
        {
            _isCrownChestAvailable = isAvailable;
        }

        public void SetPageOpened(int page)
        {
            _pageOpened = page;
        }

        public void SetLastShownLevelUp(int levelUp)
        {
            _lastShownLevelUp = levelUp;
        }

        public void SetArena(int arena)
        {
            _arena = arena;
        }

        public void SetShopSeed(int seed)
        {
            _shopSeed = seed;
        }

        public void SetShopWeekday(int day)
        {
            _shopWeekdayIndex = day;
        }

        public void SetShopWeekdaySeen(int day)
        {
            _shopWeekdayIndexSeen = day;
        }

        public void SetShopAvailableSpellCount(int count)
        {
            _shopAvailableSpellCount = count;
        }

        public void SetFreeChestDiamondIndex(int index)
        {
            _freeChestDiamondIndex = index;
        }

        public void SetCrownChestDiamondLoopLength(int lenght)
        {
            _crownChestDiamondLoopLength = lenght;
        }

        public void SetBattleCount(int count)
        {
            _battleCount = count;
        }

        public void SetRoyalTVflag1(int flag)
        {
            _royalTVflag1 = flag;
        }


        public void SetRoyalTVflag2(int flag)
        {
            _royalTVflag2 = flag;
        }

        public void SetRoyalTVflag3(int flag)
        {
            _royalTVflag3 = flag;
        }

        public void SetReplaySeenCount(int count)
        {
            _replaySeenCount = count;
        }

        public void SetSpellListCount(int count)
        {
            _spellListCout = count;
        }

    }
}
