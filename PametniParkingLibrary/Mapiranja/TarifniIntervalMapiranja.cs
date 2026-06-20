using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class TarifniIntervalMapiranja : ClassMap<TarifniInterval>
    {
        public TarifniIntervalMapiranja()
        {
            Table("TARIFNI_INTERVAL");
            Id(x => x.IntervalId, "INTERVAL_ID").GeneratedBy.TriggerIdentity();
            References(x => x.Zona).Column("ZONA_ID").LazyLoad();
            Map(x => x.TipDana, "TIP_DANA");
            Map(x => x.NazivIntervala, "NAZIV_INTERVALA");
            Map(x => x.VremeOd, "VREME_OD");
            Map(x => x.VremeDo, "VREME_DO");
            Map(x => x.CenaPosatu, "CENA_PO_SATU");
        }
    }
}

