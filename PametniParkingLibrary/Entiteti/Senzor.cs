using System;
using System.Collections.Generic;

namespace PametniParking.Entiteti
{
    public class Senzor
    {
        public virtual int SenzorId { get; set; }
        public virtual ParkingMesto Mesto { get; set; }
        public virtual string Proizvodjac { get; set; }
        public virtual string Model { get; set; }
        public virtual string SerijskiBroj { get; set; }
        public virtual DateTime DatumInstalacije { get; set; }
        public virtual string Status { get; set; }
        public virtual string TipSenzora { get; set; }
        public virtual SenzorVideo SenzorVideo { get; set; }
        public virtual IList<DogadjajSenzora> Dogadjaji { get; set; }

        public Senzor() { Dogadjaji = new List<DogadjajSenzora>(); }
    }

    public class SenzorVideo
    {
        public virtual int SenzorId { get; set; }
        public virtual string Rezolucija { get; set; }
        public virtual decimal? UgaoPokrivanja { get; set; }
        public virtual string PrepoznavanjeTablica { get; set; }
        public virtual Senzor Senzor { get; set; }
    }

    public class DogadjajSenzora
    {
        public virtual int DogadjajId { get; set; }
        public virtual Senzor Senzor { get; set; }
        public virtual int RedniBroj { get; set; }
        public virtual DateTime VremNastanka { get; set; }
        public virtual string TipDogadjaja { get; set; }
        public virtual string OcitanaVrednost { get; set; }
        public virtual decimal? NivoPouzdanosti { get; set; }
        public virtual Senzor PotvrdaSenzor { get; set; }
        public virtual string PotvrdaOperater { get; set; }
    }
}
