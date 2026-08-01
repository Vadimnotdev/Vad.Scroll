using Vad.Scroll.Titan.Logic.Math;
using Vad.Scroll.Titan.Logic.Message;

namespace Vad.Scroll.Logic.Message.Auth;

public class LoginOkMessage : PiranhaMessage
{
    private LogicLong _accountId;
    private LogicLong _homeId;
    private string _passToken;
    private string _facebookId;
    private string _gamecenterId;
    private int _serverMajorVersion;
    private int _serverMinorVersion;
    private int _serverBuild;
    private int _contentVersion;
    private string _serverEnvironment;
    private int _sessionCount;
    private int _playTimeSeconds;
    private int _dysSinceStartedPlaying;
    private string _facebookAppId;
    private string _serverTime;
    private string _accountCreationDate;

    public LoginOkMessage() : base()
    {
        _passToken = "PassToken";
        _facebookId = "id";
        _gamecenterId = "GameCenterId";
        _serverMajorVersion = 2;
        _serverMinorVersion = 0;
        _serverBuild = 1306;
        _contentVersion = 1;
        _serverEnvironment = "integration";
        _sessionCount = 0;
        _playTimeSeconds = 0;
        _dysSinceStartedPlaying = 0;
        _facebookAppId = "id";
        _serverTime = "ServerTime";
        _accountCreationDate = "AccountCreatedDate";

    }

    public override void Encode()
    {
        base.Encode();
        this.stream.WriteLong(this._accountId);
        this.stream.WriteLong(this._homeId);
        this.stream.WriteString(this._passToken);
        this.stream.WriteString(this._facebookId);
        this.stream.WriteString(this._gamecenterId);
        this.stream.WriteVInt(this._serverMajorVersion);
        this.stream.WriteVInt(this._serverMinorVersion);
        this.stream.WriteVInt(this._serverBuild);
        this.stream.WriteVInt(this._contentVersion);
        this.stream.WriteString(this._serverEnvironment);
        this.stream.WriteVInt(0);
        this.stream.WriteVInt(this._playTimeSeconds);
        this.stream.WriteVInt(this._dysSinceStartedPlaying);
        this.stream.WriteString(this._facebookAppId);
        this.stream.WriteString(this._serverTime);
        this.stream.WriteString(this._accountCreationDate);
        this.stream.WriteVInt(0);
    }

    public void SetId(LogicLong id)
    {
        _accountId = id;
        _homeId = id;
    }

    public override int GetMessageType()
    {
        return 20104;
    }

}