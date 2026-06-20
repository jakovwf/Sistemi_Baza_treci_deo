using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class DinamickaTarifaMapiranja : ClassMap<DinamickaTarifa>
    {
        public DinamickaTarifaMapiranja()
        {
            Table("DINAMICKA_TARIFA");
            Id(x => x.TarifaId, "TARIFA_ID").GeneratedBy.TriggerIdentity();
            References(x => x.Zona).Column("ZONA_ID").LazyLoad();
            Map(x => x.VaziOd, "VAZI_OD");
            Map(x => x.VaziDo, "VAZI_DO");
            Map(x => x.CenaPosatu, "CENA_PO_SATU");
            Map(x => x.FaktorPopunjenosti, "FAKTOR_POPUNJENOSTI");
            Map(x => x.TrajanjeMin, "TRAJANJE_MIN");
            Map(x => x.PosebanDogadjaj, "POSEBAN_DOGADJAJ");
            HasMany(x => x.Promene).KeyColumn("TARIFA_ID").LazyLoad().Inverse();
        }
    }

    public class PromenaDinTarifeMapiranja : ClassMap<PromenaDinTarife>
    {
        public PromenaDinTarifeMapiranja()
        {
            Table("PROMENA_DIN_TARIFE");
            Id(x => x.PromenaId, "PROMENA_ID").GeneratedBy.TriggerIdentity();
            References(x => x.Tarifa).Column("TARIFA_ID").LazyLoad();
            Map(x => x.PocetakVazenja, "POCETAK_VAZENJA");
            Map(x => x.KrajVazenja, "KRAJ_VAZENJA");
            Map(x => x.RazlogPromene, "RAZLOG_PROMENE");
            Map(x => x.Inicirao, "INICIRAO");
        }
    }
}

