using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Donation
{
    public class DonationContainer
    {
        private LogicLong _avatar_id;
        private List<int> _spells = [];
        private int _spellType;
        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(_avatar_id);
            encoder.WriteInt(_spells.Count);
            for (int i = 0;  i < _spells.Count; i++)
            {
                ByteStreamHelper.WriteDataReference(encoder, _spellType, _spells[i]);
            }
        }

        public void SetSpellType(int type)
        {
            _spellType = type;
        }
        public void SetAvatarId(LogicLong id)
        {
            _avatar_id = id;
        }

        public void AddSpell(int spell)
        {
            _spells.Add(spell);
        }
    }
}
