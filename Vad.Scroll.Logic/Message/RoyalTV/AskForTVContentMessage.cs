using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Message.RoyalTV;

public class AskForTVContentMessage : PiranhaMessage
{
    public override void Decode()
    {
        base.Decode();

    }
    public override int GetMessageType()
    {
        return 14402;
    }
}
