using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Ranking
{
    public class RankingEntry
    {
        private LogicLong _id;
        private string _name;
        private int _order;
        private int _score;
        private int _previousOrder;

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.EncodeLogicLong(encoder, _id);
            encoder.WriteString(_name);
            encoder.WriteVInt(_order);
            encoder.WriteVInt(_score);
            encoder.WriteVInt(_previousOrder);
        }

        public void SetId(LogicLong id)
        {
            _id = id;
        }

        public void SetName(string name)
        {
            _name = name;
        }

        public void SetScore(int score)
        {
            _score = score;
        }

        public void SetOrder(int order)
        {
            _order = order;
        }

        public void SetPreviousOrder(int order)
        {
            _previousOrder = order;
        }
    }
}
