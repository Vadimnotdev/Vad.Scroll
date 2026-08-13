using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Command
{
    public class LogicRequestSpellsCommand: LogicCommand
    {
        private string _message;
        private List<int> _spellList;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            _message = stream.ReadString();
            _spellList = ByteStreamHelper.DecodeSpellList(stream);
        }

        public string GetMessage()
        {
            return _message;
        }

        public List<int> GetSpellList()
        {
            return _spellList;
        }

        public int GetSpellType()
        {
            if (_spellList[0]/26 >= 1000000 && _spellList[0] / 26 < 1005000)
            {
                return 26;
            }
            else
            {
                return 28;
            }
        }

        public override int GetCommandType()
        {
            return 524;
        }
    }
}
