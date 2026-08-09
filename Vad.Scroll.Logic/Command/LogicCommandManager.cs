using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Debug;

namespace Vad.Scroll.Logic.Command
{
    public class LogicCommandManager
    {
        public static LogicCommand DecodeCommand(ByteStream stream)
        {
            int commandType = stream.ReadVInt();
            LogicCommand command = CreateCommand(commandType);

            command.Decode(stream);
            command.Execute();
            Debugger.Log($"LogicCommandManager: Received command with type {commandType}");
            return command;
        }

        private static LogicCommand CreateCommand(int commandType)
        {
            switch (commandType)
            {
                case 209:
                    return new LogicJoinAllianceCommand();
                default:
                    return null;
            }
        }


        public static void EncodeCommand(LogicServerCommand command, ChecksumEncoder encoder)
        {
            encoder.WriteVInt(command.GetCommandType());
            LogicCommand serverCommand = CreateCommand(command.GetCommandType());

            command.Encode(encoder);
            command.Execute();
        }


    }

}
