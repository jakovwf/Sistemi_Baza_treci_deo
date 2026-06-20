using System;
using System.Collections.Generic;

namespace PametniParking.Entiteti
{
    public class DinamickaTarifa
    {
        public virtual int TarifaId { get; set; }
        public virtual ZonaKomercijalna Zona { get; set; }
        public virtual DateTime VaziOd { get; set; }
        public virtual DateTime? VaziDo { get; set; }
        public virtual decimal CenaPosatu { get; set; }
        public virtual decimal FaktorPopunjenosti { get; set; }
        public virtual int? TrajanjeMin { get; set; }
        public virtual string PosebanDogadjaj { get; set; }
        public virtual IList<PromenaDinTarife> Promene { get; set; }

        public DinamickaTarifa() { Promene = new List<PromenaDinTarife>(); }
    }

    public class PromenaDinTarife
    {
        public virtual int PromenaId { get; set; }
        public virtual DinamickaTarifa Tarifa { get; set; }
        public virtual DateTime PocetakVazenja { get; set; }
        public virtual DateTime? KrajVazenja { get; set; }
        public virtual string RazlogPromene { get; set; }
        public virtual string Inicirao { get; set; }
    }
}
