using System;
using System.Collections.Generic;

namespace PametniParking.Entiteti
{
    public class PretplatnaKarta
    {
        public virtual int KartaId { get; set; }
        public virtual Korisnik Korisnik { get; set; }
        public virtual string TipPretplate { get; set; }
        public virtual DateTime DatumPocetka { get; set; }
        public virtual DateTime DatumKraja { get; set; }
        public virtual decimal Cena { get; set; }
        public virtual int MaxVozila { get; set; }
        public virtual string Status { get; set; }
        public virtual IList<Zona> Zone { get; set; }

        public PretplatnaKarta() { Zone = new List<Zona>(); }
    }
}
