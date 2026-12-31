using System;
using System.Collections.Generic;
using System.Text;

namespace CommonBiblioteka
{
    public class Korisnik
    {
        public string KorisIme { get; set; } = string.Empty;
        public string Lozinka { get; set; } = string.Empty;
        public int DodeljeniUdpPort { get; set; }
        public DateTime Aktivnost { get; set; } = DateTime.UtcNow;
    }
}
