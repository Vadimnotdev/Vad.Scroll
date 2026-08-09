using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Logic.Helper;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Command
{
    public class LogicCommand
    {
        private int _tickWhenGiven;
        private int _executeTick;
        private LogicLong _executorAccountId;
        public virtual void Decode(ByteStream stream)
        {
            _tickWhenGiven = stream.ReadVInt();
            _executeTick = stream.ReadVInt();
            _executorAccountId = ByteStreamHelper.DecodeLogicLong(stream);
        }

        public virtual void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(_tickWhenGiven);
            encoder.WriteVInt(_executeTick);
            ByteStreamHelper.EncodeLogicLong(encoder, _executorAccountId);
        }

        public virtual int GetTickWhenGiven()
        {
            return _tickWhenGiven;
        }

        public virtual int GetExecuteTick()
        {
            return _executeTick;
        }

        public virtual LogicLong GetExecutorAccountId()
        {
            return _executorAccountId;
        }

        public virtual void SetTickWhenGiven(int tick)
        {
            _tickWhenGiven = tick;
        }

        public virtual void SetExecuteTick(int tick)
        {
            _executeTick = tick;
        }

        public virtual void SetExecutorAccountId(LogicLong id)
        {
            _executorAccountId = id;
        }

        public virtual bool CanExecute() 
        {
            return true;
        }

        public virtual void Execute()
        {

        }
        public virtual int GetCommandType()
        {
            return 0;
        }
    }
}
