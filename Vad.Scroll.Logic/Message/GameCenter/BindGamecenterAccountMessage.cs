using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Message;

namespace Vad.Scroll.Logic.Message.GameCenter
{
    public class BindGamecenterAccountMessage: PiranhaMessage
    {
        private bool _force;
        private string _gamecenterId;
        private string _url;
        private string _bundleID;
        private byte[] _signature;
        private byte[] _salt;
        private byte[] _timestamp;

        public override void Decode()
        {
            base.Decode();
            _force = stream.ReadBoolean();
            _gamecenterId = stream.ReadString();
            _url = stream.ReadString();
            _bundleID = stream.ReadString();
            int BytesLenght = stream.ReadBytesLength();
            _signature = stream.ReadBytes(BytesLenght, 1000);
            BytesLenght = stream.ReadBytesLength();
            _salt = stream.ReadBytes(BytesLenght, 1000);
            BytesLenght = stream.ReadBytesLength();
            _timestamp = stream.ReadBytes(BytesLenght, 1000);
        }

        public override int GetMessageType()
        {
            return 14212;
        }
    }
}
