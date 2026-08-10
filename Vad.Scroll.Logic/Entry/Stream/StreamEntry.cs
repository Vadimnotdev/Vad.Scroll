using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Stream
{
    public class StreamEntry
    {
        private LogicLong _id;
        private LogicLong _senderAvatarId;
        private LogicLong _homeId;
        private string _senderName;
        private int _senderLevel;
        private int _senderRole;
        private int _ageSeconds;
        private bool _isRemoved;

        public virtual void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.EncodeLogicLong(encoder, _id);
            ByteStreamHelper.EncodeLogicLong(encoder, _senderAvatarId);
            ByteStreamHelper.EncodeLogicLong(encoder, _homeId);
            encoder.WriteString(_senderName);
            encoder.WriteVInt(_senderLevel);
            encoder.WriteVInt(_senderRole);
            encoder.WriteVInt(_ageSeconds);
            encoder.WriteBoolean(_isRemoved);
        }

        public void SetId(LogicLong id)
        {
            _id = id;
        }

        public void SetSenderAvatarId(LogicLong id)
        {
            _senderAvatarId = id;
        }

        public void SetHomeid(LogicLong id)
        {
            _homeId = id;
        }

        public void SetSenderName(string name)
        {
            _senderName = name;
        }

        public void SetSenderLevel(int level)
        {
            _senderLevel = level;
        }

        public void SetSenderRole(int role)
        {
            _senderRole = role;
        }

        public void SetAgeSeconds(int age)
        {
            _ageSeconds = age;
        }

        public void SetIsRemoved(bool isRemoved)
        {
            _isRemoved = isRemoved;
        }

        public virtual int GetStreamEntryType()
        {
            return 0;
        }
    }
}
