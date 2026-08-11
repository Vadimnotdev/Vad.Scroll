using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Command;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class AllianceLeaveOkMessage: PiranhaMessage
    {
        LogicLeaveAllianceCommand logicLeaveAllianceCommand;
        public override void Encode()
        {
            base.Encode();
            logicLeaveAllianceCommand.Encode(stream);
        }

        public void SetLogicLeaveAllianceCommand(LogicLeaveAllianceCommand command)
        {
            logicLeaveAllianceCommand = command;
        }

        public override int GetMessageType()
        {
            return 24305;
        }
    }
}
