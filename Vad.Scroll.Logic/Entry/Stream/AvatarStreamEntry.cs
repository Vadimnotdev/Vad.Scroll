using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Entry.Stream
{
    public class AvatarStreamEntry
    {
        private LogicLong _id;
        private LogicLong _senderAvatarId;
        private string _senderName;
        private int _senderExpLevel;
        private int _ageSconds;
        private bool _isRemoved;
        private bool _isNew;

        public virtual void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(_id);
            encoder.WriteLong(_senderAvatarId);
            encoder.WriteString(_senderName);
            encoder.WriteVInt(_senderExpLevel);
            encoder.WriteVInt(_ageSconds);
            encoder.WriteBoolean(_isRemoved);
            encoder.WriteBoolean(_isNew);
        }

        public void SetId(LogicLong id)
        {
            _id = id;
        }

        public void SetSenderAvatarId(LogicLong id)
        {
            _senderAvatarId = id;
        }

        public void SetSenderExpLevel(int level)
        {
            _senderExpLevel = level;
        }

        public void SetIsRemoved(bool isRemoved)
        {
            _isRemoved = isRemoved;
        }

        public void SetIsNew(bool isNew)
        {
            _isNew = isNew;
        }

        public virtual int GetAvatarStreamEntryType()
        {
            return 0;

        }

    }
}