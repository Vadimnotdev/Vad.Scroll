using Vad.Scroll.Server.Network.TCP;

namespace Vad.Scroll.Server;

class Program
{
    private static readonly TaskCompletionSource<bool> exit = new TaskCompletionSource<bool>();

    public static async Task Main()
    {
        DisplayInfo();

        TCPGateway tcpGateway = new();
        tcpGateway.Start();

        await exit.Task;
    }


    private static void DisplayInfo()
    {
        Console.WriteLine("""

    @@@@    @@@@                     @@@*         =@@@@@@@@                                       @@@@   @@@-             
    @@@@   -@@@    @@@@@@@%          @@@%         @@@@@+        =@@@@@   @@@@@@@@:     @@@@@@@    @@@@   @@@.             
     @@@-  @@@        #@@@@      =@@@@@@%        @@@@@        @@@@@=    =@@@  +@@@@  @@@@@@@@@@@  @@@@   @@@.             
     @@@@ @@@+       +@@@@@=  @@@@##@@@@%        @@@@@@@@@@. +@@@:      =@@@   @@@@  @@@%   @@@@  @@@@   @@@.             
      @@@@@@@    =@@@@: @@@*  @@@.   @@@*              @@@@* @@@@       =@@@@@@@@@   @@@%   @@@@  @@@@   @@@.             
      @@@@@@     @@@@   @@@* :@@@.   @@@*            #@@@@@  #@@@%      -@@@-%@@@@   @@@@   @@@@  *@@@   @@@.             
      .@@@@=      @@@@@@@@@+  -@@@@@@@@@=  =@@@   @@@@@@@     @@@@@@@@  .@@@   @@@@   @@@@@@@@@   *@@@   @@@.         
    """);
        Console.WriteLine("By vadim_not_dev.\n");
        Console.WriteLine("Server started on 0.0.0.0:9339");

    }

}