using Vad.Scroll.Logic.Helper;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Message.Mission
{
    public class StartMissionMessage : PiranhaMessage
    {
        private int _missionId;
        public override void Decode()
        {
            base.Decode();
            _missionId = ByteStreamHelper.ReadDataReference(stream);
        }

        public int GetMissionId()
        {
            return _missionId;
        }
        public override int GetMessageType()
        {
            return 14104;
        }
    }
}
