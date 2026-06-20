namespace PametniParking.Entiteti
{
    public class PretplatnaKartaZona
    {
        public virtual PretplatnaKarta Karta { get; set; }
        public virtual Zona Zona { get; set; }

        public virtual int KartaId => Karta?.KartaId ?? 0;
        public virtual int ZonaId => Zona?.ZonaId ?? 0;

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj))
                return true;

            if (obj is not PretplatnaKartaZona druga)
                return false;

            return KartaId == druga.KartaId && ZonaId == druga.ZonaId;
        }

        public override int GetHashCode()
        {
            return (KartaId * 397) ^ ZonaId;
        }
    }
}
