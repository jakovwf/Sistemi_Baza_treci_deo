using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class ZonaMapiranja : ClassMap<Zona>
    {
        public ZonaMapiranja()
        {
            Table("ZONA");
            Id(x => x.ZonaId, "ZONA_ID").GeneratedBy.TriggerIdentity();
            Map(x => x.Naziv, "NAZIV");
            Map(x => x.GeografskoPodrocje, "GEOGRAFSKO_PODRUCJE");
            Map(x => x.TipZone, "TIP_ZONE");
            Map(x => x.OsnovnaTarifa, "OSNOVNA_TARIFA");
            Map(x => x.MaxVremeMin, "MAX_VREME_MIN");
            Map(x => x.PravilaNaplate, "PRAVILA_NAPLATE");
            HasMany(x => x.ParkingMesta).KeyColumn("ZONA_ID").LazyLoad().Inverse();
            HasManyToMany(x => x.PretplatneKarte)
                .Table("PRETPLATNA_KARTA_ZONA")
                .ParentKeyColumn("ZONA_ID")
                .ChildKeyColumn("KARTA_ID")
                .Inverse();
        }
    }

    public class ZonaFiksnaMapiranja : SubclassMap<ZonaFiksna>
    {
        public ZonaFiksnaMapiranja()
        {
            Table("ZONA_FIKSNA_TARIFA");
            KeyColumn("ZONA_ID");
            HasMany(x => x.TarifniIntervali).KeyColumn("ZONA_ID").LazyLoad().Inverse();
        }
    }

    public class ZonaKomercijalnaMapiranja : SubclassMap<ZonaKomercijalna>
    {
        public ZonaKomercijalnaMapiranja()
        {
            Table("ZONA_KOMERCIJALNA_GARAZNA");
            KeyColumn("ZONA_ID");
            HasMany(x => x.DinamickeTarife).KeyColumn("ZONA_ID").LazyLoad().Inverse();
        }
    }

    public class ZonaRezidencijalnaMapiranja : SubclassMap<ZonaRezidencijalna>
    {
        public ZonaRezidencijalnaMapiranja()
        {
            Table("ZONA_REZIDENCIJALNA");
            KeyColumn("ZONA_ID");
        }
    }

    public class ZonaSpecijalnaMapiranja : SubclassMap<ZonaSpecijalna>
    {
        public ZonaSpecijalnaMapiranja()
        {
            Table("ZONA_SPECIJALNA");
            KeyColumn("ZONA_ID");
        }
    }
}

