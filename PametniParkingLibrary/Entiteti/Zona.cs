using System.Collections.Generic;

namespace PametniParking.Entiteti
{
    public class Zona
    {
        public virtual int ZonaId { get; set; }
        public virtual string Naziv { get; set; }
        public virtual string GeografskoPodrocje { get; set; }
        public virtual string TipZone { get; set; }
        public virtual decimal? OsnovnaTarifa { get; set; }
        public virtual int? MaxVremeMin { get; set; }
        public virtual string PravilaNaplate { get; set; }
        public virtual IList<ParkingMesto> ParkingMesta { get; set; }
        public virtual IList<PretplatnaKarta> PretplatneKarte { get; set; }

        public Zona()
        {
            ParkingMesta = new List<ParkingMesto>();
            PretplatneKarte = new List<PretplatnaKarta>();
        }
    }

    public class ZonaFiksna : Zona
    {
        public virtual IList<TarifniInterval> TarifniIntervali { get; set; }
        public ZonaFiksna() { TarifniIntervali = new List<TarifniInterval>(); }
    }

    public class ZonaKomercijalna : Zona
    {
        public virtual IList<DinamickaTarifa> DinamickeTarife { get; set; }
        public ZonaKomercijalna() { DinamickeTarife = new List<DinamickaTarifa>(); }
    }

    public class ZonaRezidencijalna : Zona { }

    public class ZonaSpecijalna : Zona { }
}
