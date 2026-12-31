using System;
using System.Collections.Generic;
using System.Text;

namespace CommonBiblioteka
{

    public enum TipUr
    {
        Svetla,
        Kapija,
        Klima
    }
    public class Uredjaj
    {
        public string Id { get; set; } = string.Empty;
        public string Naziv { get; set; } = string.Empty;
        public TipUr Tip { get; set; }
        public int UdpPort { get; set; }
        public Dictionary<string, string> Stanje { get; set; } = new();
    }
}
