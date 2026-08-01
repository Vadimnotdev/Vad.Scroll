using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Entry.Friends
{
    public class FriendEntry
    {
        private LogicLong _avatarId;
        private LogicLong _homeId;
        private string _name;
        private string _facebookId;
        private string _gameCenterId;
        private int _expLevel;
        private int _score;
        private bool _isInAlliance;
        private LogicLong _allianceId;
        private string _allianceName;
        private int _allianceRole;
        private string _profilePictureUrl;

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(_avatarId);
            encoder.WriteLong(_homeId);
            encoder.WriteStringReference(_name);
            encoder.WriteStringReference(_facebookId);
            encoder.WriteStringReference(_gameCenterId);
            encoder.WriteVInt(0);
            encoder.WriteVInt(_expLevel);
            encoder.WriteVInt(_score);
            encoder.WriteBoolean(_isInAlliance);
            if (_isInAlliance == true)
            {
                encoder.WriteLong(_allianceId);
                encoder.WriteStringReference(_allianceName);
                encoder.WriteVInt(_allianceRole);
            }
            encoder.WriteStringReference(_profilePictureUrl);
        }

        public void SetId(LogicLong id)
        {
            _avatarId = id;
            _homeId = id;
        }

        public void SetName(string name)
        {
            _name = name;
        }

        public void SetFacebookId(string id)
        {
            _facebookId = id;
        }

        public void SetGameCenterId(string id)
        {
            _gameCenterId = id;
        }

        public void SetExpLevel(int level)
        {
            _expLevel = level;
        }

        public void SetScore(int score)
        {
            _score = score;
        }

        public void SetIsInAlliance(bool isIn)
        {
            _isInAlliance = isIn;
        }

        public void SetAllianceId(LogicLong id)
        {
            _allianceId = id;
        }

        public void SetAllianceName(string allianceName)
        {
            _allianceName = allianceName;
        }

        public void SetAllianceRole(int role)
        {
            _allianceRole = role;
        }

        public void SetProfilePictureUrl(string url)
        {
            _profilePictureUrl = url;
        }

    }

}