using Vad.Scroll.Titan.Logic.Message;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class ChatToAllianceStreamMessage: PiranhaMessage
    {
        private string _message;

        public override void Decode()
        {
            base.Decode();
            _message = stream.ReadString();
        }

        public string GetMessage()
        {
            return _message;
        }

        public override int GetMessageType()
        {
            return 14315;
        }
    }
}
