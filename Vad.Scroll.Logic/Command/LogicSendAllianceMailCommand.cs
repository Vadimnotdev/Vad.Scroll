using Vad.Scroll.Logic.Command;
using Vad.Scroll.Titan.Logic.DataStream;

namespace Vad.Scroll.Logic.Command
{
    public class LogicSendAllianceMailCommand: LogicCommand
    {
        private string _message;
        private string _title;

        public override void Decode(ByteStream stream)
        {
            _message = stream.ReadString();
            _title = stream.ReadString();
            base.Decode(stream);
        }

        public string GetMessage()
        {
            return _message;
        }

        public string GetTitle()
        {
            return _title;
        }

        public override int GetCommandType()
        {
            return 533;
        }
    }
}
