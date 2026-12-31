using CommonBiblioteka;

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
        }
    }
}
