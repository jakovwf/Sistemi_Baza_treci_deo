using System.Collections.Generic;

namespace PametniParking.Entiteti
{
    public class Korisnik
    {
        public virtual int KorisnikId { get; set; }
        public virtual string Email { get; set; }
        public virtual string Telefon1 { get; set; }
        public virtual string Telefon2 { get; set; }
        public virtual string Adresa { get; set; }
        public virtual string StatusNaloga { get; set; }
        public virtual string TipKorisnika { get; set; }
        public virtual IList<Vozilo> Vozila { get; set; }
        public virtual IList<PretplatnaKarta> PretplatneKarte { get; set; }

        public Korisnik()
        {
            Vozila = new List<Vozilo>();
            PretplatneKarte = new List<PretplatnaKarta>();
        }
    }

    public class KorisnikFizicko : Korisnik
    {
        public virtual string Ime { get; set; }
        public virtual string Prezime { get; set; }
        public virtual string Jmbg { get; set; }
    }

    public class KorisnikPravno : Korisnik
    {
        public virtual string Naziv { get; set; }
        public virtual string Pib { get; set; }
        public virtual string MaticniBroj { get; set; }
        public virtual string KontaktOsoba { get; set; }
        public virtual string Sediste { get; set; }
    }
}
