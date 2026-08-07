using Vad.Scroll.Titan.Logic.Message;
using Vad.Scroll.Logic.Helper;

namespace Vad.Scroll.Logic.Message.Alliance
{
    public class SearchAlliancesMessage: PiranhaMessage
    {
        private string _searchString;
        private int _desiredRegion;
        private int _minMembers;
        private int _maxMembers;
        private int _minTrophies;
        private bool _findOnlyJoinableClans;

        public override void Decode()
        {
            base.Decode();
            _searchString = stream.ReadString();
            _desiredRegion = ByteStreamHelper.ReadDataReference(stream);
            _minMembers = stream.ReadInt();
            _maxMembers = stream.ReadInt();
            _minTrophies = stream.ReadInt();
            _findOnlyJoinableClans = stream.ReadBoolean();
            stream.ReadInt();
            stream.ReadInt();
        }

        public string GetSearchString()
        {
            return _searchString;
        }

        public int GetDesiredRegion()
        {
            return _desiredRegion;
        }
        
        public int GetMinMembers()
        {
            return _minMembers;
        }

        public int GetMexMembers()
        {
            return _maxMembers;
        }

        public int GetMinTrophies()
        {
            return _minTrophies;
        }

        public bool GetFindOnlyJoinableClans()
        {
            return _findOnlyJoinableClans;
        }

        public override int GetMessageType()
        {
            return 14324;
        }
    }
}
