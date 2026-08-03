using Vad.Scroll.Titan.Logic.DataStream;

namespace Vad.Scroll.Logic.Entry.RoyalTV
{
    public class RoyalTVEntry
    {
        private string _battleLogJSON;
        private int _viewCount;
        private int _replayId;
        private int _ageSeconds;
        private int _runningId;
        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteString(_battleLogJSON);
            encoder.WriteBoolean(true);
            encoder.WriteVInt(_viewCount);
            encoder.WriteVInt(0);
            encoder.WriteVInt(0);
            encoder.WriteVInt(0);
            encoder.WriteVInt(0);
            encoder.WriteVInt(_replayId);
            encoder.WriteVInt(_ageSeconds);
            encoder.WriteVInt(_runningId);
        }

        public void SetBattleLogJson(string battleLog)
        {
            _battleLogJSON = battleLog;
        }

        public void SetViewCount(int count)
        {
            _viewCount = count;
        }

        public void SetReplayId(int id)
        {
            _replayId = id;
        }

        public void SetAgeSeconds(int seconds)
        {
            _ageSeconds = seconds;
        }

        public void SetRunningId(int id)
        {
            _runningId = id;
        }

    }
}