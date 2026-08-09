using Vad.Scroll.Logic.Command;
using Vad.Scroll.Titan.Logic.Message;

namespace Vad.Scroll.Logic.Message.Home
{
    public class AvailableServerCommandMessage: PiranhaMessage
    {
        private LogicServerCommand _serverCommand;
        public override void Encode()
        {
            base.Encode();
            LogicCommandManager.EncodeCommand(_serverCommand, stream);
        }

        public void SetServerCommand(LogicServerCommand serverCommand)
        {
            _serverCommand = serverCommand;
        }

        public override int GetMessageType()
        {
            return 24111;
        }
    }

}
