using System.Collections.Generic;

namespace PametniParking.Entiteti
{
    public class ParkingMesto
    {
        public virtual int MestoId { get; set; }
        public virtual Zona Zona { get; set; }
        public virtual string Oznaka { get; set; }
        public virtual string GeografskaLok { get; set; }
        public virtual string Status { get; set; }
        public virtual string TipMesta { get; set; }
        public virtual FiziKarakMesta FizickeKarakteristike { get; set; }
        public virtual MestoInvalid MestoInvalid { get; set; }
        public virtual PunjacMesta PunjacMesta { get; set; }
        public virtual IList<Senzor> Senzori { get; set; }
        public virtual IList<Parkiranje> Parkiranja { get; set; }

        public ParkingMesto()
        {
            Senzori = new List<Senzor>();
            Parkiranja = new List<Parkiranje>();
        }
    }

    public class FiziKarakMesta
    {
        public virtual int MestoId { get; set; }
        public virtual decimal? MaxDuzinaVozila { get; set; }
        public virtual string Natkrivenost { get; set; }
        public virtual string KameraSenzorId { get; set; }
        public virtual ParkingMesto Mesto { get; set; }
    }

    public class MestoInvalid
    {
        public virtual int MestoId { get; set; }
        public virtual string NivoPristupacnosti { get; set; }
        public virtual ParkingMesto Mesto { get; set; }
    }

    public class PunjacMesta
    {
        public virtual int MestoId { get; set; }
        public virtual decimal SnagaKw { get; set; }
        public virtual string TipKonektora { get; set; }
        public virtual int BrojPrikljucaka { get; set; }
        public virtual string RezimiPunjenja { get; set; }
        public virtual ParkingMesto Mesto { get; set; }
    }
}
