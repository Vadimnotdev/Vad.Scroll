using Vad.Scroll.Titan.Logic.DataStream;
namespace Vad.Scroll.Logic.Timer
{
    public class LogicTimer
    {
        private int _ticksTotal;
        private int _ticksRemaining;
        private int _endTimestamp;

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(_ticksTotal);
            encoder.WriteVInt(_ticksRemaining);
            encoder.WriteVInt(_endTimestamp);

        }

        public void SetTicksTotal(int ticks)
        {
            _ticksTotal = ticks;
        }

        public void SetTicksRemaining(int ticks)
        {
            _ticksRemaining = ticks;
        }

        public void SetEndTimeStamp(int timeStamp)
        {
            _endTimestamp = timeStamp;
        }

    }
}
