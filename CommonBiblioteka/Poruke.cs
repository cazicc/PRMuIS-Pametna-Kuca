using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace CommonBiblioteka
{
    public enum TipPor
    {
        LoginZahtev,
        LoginOdgovor,
        KomandaUredjaju,
        OdgovorUredjaja,
        IstekSesije,
        Greska
    }
    internal class Poruke
    {
        public TipPor Tip { get; set; }
        public string Posiljalac { get; set; } = string.Empty;
        public string Primalac { get; set; } = string.Empty;
        public string UredjajId { get; set; } = string.Empty;
        public string Akcija { get; set; } = string.Empty;
        public Dictionary<string, string> Parametri { get; set; } = new();
        public string Tekst { get; set; } = string.Empty;
        public DateTime VremeUtc { get; set; } = DateTime.UtcNow;

        public string UJson() => JsonSerializer.Serialize(this);

        public static Poruke? IzJsona(string json) =>
            JsonSerializer.Deserialize<Poruke>(json);
    }
}
