using Vad.Scroll.Titan.Logic.DataStream;

namespace Vad.Scroll.Logic.Command
{
    public class LogicServerCommand: LogicCommand
    {
        private int _id;
        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(_id);
            base.Encode(encoder);
        }

        public void SetId(int id)
        {
            _id = id;
        }

        public override bool CanExecute()
        {
            return true;
        }

        public override void Execute()
        {

        }
        public override int GetCommandType()
        {
            return 0;
        }
    }
}
