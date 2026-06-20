using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class ParkiranjeMapiranja : ClassMap<Parkiranje>
    {
        public ParkiranjeMapiranja()
        {
            Table("PARKIRANJE");
            Id(x => x.ParkiranjeId, "PARKIRANJE_ID").GeneratedBy.TriggerIdentity();
            References(x => x.Vozilo).Column("VOZILO_ID").LazyLoad();
            References(x => x.Mesto).Column("MESTO_ID").LazyLoad();
            References(x => x.Zona).Column("ZONA_ID").LazyLoad();
            References(x => x.Karta).Column("KARTA_ID").LazyLoad().Nullable();
            Map(x => x.VremePocetka, "VREME_POCETKA");
            Map(x => x.VremeZavrsetka, "VREME_ZAVRSETKA");
            Map(x => x.ObracunatiIznos, "OBRACUNATI_IZNOS");
        }
    }
}

