using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;
namespace Vad.Scroll.Logic.Message.Auth
{
    public class LoginMessage : PiranhaMessage
    {
        private LogicLong _accountId;
        private string _PassToken;
        private int _ClientMajorVersion;
        private int _ClientMinorVersion;
        private int _ClientBuild;
        private string _ResourceSha;
        private string _UDID;
        private string _OpenUDID;
        private string _MacAddress;
        private string _Device;
        private string _ADID;
        private string _OSVersion;
        private bool _isAndroid;


        public override void Decode()
        {
            base.Decode();
            _accountId = this.stream.ReadLong();
            _PassToken = this.stream.ReadString();
            _ClientMajorVersion = this.stream.ReadVInt();
            _ClientMinorVersion = this.stream.ReadVInt();
            _ClientBuild = this.stream.ReadVInt();
            _ResourceSha = this.stream.ReadString();
            _UDID = this.stream.ReadString();
            _OpenUDID = this.stream.ReadString();
            _MacAddress = this.stream.ReadString();
            _Device = this.stream.ReadString();
            _ADID = this.stream.ReadString();
            _OSVersion = this.stream.ReadString();
            _isAndroid = this.stream.ReadBoolean();
        }

        public LogicLong GetAccountId()
        {
            return _accountId;
        }

        public string? GetPassToken()
        {
            return _PassToken;
        }

        public int GetMajorVersion()
        {
            return _ClientMajorVersion;
        }

        public int GetMinorVersion()
        {
            return _ClientMinorVersion;
        }

        public int GetBuild()
        {
            return _ClientBuild;
        }

        public string GetResourceSHA()
        {
            return _ResourceSha;
        }

        public string GetDevice()
        {
            return _Device;
        }

        public string GetOSVersion()
        {
            return _OSVersion;
        }


        public override int GetMessageType()
        {
            return 10101;
        }
    }
}
