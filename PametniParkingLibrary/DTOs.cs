using System;
using System.Collections.Generic;

namespace PametniParking
{
    // ---- ZONA ----
    public class ZonaPregled
    {
        public int ZonaId { get; set; }
        public string Naziv { get; set; }
        public string TipZone { get; set; }
        public decimal? OsnovnaTarifa { get; set; }
        public int? MaxVremeMin { get; set; }
        public string PravilaNaplate { get; set; }

        public ZonaPregled() { }
        public ZonaPregled(int id, string naziv, string tip, decimal? tarifa, int? maxVreme, string pravila)
        {
            ZonaId = id; Naziv = naziv; TipZone = tip;
            OsnovnaTarifa = tarifa; MaxVremeMin = maxVreme; PravilaNaplate = pravila;
        }
        public override string ToString() => $"{ZonaId} - {Naziv} ({TipZone})";
    }

    public class ZonaBasic : ZonaPregled
    {
        public string GeografskoPodrocje { get; set; }
        public ZonaBasic() { }
    }

    // ---- PARKING MESTO ----
    public class ParkingMestoPregled
    {
        public int MestoId { get; set; }
        public int ZonaId { get; set; }
        public string NazivZone { get; set; }
        public string Oznaka { get; set; }
        public string Status { get; set; }
        public string TipMesta { get; set; }

        public ParkingMestoPregled() { }
        public ParkingMestoPregled(int id, int zonaId, string nazivZone, string oznaka, string status, string tip)
        {
            MestoId = id; ZonaId = zonaId; NazivZone = nazivZone;
            Oznaka = oznaka; Status = status; TipMesta = tip;
        }

        public override string ToString() => $"{MestoId} - {Oznaka} - {NazivZone}";
    }

    public class ParkingMestoBasic : ParkingMestoPregled
    {
        public string GeografskaLok { get; set; }
        public ZonaBasic Zona { get; set; }
        public ParkingMestoBasic() { }
    }

    // ---- KORISNIK ----
    public class KorisnikPregled
    {
        public int KorisnikId { get; set; }
        public string Email { get; set; }
        public string Telefon1 { get; set; }
        public string StatusNaloga { get; set; }
        public string TipKorisnika { get; set; }
        public string PunoIme { get; set; }

        public KorisnikPregled() { }
        public override string ToString() => $"{KorisnikId} - {PunoIme}";
    }

    public class KorisnikFizickoBasic : KorisnikPregled
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Jmbg { get; set; }
        public string Adresa { get; set; }
        public string Telefon2 { get; set; }
        public KorisnikFizickoBasic() { TipKorisnika = "FIZICKO"; }
        public override string ToString() => $"{Ime} {Prezime}";
    }

    public class KorisnikPravnoBasic : KorisnikPregled
    {
        public string Naziv { get; set; }
        public string Pib { get; set; }
        public string MaticniBroj { get; set; }
        public string KontaktOsoba { get; set; }
        public string Sediste { get; set; }
        public string Adresa { get; set; }
        public KorisnikPravnoBasic() { TipKorisnika = "PRAVNO"; }
        public override string ToString() => Naziv;
    }

    // ---- VOZILO ----
    public class VoziloPregled
    {
        public int VoziloId { get; set; }
        public int KorisnikId { get; set; }
        public string RegistarskaOznaka { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public string TipVozila { get; set; }
        public string Pogon { get; set; }

        public VoziloPregled() { }
        public override string ToString() => $"{RegistarskaOznaka} - {Marka} {Model}";
    }

    public class VoziloBasic : VoziloPregled
    {
        public string DrzavaRegist { get; set; }
        public decimal? DuzinaM { get; set; }
        public decimal? SirinaM { get; set; }
        public KorisnikPregled Korisnik { get; set; }
        public VoziloBasic() { }
    }

    // ---- PARKIRANJE ----
    public class ParkiranjePregled
    {
        public int ParkiranjeId { get; set; }
        public string RegistarskaOznaka { get; set; }
        public string Oznaka { get; set; }
        public string NazivZone { get; set; }
        public DateTime VremePocetka { get; set; }
        public DateTime? VremeZavrsetka { get; set; }
        public decimal? ObracunatiIznos { get; set; }
        public bool ImaKartu { get; set; }

        public ParkiranjePregled() { }
    }

    public class ParkiranjeBasic
    {
        public int ParkiranjeId { get; set; }
        public VoziloBasic Vozilo { get; set; }
        public ParkingMestoBasic Mesto { get; set; }
        public ZonaBasic Zona { get; set; }
        public DateTime VremePocetka { get; set; }
        public DateTime? VremeZavrsetka { get; set; }
        public decimal? ObracunatiIznos { get; set; }
        public PretplatnaKartaBasic Karta { get; set; }
        public ParkiranjeBasic() { }
    }

    // ---- PRETPLATNA KARTA ----
    public class PretplatnaKartaPregled
    {
        public int KartaId { get; set; }
        public int KorisnikId { get; set; }
        public string TipPretplate { get; set; }
        public DateTime DatumPocetka { get; set; }
        public DateTime DatumKraja { get; set; }
        public decimal Cena { get; set; }
        public int MaxVozila { get; set; }
        public string Status { get; set; }

        public PretplatnaKartaPregled() { }
        public override string ToString() => $"{KartaId} - {TipPretplate} ({Status})";
    }

    public class PretplatnaKartaBasic : PretplatnaKartaPregled
    {
        public KorisnikPregled Korisnik { get; set; }
        public List<ZonaBasic> Zone { get; set; }
        public PretplatnaKartaBasic() { Zone = new List<ZonaBasic>(); }
    }

    // ---- SENZOR ----
    public class SenzorPregled
    {
        public int SenzorId { get; set; }
        public int MestoId { get; set; }
        public string OznakaMesta { get; set; }
        public string Proizvodjac { get; set; }
        public string Model { get; set; }
        public string SerijskiBroj { get; set; }
        public DateTime DatumInstalacije { get; set; }
        public string Status { get; set; }
        public string TipSenzora { get; set; }

        public SenzorPregled() { }
        public override string ToString() => $"{SenzorId} - {TipSenzora} - {OznakaMesta}";
    }

    public class KarakteristikeMestaPregled
    {
        public int MestoId { get; set; }
        public string OznakaMesta { get; set; }
        public decimal? MaxDuzinaVozila { get; set; }
        public string Natkrivenost { get; set; }
        public string KameraSenzorId { get; set; }
        public string NivoPristupacnosti { get; set; }
        public decimal? SnagaKw { get; set; }
        public string TipKonektora { get; set; }
        public int? BrojPrikljucaka { get; set; }
        public string RezimiPunjenja { get; set; }

        public KarakteristikeMestaPregled() { }
    }

    // ---- TARIFNI INTERVAL ----
    public class TarifniIntervalPregled
    {
        public int IntervalId { get; set; }
        public int ZonaId { get; set; }
        public string NazivZone { get; set; }
        public string TipDana { get; set; }
        public string NazivIntervala { get; set; }
        public string VremeOd { get; set; }
        public string VremeDo { get; set; }
        public decimal CenaPosatu { get; set; }

        public TarifniIntervalPregled() { }
    }

    // ---- DINAMICKA TARIFA ----
    public class DinamickaTarifaPregled
    {
        public int TarifaId { get; set; }
        public int ZonaId { get; set; }
        public string NazivZone { get; set; }
        public DateTime VaziOd { get; set; }
        public DateTime? VaziDo { get; set; }
        public decimal CenaPosatu { get; set; }
        public decimal FaktorPopunjenosti { get; set; }
        public int? TrajanjeMin { get; set; }
        public string PosebanDogadjaj { get; set; }

        public DinamickaTarifaPregled() { }
    }

    public class PromenaDinTarifePregled
    {
        public int PromenaId { get; set; }
        public int TarifaId { get; set; }
        public string NazivZone { get; set; }
        public DateTime PocetakVazenja { get; set; }
        public DateTime? KrajVazenja { get; set; }
        public string RazlogPromene { get; set; }
        public string Inicirao { get; set; }

        public PromenaDinTarifePregled() { }
    }
}
