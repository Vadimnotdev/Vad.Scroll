using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Logic.Donation;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Entry.Stream
{
    public class DonateStreamEntry: StreamEntry
    {
        List<DonationContainer> donationContainers = [];
        private List<int> _spells;
        private int _spellsType;
        private int _totalCapacity;
        private int _usedCapacity;
        private string _message;

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(_totalCapacity);
            encoder.WriteInt(_usedCapacity);
            if (_usedCapacity > 0)
            {
                for (int i  = 0; i < _usedCapacity; i++)
                {
                    donationContainers[i].Encode(encoder);
                }
            }
            ByteStreamHelper.EncodeSpellList(encoder, _spellsType, _spells);
            if (_message != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteString(_message);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public void SetDonationContainers(List<DonationContainer> containers)
        {
            donationContainers = containers;
        }

        public void SetSpells(List<int> spells)
        {
            _spells = spells;
        }

        public void SetSpellsType(int type)
        {
            _spellsType = type;
        }

        public void SetTotalCapacity(int capacity)
        {
            _totalCapacity = capacity;
        }

        public void SetUsedCapacity(int capacity)
        {
            _usedCapacity = capacity;
        }

        public void SetMessage(string message)
        {
            _message = message;
        }

        public override int GetStreamEntryType()
        {
            return 1;
        }
    }
}
