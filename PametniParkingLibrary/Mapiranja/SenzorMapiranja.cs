using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class SenzorMapiranja : ClassMap<Senzor>
    {
        public SenzorMapiranja()
        {
            Table("SENZOR");
            Id(x => x.SenzorId, "SENZOR_ID").GeneratedBy.TriggerIdentity();
            References(x => x.Mesto).Column("MESTO_ID").LazyLoad();
            Map(x => x.Proizvodjac, "PROIZVODJAC");
            Map(x => x.Model, "MODEL");
            Map(x => x.SerijskiBroj, "SERIJSKI_BROJ");
            Map(x => x.DatumInstalacije, "DATUM_INSTALACIJE");
            Map(x => x.Status, "STATUS");
            Map(x => x.TipSenzora, "TIP_SENZORA");
            HasMany(x => x.Dogadjaji).KeyColumn("SENZOR_ID").LazyLoad().Inverse();
        }
    }

    public class SenzorVideoMapiranja : ClassMap<SenzorVideo>
    {
        public SenzorVideoMapiranja()
        {
            Table("SENZOR_VIDEO");

            Id(x => x.SenzorId, "SENZOR_ID")
                .GeneratedBy.Foreign("Senzor");

            HasOne(x => x.Senzor)
                .Constrained()
                .Cascade.None();

            Map(x => x.Rezolucija, "REZOLUCIJA");
            Map(x => x.UgaoPokrivanja, "UGAO_POKRIVANJA");
            Map(x => x.PrepoznavanjeTablica, "PREPOZNAVANJE_TABLICA");
        }
    }

    public class DogadjajSenzoraMapiranja : ClassMap<DogadjajSenzora>
    {
        public DogadjajSenzoraMapiranja()
        {
            Table("DOGADJAJ_SENZORA");
            Id(x => x.DogadjajId, "DOGADJAJ_ID").GeneratedBy.TriggerIdentity();
            References(x => x.Senzor).Column("SENZOR_ID").LazyLoad();
            Map(x => x.RedniBroj, "REDNI_BROJ");
            Map(x => x.VremNastanka, "VREME_NASTANKA");
            Map(x => x.TipDogadjaja, "TIP_DOGADJAJA");
            Map(x => x.OcitanaVrednost, "OCITANA_VREDNOST");
            Map(x => x.NivoPouzdanosti, "NIVO_POUZDANOSTI");
            References(x => x.PotvrdaSenzor).Column("POTVRDA_SENZOR_ID").LazyLoad().Nullable();
            Map(x => x.PotvrdaOperater, "POTVRDA_OPERATER");
        }
    }
}

