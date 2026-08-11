using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Command;

namespace Vad.Scroll.Logic.Message.Home
{
    public class EndClientTurnMessage: PiranhaMessage
    {
        private List<LogicCommand> _commands = [];
        private List<PiranhaMessage> _responses = [];
        private int _tick;
        private int _checksum;

        public override void Decode()
        {
            base.Decode();
            _tick = stream.ReadVInt();
            _checksum = stream.ReadVInt();
            int commandCount = stream.ReadVInt();
            for (int i = 0; i < commandCount; i++)
            {
                LogicCommandManager.DecodeCommand(stream, _responses);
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

        public List<PiranhaMessage> GetResponseMessages()
        {
            return _responses;
        }
        public override int GetMessageType()
        {
            return 14102;
        }
    }
}
