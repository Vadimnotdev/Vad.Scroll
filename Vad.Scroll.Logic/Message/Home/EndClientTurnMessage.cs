using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Command;

namespace Vad.Scroll.Logic.Message.Home
{
    public class EndClientTurnMessage: PiranhaMessage
    {
        private List<LogicCommand> _commands = [];
        private int _tick;
        private int _checksum;

        public override void Decode()
        {
            base.Decode();
            _tick = stream.ReadVInt();
            _checksum = stream.ReadVInt();
            int VInt = stream.ReadVInt();
            for (int i = 0; i < VInt;  i++)
            {
                _commands.Add(LogicCommandManager.DecodeCommand(stream));
            }
        }

        public List<LogicCommand> GetClientCommands()
        {
            return _commands;
        }

        public int GetTick()
        {
            return _tick;
        }

        public int GetChecksum()
        {
            return _checksum;
        }

        public override int GetMessageType()
        {
            return 14102;
        }
    }
}
