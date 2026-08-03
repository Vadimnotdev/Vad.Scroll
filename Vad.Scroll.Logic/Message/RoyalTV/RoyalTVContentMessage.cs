using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Entry.RoyalTV;

namespace Vad.Scroll.Logic.Message.RoyalTV
{
    public class RoyalTVContentMessage: PiranhaMessage
    {
        private List<RoyalTVEntry> royalTVEntries;

        public RoyalTVContentMessage() 
        {
            royalTVEntries = [];
        }

        public override void Encode()
        {
            base.Encode();
            if (royalTVEntries.Count > 0) 
            {
                stream.WriteVInt(royalTVEntries.Count);
                for (int i = 0; i < royalTVEntries.Count; i++)
                {
                    royalTVEntries[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteVInt(-1);
            }
        }

        public void SetRoyalTVEntries(List<RoyalTVEntry> list) 
        {
            royalTVEntries = list;
        }
    }
}
