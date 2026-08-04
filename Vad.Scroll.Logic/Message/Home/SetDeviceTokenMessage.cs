using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Titan.Logic.DataStream;

namespace Vad.Scroll.Logic.Message.Home
{
    public class SetDeviceTokenMessage: PiranhaMessage
    {
        private byte[] _deviceToken;

        public override void Encode()
        {
            base.Encode();
            int BytesLenght = stream.ReadBytesLength();
            _deviceToken = stream.ReadBytes(BytesLenght);
        }

        public override int GetMessageType()
        {
            return 10113;
        }
    }
}
