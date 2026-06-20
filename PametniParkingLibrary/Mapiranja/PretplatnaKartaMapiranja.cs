using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class PretplatnaKartaMapiranja : ClassMap<PretplatnaKarta>
    {
        public PretplatnaKartaMapiranja()
        {
            Table("PRETPLATNA_KARTA");
            Id(x => x.KartaId, "KARTA_ID").GeneratedBy.TriggerIdentity();
            References(x => x.Korisnik).Column("KORISNIK_ID").LazyLoad();
            Map(x => x.TipPretplate, "TIP_PRETPLATE");
            Map(x => x.DatumPocetka, "DATUM_POCETKA");
            Map(x => x.DatumKraja, "DATUM_KRAJA");
            Map(x => x.Cena, "CENA");
            Map(x => x.MaxVozila, "MAX_VOZILA");
            Map(x => x.Status, "STATUS");
            HasManyToMany(x => x.Zone)
                .Table("PRETPLATNA_KARTA_ZONA")
                .ParentKeyColumn("KARTA_ID")
                .ChildKeyColumn("ZONA_ID");
        }
    }
}

