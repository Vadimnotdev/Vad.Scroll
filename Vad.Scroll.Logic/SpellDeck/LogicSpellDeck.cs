using System.Collections.Generic;
using Vad.Scroll.Logic.Spell;
using Vad.Scroll.Titan.Logic.DataStream;

namespace Vad.Scroll.Logic.Spell
{
    public class LogicSpellDeck
    {
        List<LogicSpell> _slots;

        private int SlotCount = 8;

        public LogicSpellDeck()
        {
            _slots = [];
        }

        public void Encode(ChecksumEncoder encoder)
        {
            for (int i = 0; i < SlotCount; i++)
            {
                if (i < _slots.Count)
                {
                    encoder.WriteBoolean(true);
                }
                else
                {
                    encoder.WriteBoolean(false);
                }
            }
                

            for (int i = 0; i < _slots.Count; i++)
                _slots[i].Encode(encoder);
        }

        public void SetLogicSpell(List<LogicSpell> spells)
        {
            _slots = spells;
        }
    }
}