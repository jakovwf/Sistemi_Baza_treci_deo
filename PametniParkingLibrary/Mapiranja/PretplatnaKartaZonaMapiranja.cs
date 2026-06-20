using FluentNHibernate.Mapping;
using PametniParking.Entiteti;

namespace PametniParking.Mapiranja
{
    public class PretplatnaKartaZonaMapiranja : ClassMap<PretplatnaKartaZona>
    {
        public PretplatnaKartaZonaMapiranja()
        {
            Table("PRETPLATNA_KARTA_ZONA");

            CompositeId()
                .KeyReference(x => x.Karta, "KARTA_ID")
                .KeyReference(x => x.Zona, "ZONA_ID");
        }
    }
}

