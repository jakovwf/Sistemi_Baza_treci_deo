using System;

namespace PametniParking.Entiteti
{
    public class Parkiranje
    {
        public virtual int ParkiranjeId { get; set; }
        public virtual Vozilo Vozilo { get; set; }
        public virtual ParkingMesto Mesto { get; set; }
        public virtual Zona Zona { get; set; }
        public virtual DateTime VremePocetka { get; set; }
        public virtual DateTime? VremeZavrsetka { get; set; }
        public virtual decimal? ObracunatiIznos { get; set; }
        public virtual PretplatnaKarta Karta { get; set; }
    }
}
