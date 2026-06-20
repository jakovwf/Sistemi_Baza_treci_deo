using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class KorisnikMapiranja : ClassMap<Korisnik>
    {
        public KorisnikMapiranja()
        {
            Table("KORISNIK");
            Id(x => x.KorisnikId, "KORISNIK_ID").GeneratedBy.TriggerIdentity();
            Map(x => x.Email, "EMAIL");
            Map(x => x.Telefon1, "TELEFON1");
            Map(x => x.Telefon2, "TELEFON2");
            Map(x => x.Adresa, "ADRESA");
            Map(x => x.StatusNaloga, "STATUS_NALOGA");
            Map(x => x.TipKorisnika, "TIP_KORISNIKA");
            HasMany(x => x.Vozila).KeyColumn("KORISNIK_ID").LazyLoad().Inverse();
            HasMany(x => x.PretplatneKarte).KeyColumn("KORISNIK_ID").LazyLoad().Inverse();
        }
    }

    public class KorisnikFizickoMapiranja : SubclassMap<KorisnikFizicko>
    {
        public KorisnikFizickoMapiranja()
        {
            Table("KORISNIK_FIZICKO");
            KeyColumn("KORISNIK_ID");
            Map(x => x.Ime, "IME");
            Map(x => x.Prezime, "PREZIME");
            Map(x => x.Jmbg, "JMBG");
        }
    }

    public class KorisnikPravnoMapiranja : SubclassMap<KorisnikPravno>
    {
        public KorisnikPravnoMapiranja()
        {
            Table("KORISNIK_PRAVNO");
            KeyColumn("KORISNIK_ID");
            Map(x => x.Naziv, "NAZIV");
            Map(x => x.Pib, "PIB");
            Map(x => x.MaticniBroj, "MATICNI_BROJ");
            Map(x => x.KontaktOsoba, "KONTAKT_OSOBA");
            Map(x => x.Sediste, "SEDISTE");
        }
    }
}

