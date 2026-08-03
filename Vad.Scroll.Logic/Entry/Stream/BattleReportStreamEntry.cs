using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Stream
{
    public class BattleReportStreamEntry
    {
        AvatarStreamEntry avatarStreamEntry = new();
        private string _BattleLogJSON;
        private bool _revengeUsed;
        private int _majorVersion;
        private int _build;
        private int _contentVersion;
        private LogicLong _replayId;
        private int _replayShardId;
        private int _streamEntryType;

        public void Encode(ChecksumEncoder encoder)
        {
            avatarStreamEntry.Encode(encoder);
            encoder.WriteString(_BattleLogJSON);
            encoder.WriteBoolean(_revengeUsed);
            encoder.WriteVInt(_majorVersion);
            encoder.WriteVInt(_build);
            encoder.WriteVInt(_contentVersion);
            if (_replayId  != null)
            {
                encoder.WriteVInt(_replayShardId);
                encoder.WriteLong(_replayId);
            }
            ByteStreamHelper.WriteDataReference(encoder, 18, _streamEntryType);
        }

        public void SetAvatarStreamentry(AvatarStreamEntry entry)
        {
            avatarStreamEntry = entry;
        }

        public void SetBattleLogJson(string json)
        {
            _BattleLogJSON = json;
        }

        public void SetRevengeUsed(bool revengeUsed)
        {
            _revengeUsed = revengeUsed;
        }

        public void SetMajorVersion(int majorVersion)
        {
            _majorVersion = majorVersion;
        }

        public void SetBuild(int build)
        {
            _build = build;
        }

        public void SetContentVersion(int contentVersion)
        {
            _contentVersion = contentVersion;
        }

        public void SetReplayId(LogicLong id)
        {
            _replayId = id;
        }

        public void SetReplaySharedId(int id)
        {
            _replayShardId = id;
        }

        public void SetStreamEntryType(int type)
        {
            _streamEntryType = type;
        }

        public int GetStreamEntryType()
        {
            return 2;
        }
    }
}
