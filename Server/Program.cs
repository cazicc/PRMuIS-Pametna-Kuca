using CommonBiblioteka;
using System.Net;
using System.Net.Sockets;

namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Provera i prihvata IP adresu sa portom ukoliko se pokrece na vise uredjaja
            IPAddress lIP = IPAddress.Any;
            for(int i=0;i<args.Length-1;i++)
            {
                if (args[i]=="--ip" && IPAddress.TryParse(args[i+1],out var parsirano))
                {
                    lIP = parsirano;
                }
            }
            int Port = NetConfig.TcpAuthPort;

            Console.WriteLine($"Server je pokrenut na {lIP}:{Port}");
        }
    }
}
