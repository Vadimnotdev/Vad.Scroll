using System.Text;
using Vad.Scroll.Logic.Data;
using Vad.Scroll.Titan.Logic.DataStream;
using Vad.Scroll.Titan.Logic.Debug;
using Vad.Scroll.Titan.Logic.Math;

namespace Vad.Scroll.Logic.Helper
{
    public class ByteStreamHelper
    {
        public static void WriteDataReference(ByteStream stream, int type, int id)
        {
            if (type <= 0)
            {
                stream.WriteVInt(0);
                return;
            }

            stream.WriteVInt(type);
            stream.WriteVInt(id);
        }

        public static void WriteDataReference(ChecksumEncoder encoder, int type, int id)
        {
            if (type <= 0)
            {
                encoder.WriteVInt(0);
                return;
            }

            encoder.WriteVInt(type);
            encoder.WriteVInt(id);
        }

        public static void WriteDataReference(ByteStream stream, int globalid)
        {
            if (globalid <= 0)
            {
                stream.WriteVInt(0);
                return;
            }

            stream.WriteVInt(GlobalID.GetClassID(globalid));
            stream.WriteVInt(GlobalID.GetInstanceID(globalid));
        }

        public static void WriteDataReference(ChecksumEncoder encoder, int globalid)
        {
            if (globalid <= 0)
            {
                encoder.WriteVInt(0);
                return;
            }

            encoder.WriteVInt(GlobalID.GetClassID(globalid));
            encoder.WriteVInt(GlobalID.GetInstanceID(globalid));
        }

        public static int ReadDataReference(ByteStream stream)
        {
            int type = stream.ReadVInt();

            if (type <= 0) return 0;

            int id = stream.ReadVInt();

            return GlobalID.CreateGlobalID(type, id);
        }

        public static void EncodeLogicLong(ByteStream stream, LogicLong id)
        {
            stream.WriteVInt(id.GetHigherInt());
            stream.WriteVInt(id.GetLowerInt());
        }

        public static void EncodeLogicLong(ChecksumEncoder encoder, LogicLong id)
        {
            encoder.WriteVInt(id.GetHigherInt());
            encoder.WriteVInt(id.GetLowerInt());
        }

        public static LogicLong DecodeLogicLong(ByteStream stream)
        {
            int high = stream.ReadVInt();
            int low = stream.ReadVInt();

            return new LogicLong(high, low);
        }

        public static void EncodeIntList(ByteStream stream, List<int> ints)
        {
            stream.WriteVInt(ints.Count);

            foreach (int i in ints) stream.WriteVInt(i);
        }

        public static void EncodeSpellList(ChecksumEncoder encoder, int spelltype, List<int> spells)
        {
            if (spells.Count > 0)
            {
                encoder.WriteVInt(spells.Count);
                for (int i = 0;  i < spells.Count; i++)
                {
                    WriteDataReference(encoder, spelltype, spells[i]);
                }
            }
        }

        public static void EncodeSpellList(ByteStream stream, int spelltype, List<int> spells)
        {
            if (spells.Count > 0)
            {
                stream.WriteVInt(spells.Count);
                for (int i = 0; i < spells.Count; i++)
                {
                    WriteDataReference(stream, spelltype, spells[i]);
                }
            }
        }

        public static List<int> DecodeSpellList(ByteStream stream)
        {
            int count = stream.ReadVInt();
            List<int> spellDatas = [];

            if (count > -1)
            {
                if (count >= 200)
                {
                    Debugger.Warning($"DecodeSpellList: List size too big. {count}");
                }

                for (int i = 0; i < count; i++)
                {
                    int DataReference = ReadDataReference(stream);
                    spellDatas.Add(DataReference);
                }
            }

            return spellDatas;
        }
    }
}