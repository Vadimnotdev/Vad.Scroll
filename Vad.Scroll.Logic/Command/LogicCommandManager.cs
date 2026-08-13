using Vad.Scroll.Logic.Donation;
using Vad.Scroll.Logic.Entry.Stream;
using Vad.Scroll.Logic.Message.Alliance;
using Vad.Scroll.Logic.Message.Avatar;
using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Debug;
using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Command
{
    public class LogicCommandManager
    {
        private int commandType;
        public static void DecodeCommand(ByteStream stream, List<PiranhaMessage> responses)
        {
            int commandType = stream.ReadVInt();
            LogicCommand command = CreateCommand(commandType);

            if (command == null)
            {
                Debugger.Log($"LogicCommandManager: Received unknown command with type {commandType}");
                return;
            }

            command.Decode(stream);
            command.Execute();
            Debugger.Log($"LogicCommandManager: Received command with type {commandType}");

            PiranhaMessage response = CreateResponse(command);
            if (response != null)
            {
                responses.Add(response);
            }
        }

        private static LogicCommand CreateCommand(int commandType)
        {
            switch (commandType)
            {
                case 208:
                    return new LogicLeaveAllianceCommand();
                case 209:
                    return new LogicJoinAllianceCommand();
                case 533:
                    return new LogicSendAllianceMailCommand();
                case 524:
                    return new LogicRequestSpellsCommand();
                default:  
                    return null;
                    
            }
        }

        private static PiranhaMessage CreateResponse(LogicCommand cmd)
        {
            switch (cmd)
            {
                case LogicSendAllianceMailCommand mailCommand:
                    return OnLogicSendAllianceMailCommand(mailCommand);
                case LogicRequestSpellsCommand requestSpellsCommand:
                    return OnLogicRequestSpellsCommand(requestSpellsCommand);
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

        public int GetCommandType()
        {
            return commandType;
        }

        private static AvatarStreamEntryMessage OnLogicSendAllianceMailCommand(LogicSendAllianceMailCommand command)
        {
            AllianceMailAvatarStreamEntry entry = new();
            entry.SetId(new LogicLong(0, 1));
            entry.SetSenderAvatarId(new LogicLong(0, 1));
            entry.SetSenderExpLevel(10);
            entry.SetIsRemoved(false);
            entry.SetIsNew(true);
            entry.SetMessage(command.GetMessage());
            entry.SetSenderHomeId(new LogicLong(0, 1));
            entry.SetTitle(command.GetTitle());
            entry.SetAllianceId(new LogicLong(0, 1));
            entry.SetAllianceName("Wise Team");
            entry.SetAllianceBadge(0);

            AvatarStreamEntryMessage message = new();
            message.SetAvatarStreanEntry(entry);
            return message;
        }

        private static AllianceStreamEntryMessage OnLogicRequestSpellsCommand(LogicRequestSpellsCommand command)
        {
            List<DonationContainer> donationContainers = [];
            for(int i = 0; i < command.GetSpellList().Count; i++)
            {
                DonationContainer donationContainer = new();
                donationContainer.SetAvatarId(new LogicLong(0, 1));
                donationContainer.AddSpell(command.GetSpellList()[i]);
                donationContainer.SetSpellType(command.GetSpellType());
                donationContainers.Add(donationContainer);
            }

            DonateStreamEntry donateStreamEntry = new();
            donateStreamEntry.SetId(new LogicLong(0, MessageCounter.GetCount()));
            donateStreamEntry.SetSenderAvatarId(new LogicLong(0, 1));
            donateStreamEntry.SetHomeid(new LogicLong(0, 1));
            donateStreamEntry.SetSenderName("VadimNotDev");
            donateStreamEntry.SetSenderLevel(10);
            donateStreamEntry.SetSenderRole(1);
            donateStreamEntry.SetAgeSeconds(1);
            donateStreamEntry.SetIsRemoved(false);

            donateStreamEntry.SetDonationContainers(donationContainers);
            donateStreamEntry.SetSpells(command.GetSpellList());
            donateStreamEntry.SetSpellsType(command.GetSpellType());
            donateStreamEntry.SetTotalCapacity(command.GetSpellList().Count);
            donateStreamEntry.SetUsedCapacity(0);//Donated cards count
            donateStreamEntry.SetMessage(command.GetMessage());

            AllianceStreamEntryMessage allianceStreamEntryMessage = new AllianceStreamEntryMessage();
            allianceStreamEntryMessage.SetAllianceStreamEntry(donateStreamEntry);
            return allianceStreamEntryMessage;
        }

    }

}
