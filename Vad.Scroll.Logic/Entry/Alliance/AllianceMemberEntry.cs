using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Alliance
{
    public class AllianceMemberEntry
    {
        private LogicLong _avatarId;
        private string _facebookId;
        private string _name;
        private int _locale;
        private int _role;// Role 1 = Member, 2 = Leader, 3 = Elder, 4 = Co-Leader
        private int _expLevel;
        private int _score;
        private int _donations;
        private int _currenRank;
        private int _previousRank;
        private bool _result;
        private LogicLong _homeId;

        public void Encode(ByteStream stream)
        {
            stream.WriteLong(_avatarId);
            stream.WriteString(_facebookId);
            stream.WriteString(_name);
            ByteStreamHelper.WriteDataReference(stream, 1, _locale);
            stream.WriteVInt(_role);
            stream.WriteVInt(_expLevel);
            stream.WriteVInt(_score);
            stream.WriteVInt(_donations);
            stream.WriteVInt(1);
            stream.WriteVInt(_currenRank);
            stream.WriteVInt(_previousRank);
            stream.WriteVInt(1);
            stream.WriteVInt(1);
            stream.WriteVInt(1);
            stream.WriteBoolean(_result);
            if (_result == true)
            {
                stream.WriteLong(_homeId);
            }
            
        }

        public void SetAvatarId(LogicLong id)
        {
            _avatarId = id;
        }

        public void SetFacebookId(string id)
        {
            _facebookId = id;
        }

        public void SetName(string name)
        {
            _name = name;
        }

        public void SetLocale(int locale)
        {
            _locale = locale;
        }

        public void SetRole(int role)
        {
            _role = role;
        }

        public void SetExpLevel(int level)
        {
            _expLevel = level;
        }

        public void SetScore(int score)
        {
            _score = score;
        }

        public void SetDonations(int count)
        {
            _donations = count;
        }

        public void SetCurrentRank(int rank)
        {
            _currenRank = rank;
        }

        public void SetPreviousRank(int rank)
        {
            _previousRank = rank;
        }

        public void SetBoolResult(bool result)
        {
            _result = result;
        }

        public void SetHomeId(LogicLong id)
        {
            _homeId = id;
        }
    }
}
