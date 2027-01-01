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

            //model uredjaja
            var uredjaj = new Uredjaj
            {
                Id = id,
                Naziv = naziv,
                Tip = tip,
                UdpPort = listenPort,
                Stanje = InicijalnoStanje(tip)
            };

            using var udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            udpSocket.Bind(new IPEndPoint(IPAddress.Any, listenPort));

            Console.WriteLine($"[{uredjaj.Id}] {uredjaj.Naziv} ({uredjaj.Tip}) sluša na UDP portu {listenPort}");
            Console.WriteLine($"Podrazumevani server IP: {serverIp}");
            PrikaziStanje(uredjaj);

            var buffer = new byte[4096];

            // kupljenje UDP i adrese servera
            while (true)
            {
                EndPoint posiljalacEp = new IPEndPoint(IPAddress.Any, 0);
                int primljeno = udpSocket.ReceiveFrom(buffer, ref posiljalacEp);
                string json = Encoding.UTF8.GetString(buffer, 0, primljeno);

                Poruke? zahtev;
                try
                {
                    zahtev = Poruke.IzJsona(json);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[{uredjaj.Id}] Nevalidan JSON: {ex.Message}");
                    continue;
                }

                if (zahtev is null || zahtev.Tip != TipPor.KomandaUredjaju)
                    continue;

                Console.WriteLine($"[{uredjaj.Id}] Primljena komanda '{zahtev.Akcija}' od {posiljalacEp}");

                string opisOdgovora = PrimeniKomandu(uredjaj, zahtev);
                
                //odgovor uredjaja
                var odgovor = new Poruke
                {
                    Tip = TipPor.OdgovorUredjaja,
                    Posiljalac = uredjaj.Id,
                    Primalac = zahtev.Posiljalac,
                    UredjajId = uredjaj.Id,
                    Akcija = zahtev.Akcija,
                    Tekst = opisOdgovora,
                    Parametri = new Dictionary<string, string>(uredjaj.Stanje)
                };

                byte[] odgovorBajtovi = Encoding.UTF8.GetBytes(odgovor.UJson());
                udpSocket.SendTo(odgovorBajtovi, posiljalacEp);

                PrikaziStanje(uredjaj);
            }

            //primena parametara na uredjaje
            static string PrimeniKomandu(Uredjaj u, Poruke p)
            {
                string akcija = p.Akcija.Trim().ToLowerInvariant();

                switch (u.Tip)
                {
                    case TipUr.Svetla:
                        if (akcija == "ukljuci") u.Stanje["ukljuceno"] = "true";
                        else if (akcija == "iskljuci") u.Stanje["ukljuceno"] = "false";
                        else if (akcija == "intenzitet" && p.Parametri.TryGetValue("vrednost", out var intenzitet))
                            u.Stanje["intenzitet"] = intenzitet;
                        else return $"Nepoznata akcija '{p.Akcija}' za svetla.";
                        return $"Svetla ažurirana: ukljuceno={u.Stanje["ukljuceno"]}, intenzitet={u.Stanje["intenzitet"]}";

                    case TipUr.Klima:
                        if (akcija == "ukljuci") u.Stanje["ukljuceno"] = "true";
                        else if (akcija == "iskljuci") u.Stanje["ukljuceno"] = "false";
                        else if (akcija == "temperatura" && p.Parametri.TryGetValue("vrednost", out var temp))
                            u.Stanje["temperatura"] = temp;
                        else if (akcija == "mod" && p.Parametri.TryGetValue("vrednost", out var mod))
                            u.Stanje["mod"] = mod;
                        else return $"Nepoznata akcija '{p.Akcija}' za klimu.";
                        return $"Klima ažurirana: ukljuceno={u.Stanje["ukljuceno"]}, temp={u.Stanje["temperatura"]}, mod={u.Stanje["mod"]}";

                    case TipUr.Kapija:
                        if (akcija == "otvori") u.Stanje["otvoreno"] = "true";
                        else if (akcija == "zatvori") u.Stanje["otvoreno"] = "false";
                        else return $"Nepoznata akcija '{p.Akcija}' za kapiju.";
                        return $"Kapija ažurirana: otvoreno={u.Stanje["otvoreno"]}";

                    default:
                        return "Nepoznat tip uređaja.";
                }
            }

            //pomocna inicijalna metoda za stanje uredjaja 
            static Dictionary<string, string> InicijalnoStanje(TipUr tip) => tip switch
            {
                TipUr.Svetla => new() { ["ukljuceno"] = "false", ["intenzitet"] = "100" },
                TipUr.Klima => new() { ["ukljuceno"] = "false", ["temperatura"] = "22", ["mod"] = "hladjenje" },
                TipUr.Kapija => new() { ["otvoreno"] = "false" },
                _ => new()
            };

            //ispis
            static void PrikaziStanje(Uredjaj u)
            {
                string parovi = string.Join(", ", u.Stanje.Select(kv => $"{kv.Key}={kv.Value}"));
                Console.WriteLine($"  -> Stanje: [{parovi}]");
            }
        }
    }
}
