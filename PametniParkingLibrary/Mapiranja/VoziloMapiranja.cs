using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class VoziloMapiranja : ClassMap<Vozilo>
    {
        public VoziloMapiranja()
        {
            Table("VOZILO");
            Id(x => x.VoziloId, "VOZILO_ID").GeneratedBy.TriggerIdentity();
            References(x => x.Korisnik).Column("KORISNIK_ID").LazyLoad();
            Map(x => x.RegistarskaOznaka, "REGISTARSKA_OZNAKA");
            Map(x => x.DrzavaRegist, "DRZAVA_REGIST");
            Map(x => x.Marka, "MARKA");
            Map(x => x.Model, "MODEL");
            Map(x => x.TipVozila, "TIP_VOZILA");
            Map(x => x.DuzinaM, "DUZINA_M");
            Map(x => x.SirinaM, "SIRINA_M");
            Map(x => x.Pogon, "POGON");
            HasMany(x => x.Parkiranja).KeyColumn("VOZILO_ID").LazyLoad().Inverse();
        }
    }
}

