using System.Collections.Generic;

namespace PametniParking.Entiteti
{
    public class Vozilo
    {
        public virtual int VoziloId { get; set; }
        public virtual Korisnik Korisnik { get; set; }
        public virtual string RegistarskaOznaka { get; set; }
        public virtual string DrzavaRegist { get; set; }
        public virtual string Marka { get; set; }
        public virtual string Model { get; set; }
        public virtual string TipVozila { get; set; }
        public virtual decimal? DuzinaM { get; set; }
        public virtual decimal? SirinaM { get; set; }
        public virtual string Pogon { get; set; }
        public virtual IList<Parkiranje> Parkiranja { get; set; }

        public Vozilo() { Parkiranja = new List<Parkiranje>(); }
        public override string ToString() => $"{RegistarskaOznaka} - {Marka} {Model}";
    }
}
