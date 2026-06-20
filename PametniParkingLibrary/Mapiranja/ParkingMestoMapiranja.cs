using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class ParkingMestoMapiranja : ClassMap<ParkingMesto>
    {
        public ParkingMestoMapiranja()
        {
            Table("PARKING_MESTO");

            Id(x => x.MestoId, "MESTO_ID")
                .GeneratedBy.TriggerIdentity();

            References(x => x.Zona)
                .Column("ZONA_ID")
                .LazyLoad();

            Map(x => x.Oznaka, "OZNAKA");
            Map(x => x.GeografskaLok, "GEOGRAFSKA_LOK");
            Map(x => x.Status, "STATUS");
            Map(x => x.TipMesta, "TIP_MESTA");

            HasMany(x => x.Senzori)
                .KeyColumn("MESTO_ID")
                .Inverse();

            HasMany(x => x.Parkiranja)
                .KeyColumn("MESTO_ID")
                .Inverse();

            HasOne(x => x.FizickeKarakteristike)
                .Cascade.None();

            HasOne(x => x.MestoInvalid)
                .Cascade.None();

            HasOne(x => x.PunjacMesta)
                .Cascade.None();
        }
    }

    public class FiziKarakMestaMapiranja : ClassMap<FiziKarakMesta>
    {
        public FiziKarakMestaMapiranja()
        {
            Table("FIZI_KARAK_MESTA");

            Id(x => x.MestoId, "MESTO_ID").GeneratedBy.Foreign("Mesto");

            HasOne(x => x.Mesto)
                .Constrained()
                .Cascade.None();

            Map(x => x.MaxDuzinaVozila, "MAX_DUZINA_VOZILA");
            Map(x => x.Natkrivenost, "NATKRIVENOST");
            Map(x => x.KameraSenzorId, "KAMERA_SENZOR_ID");
        }
    }

    public class MestoInvalidMapiranja : ClassMap<MestoInvalid>
    {
        public MestoInvalidMapiranja()
        {
            Table("MESTO_INVALID");

            Id(x => x.MestoId, "MESTO_ID").GeneratedBy.Foreign("Mesto");

            HasOne(x => x.Mesto)
                .Constrained()
                .Cascade.None();

            Map(x => x.NivoPristupacnosti, "NIVO_PRISTUPACNOSTI");
        }
    }

    public class PunjacMestaMapiranja : ClassMap<PunjacMesta>
    {
        public PunjacMestaMapiranja()
        {
            Table("PUNJAC_MESTA");

            Id(x => x.MestoId, "MESTO_ID").GeneratedBy.Foreign("Mesto");

            HasOne(x => x.Mesto)
                .Constrained()
                .Cascade.None();

            Map(x => x.SnagaKw, "SNAGA_KW");
            Map(x => x.TipKonektora, "TIP_KONEKTORA");
            Map(x => x.BrojPrikljucaka, "BROJ_PRIKLJUCAKA");
            Map(x => x.RezimiPunjenja, "REZIMI_PUNJENJA");
        }
    }
}

