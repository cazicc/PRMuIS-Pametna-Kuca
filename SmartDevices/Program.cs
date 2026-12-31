using CommonBiblioteka;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SmartDevices
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string ServerIP = Environment.GetEnvironmentVariable("SMART_HOME_SERVER_IP")?? NetConfig.DefaultServerIP;
            for(int i=0;i<args.Length-1;i++)
            {
                if (args[i]=="--server-ip")
                {
                    ServerIP = args[i+1];
                }
            }

            //default vrednosti
            string id = "svetlo-1";
            string naziv = "Dnevna soba - Svetla";
            TipUr tip = TipUr.Svetla;
            int listenPort = NetConfig.BaseDeviceUdpPort;
            string serverIp = NetConfig.DefaultServerIP;

            for (int i = 0; i < args.Length - 1; i++)
            {
                switch (args[i])
                {
                    case "--id": id = args[i + 1]; break;
                    case "--naziv": naziv = args[i + 1]; break;
                    case "--tip":
                        if (Enum.TryParse<TipUr>(args[i + 1], true, out var parsedTip))
                            tip = parsedTip;
                        break;
                    case "--port":
                        if (int.TryParse(args[i + 1], out var parsedPort))
                            listenPort = parsedPort;
                        break;
                    case "--server-ip": serverIp = args[i + 1]; break;
                }
            }

            var uredjaj = new Uredjaj
            {
                Id = id,
                Naziv = naziv,
                Tip = tip,
                UdpPort = listenPort,
                Stanje = InicijalnoStanje(tip)
            };


            //ne diraj dalje dok ne zavrsim

            static Dictionary<string, string> InicijalnoStanje(TipUr tip) => tip switch
            {
                TipUr.Svetla => new() { ["ukljuceno"] = "false", ["intenzitet"] = "100" },
                TipUr.Klima => new() { ["ukljuceno"] = "false", ["temperatura"] = "22", ["mod"] = "hladjenje" },
                TipUr.Kapija => new() { ["otvoreno"] = "false" },
                _ => new()
            };
        }
    }
}
