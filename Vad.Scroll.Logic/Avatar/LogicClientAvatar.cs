using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vad.Scroll.Logic.Helper;
using Vad.Scroll.Logic.Spell;
using Vad.Scroll.Logic.Timer;
using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Avatar
{
    public class LogicClientAvatar
    {
        private LogicLong _id;
        private LogicLong _accountId;
        private LogicLong _homeId;
        private string _name;
        private bool _nameSetByUser;
        private int _nameChangeState;
        private int _arena;
        private int _score;
        private bool UnknownBool = false;

        private int _gold;

        private int _diamonds;
        private int _freeDiamonds;
        private int _expPoints;
        private int _expLevel;
        private int _cumulativePurchasedDiamonds;
        private bool _isInAlliance;
        private int _battleCount;
        private int _winCount;
        private int _loseCount;
        private int _winLooseStreak;
        private int _npcWinCoun;
        private int _npcLoseCount;
        private bool _isStartingArena;

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.EncodeLogicLong(encoder, _id);
            ByteStreamHelper.EncodeLogicLong(encoder, _accountId);
            ByteStreamHelper.EncodeLogicLong(encoder, _homeId);

            encoder.WriteString(_name);
            encoder.WriteBoolean(_nameSetByUser);
            encoder.WriteVInt(_nameChangeState);

            ByteStreamHelper.WriteDataReference(encoder, 54, _arena);

            encoder.WriteVInt(_score);
            encoder.WriteBoolean(UnknownBool);

            encoder.WriteVInt(6); // cvcfommodity countn

            encoder.WriteVInt(1);
            ByteStreamHelper.WriteDataReference(encoder, 5, 1);
            encoder.WriteVInt(_gold);

            encoder.WriteVInt(0);
            encoder.WriteVInt(0);
            encoder.WriteVInt(0);
            encoder.WriteVInt(0);
            encoder.WriteVInt(0);

            encoder.WriteVInt(_diamonds);
            encoder.WriteVInt(_freeDiamonds);
            encoder.WriteVInt(_expPoints);
            encoder.WriteVInt(_expLevel);
            encoder.WriteVInt(_cumulativePurchasedDiamonds);

            encoder.WriteBoolean(_isInAlliance);


            encoder.WriteVInt(_battleCount);
            encoder.WriteVInt(_winCount);
            encoder.WriteVInt(_loseCount);
            encoder.WriteVInt(_winLooseStreak);
            encoder.WriteVInt(_npcWinCoun);
            encoder.WriteVInt(_npcLoseCount);
            encoder.WriteBoolean(_isStartingArena);
        }

        public void SetId(LogicLong id)
        {
            _id = id;
            _accountId = id;
            _homeId = id;

        }

        public void SetName(string name)
        {
            _name = name;
        }

        public void SetIsNameByUser(bool status)
        {
            _nameSetByUser = status;
        }

        public void SetNameChangeState(int state)
        {
            _nameChangeState = state;
        }

        public void SetArena(int arena)
        {
            _arena = arena;
        }

        public void SetScore(int score)
        {
            _score = score;
        }

        public void SetGold(int count)
        {
            _gold = count;
        }

        public void SetDiamonds(int count)
        {
            _diamonds = count;
        }

        public void SetFreeDiamonds(int count)
        {
            _freeDiamonds = count;
        }

        public void SetExpPoints(int points)
        {
            _expPoints = points;
        }

        public void SetExpLevel(int level)
        {
            _expLevel = level;
        }

        public void SetCumulativePurchasedDiamonds(int count)
        {
            _cumulativePurchasedDiamonds = count;
        }

        public void SetIsInAlliance(bool isIn)
        {
            _isInAlliance = isIn;
        }

        public void SetBattleCount(int count)
        {
            _battleCount = count;
        }

        public void SetWinCount(int count)
        {
            _winCount = count;
        }

        public void SetLoseCount(int count)
        {
            _loseCount = count;
        }

        public void SetWinLoseStreak(int streak)
        {
            _winLooseStreak = streak;
        }

        public void SetNpcWinCount(int count)
        {
            _npcWinCoun = count;
        }

        public void SetNpcLoseCount(int count)
        {
            _npcLoseCount = count;
        }

        public void SetIsStartingArena(bool isStarting)
        {
            _isStartingArena = isStarting;
        }
    }
}