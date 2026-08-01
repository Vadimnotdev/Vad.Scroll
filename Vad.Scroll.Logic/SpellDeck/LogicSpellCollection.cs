using Vad.Scroll.Logic.Helper;
using Vad.Scroll.Titan.Logic.DataStream;

namespace Vad.Scroll.Logic.Spell
{
    public class LogicSpellCollection
    {
        private int _currentSort;

        List<LogicSpell> _spells;

        public LogicSpellCollection()
        {
            _spells = [];
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(_spells.Count);
            for (int i = 0; i < _spells.Count; i++)
                _spells[i].Encode(encoder);

            encoder.WriteVInt(_currentSort);
        }

        public void SetLogicSpell(List<LogicSpell> spells)
        {
            _spells = spells;
        }

        public void SetCurrentSort(int sort)
        {
            _currentSort = sort;
        }

    }
}