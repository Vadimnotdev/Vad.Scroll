using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Message.Avatar;

public class AskForAvatarStreamMessage : PiranhaMessage
{
    public override void Decode()
    {
        base.Decode();

    }
    public override int GetMessageType()
    {
        return 14405;
    }
}
