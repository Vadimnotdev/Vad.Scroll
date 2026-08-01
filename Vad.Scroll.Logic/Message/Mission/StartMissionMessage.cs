using Vad.Scroll.Logic.Helper;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Message.Mission
{
    public class StartMissionMessage : PiranhaMessage
    {
        private int missionId;
        public override void Decode()
        {
            base.Decode();
            missionId = ByteStreamHelper.ReadDataReference(stream);
        }


        public override int GetMessageType()
        {
            return 10108;
        }
    }
}
