namespace PametniParking.Entiteti
{
    public class TarifniInterval
    {
        public virtual int IntervalId { get; set; }
        public virtual ZonaFiksna Zona { get; set; }
        public virtual string TipDana { get; set; }
        public virtual string NazivIntervala { get; set; }
        public virtual string VremeOd { get; set; }
        public virtual string VremeDo { get; set; }
        public virtual decimal CenaPosatu { get; set; }
    }
}
