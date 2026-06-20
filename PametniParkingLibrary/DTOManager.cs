using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;
using PametniParking.Entiteti;

namespace PametniParking
{
    public class DTOManager
    {
        public static List<ZonaPregled> VratiSveZone()
        {
            var lista = new List<ZonaPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var zone = from z in s.Query<Zona>() select z;
                foreach (var z in zone)
                    lista.Add(new ZonaPregled(z.ZonaId, z.Naziv, z.TipZone, z.OsnovnaTarifa, z.MaxVremeMin, z.PravilaNaplate));
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static ZonaBasic VratiZonu(int id)
        {
            var dto = new ZonaBasic();
            try
            {
                ISession s = DataLayer.GetSession();
                Zona z = s.Load<Zona>(id);
                dto.ZonaId = z.ZonaId;
                dto.Naziv = z.Naziv;
                dto.TipZone = z.TipZone;
                dto.GeografskoPodrocje = z.GeografskoPodrocje;
                dto.OsnovnaTarifa = z.OsnovnaTarifa;
                dto.MaxVremeMin = z.MaxVremeMin;
                dto.PravilaNaplate = z.PravilaNaplate;
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void DodajZonu(ZonaBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var z = KreirajZonuPoTipu(dto.TipZone);
                z.Naziv = dto.Naziv;
                z.TipZone = dto.TipZone;
                z.GeografskoPodrocje = dto.GeografskoPodrocje;
                z.OsnovnaTarifa = dto.OsnovnaTarifa;
                z.MaxVremeMin = dto.MaxVremeMin;
                z.PravilaNaplate = dto.PravilaNaplate;
                s.Save(z);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        private static Zona KreirajZonuPoTipu(string tipZone)
        {
            return tipZone switch
            {
                "CRVENA" or "ZUTA" or "ZELENA" => new ZonaFiksna(),
                "KOMERCIJALNA" or "GARAZNA" => new ZonaKomercijalna(),
                "REZIDENCIJALNA" => new ZonaRezidencijalna(),
                "SPECIJALNA" => new ZonaSpecijalna(),
                _ => new Zona()
            };
        }

        public static void IzmeniZonu(ZonaBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Zona z = s.Load<Zona>(dto.ZonaId);
                z.Naziv = dto.Naziv;
                z.TipZone = dto.TipZone;
                z.GeografskoPodrocje = dto.GeografskoPodrocje;
                z.OsnovnaTarifa = dto.OsnovnaTarifa;
                z.MaxVremeMin = dto.MaxVremeMin;
                z.PravilaNaplate = dto.PravilaNaplate;
                s.SaveOrUpdate(z);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiZonu(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Zona z = s.Load<Zona>(id);
                s.Delete(z);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        // ============================================================
        // PARKING MESTO
        // ============================================================
        public static List<ParkingMestoPregled> VratiMestaZone(int zonaId)
        {
            var lista = new List<ParkingMestoPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var mesta = from m in s.Query<ParkingMesto>()
                            where m.Zona.ZonaId == zonaId
                            select m;
                foreach (var m in mesta)
                    lista.Add(new ParkingMestoPregled(m.MestoId, m.Zona.ZonaId, m.Zona.Naziv, m.Oznaka, m.Status, m.TipMesta));
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static List<ParkingMestoPregled> VratiSvaMesta()
        {
            var lista = new List<ParkingMestoPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var mesta = from m in s.Query<ParkingMesto>() select m;
                foreach (var m in mesta)
                    lista.Add(new ParkingMestoPregled(m.MestoId, m.Zona.ZonaId, m.Zona.Naziv, m.Oznaka, m.Status, m.TipMesta));
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static ParkingMestoBasic VratiParkingMesto(int mestoId)
        {
            var dto = new ParkingMestoBasic();
            try
            {
                ISession s = DataLayer.GetSession();
                ParkingMesto m = s.Load<ParkingMesto>(mestoId);
                dto.MestoId = m.MestoId;
                dto.ZonaId = m.Zona.ZonaId;
                dto.NazivZone = m.Zona.Naziv;
                dto.Zona = new ZonaBasic
                {
                    ZonaId = m.Zona.ZonaId,
                    Naziv = m.Zona.Naziv,
                    TipZone = m.Zona.TipZone
                };
                dto.Oznaka = m.Oznaka;
                dto.GeografskaLok = m.GeografskaLok;
                dto.Status = m.Status;
                dto.TipMesta = m.TipMesta;
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void DodajParkingMesto(ParkingMestoBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Zona zona = s.Load<Zona>(dto.ZonaId);
                var m = new ParkingMesto
                {
                    Zona = zona,
                    Oznaka = dto.Oznaka,
                    GeografskaLok = dto.GeografskaLok,
                    Status = dto.Status ?? "SLOBODNO",
                    TipMesta = dto.TipMesta
                };
                s.Save(m);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniParkingMesto(ParkingMestoBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                ParkingMesto m = s.Load<ParkingMesto>(dto.MestoId);
                m.Zona = s.Load<Zona>(dto.ZonaId);
                m.Oznaka = dto.Oznaka;
                m.GeografskaLok = dto.GeografskaLok;
                m.Status = dto.Status;
                m.TipMesta = dto.TipMesta;
                s.SaveOrUpdate(m);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniStatusMesta(int mestoId, string noviStatus)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                ParkingMesto m = s.Load<ParkingMesto>(mestoId);
                m.Status = noviStatus;
                s.SaveOrUpdate(m);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiParkingMesto(int mestoId)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var dogadjaji = s.Query<DogadjajSenzora>()
                    .Where(d => d.Senzor.Mesto.MestoId == mestoId || (d.PotvrdaSenzor != null && d.PotvrdaSenzor.Mesto.MestoId == mestoId))
                    .ToList();
                foreach (var d in dogadjaji)
                    s.Delete(d);

                var senzori = s.Query<Senzor>().Where(se => se.Mesto.MestoId == mestoId).ToList();
                foreach (var senzor in senzori)
                    s.Delete(senzor);

                var parkiranja = s.Query<Parkiranje>().Where(p => p.Mesto.MestoId == mestoId).ToList();
                foreach (var p in parkiranja)
                    s.Delete(p);

                var punjac = s.Get<PunjacMesta>(mestoId);
                var invalid = s.Get<MestoInvalid>(mestoId);
                var fiz = s.Get<FiziKarakMesta>(mestoId);
                if (punjac != null)
                    s.Delete(punjac);
                if (invalid != null)
                    s.Delete(invalid);
                if (fiz != null)
                    s.Delete(fiz);

                ParkingMesto m = s.Load<ParkingMesto>(mestoId);
                s.Delete(m);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        // ============================================================
        // KORISNIK
        // ============================================================
        public static List<KorisnikPregled> VratiSveKorisnike()
        {
            var lista = new List<KorisnikPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var korisnici = from k in s.Query<Korisnik>() select k;
                foreach (var k in korisnici)
                {
                    var dto = new KorisnikPregled
                    {
                        KorisnikId = k.KorisnikId,
                        Email = k.Email,
                        Telefon1 = k.Telefon1,
                        StatusNaloga = k.StatusNaloga,
                        TipKorisnika = k.TipKorisnika
                    };
                    if (k is KorisnikFizicko f)
                        dto.PunoIme = $"{f.Ime} {f.Prezime}";
                    else if (k is KorisnikPravno p)
                        dto.PunoIme = p.Naziv;
                    lista.Add(dto);
                }
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static KorisnikFizickoBasic VratiKorisnikaFizicko(int id)
        {
            var dto = new KorisnikFizickoBasic();
            try
            {
                ISession s = DataLayer.GetSession();
                KorisnikFizicko k = s.Load<KorisnikFizicko>(id);
                dto.KorisnikId = k.KorisnikId;
                dto.Email = k.Email;
                dto.Telefon1 = k.Telefon1;
                dto.Telefon2 = k.Telefon2;
                dto.Adresa = k.Adresa;
                dto.StatusNaloga = k.StatusNaloga;
                dto.Ime = k.Ime;
                dto.Prezime = k.Prezime;
                dto.Jmbg = k.Jmbg;
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static KorisnikPravnoBasic VratiKorisnikaPravno(int id)
        {
            var dto = new KorisnikPravnoBasic();
            try
            {
                ISession s = DataLayer.GetSession();
                KorisnikPravno k = s.Load<KorisnikPravno>(id);
                dto.KorisnikId = k.KorisnikId;
                dto.Email = k.Email;
                dto.Telefon1 = k.Telefon1;
                dto.Adresa = k.Adresa;
                dto.StatusNaloga = k.StatusNaloga;
                dto.Naziv = k.Naziv;
                dto.Pib = k.Pib;
                dto.MaticniBroj = k.MaticniBroj;
                dto.KontaktOsoba = k.KontaktOsoba;
                dto.Sediste = k.Sediste;
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void DodajKorisnikaFizicko(KorisnikFizickoBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var k = new KorisnikFizicko
                {
                    Email = dto.Email,
                    Telefon1 = dto.Telefon1,
                    Telefon2 = dto.Telefon2,
                    Adresa = dto.Adresa,
                    StatusNaloga = dto.StatusNaloga ?? "AKTIVAN",
                    TipKorisnika = "FIZICKO",
                    Ime = dto.Ime,
                    Prezime = dto.Prezime,
                    Jmbg = dto.Jmbg
                };
                s.Save(k);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniKorisnikaFizicko(KorisnikFizickoBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                KorisnikFizicko k = s.Load<KorisnikFizicko>(dto.KorisnikId);
                k.Email = dto.Email;
                k.Telefon1 = dto.Telefon1;
                k.Telefon2 = dto.Telefon2;
                k.Adresa = dto.Adresa;
                k.StatusNaloga = dto.StatusNaloga;
                k.Ime = dto.Ime;
                k.Prezime = dto.Prezime;
                k.Jmbg = dto.Jmbg;
                s.SaveOrUpdate(k);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void DodajKorisnikaPravno(KorisnikPravnoBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var k = new KorisnikPravno
                {
                    Email = dto.Email,
                    Telefon1 = dto.Telefon1,
                    Adresa = dto.Adresa,
                    StatusNaloga = dto.StatusNaloga ?? "AKTIVAN",
                    TipKorisnika = "PRAVNO",
                    Naziv = dto.Naziv,
                    Pib = dto.Pib,
                    MaticniBroj = dto.MaticniBroj,
                    KontaktOsoba = dto.KontaktOsoba,
                    Sediste = dto.Sediste
                };
                s.Save(k);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniKorisnikaPravno(KorisnikPravnoBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                KorisnikPravno k = s.Load<KorisnikPravno>(dto.KorisnikId);
                k.Email = dto.Email;
                k.Telefon1 = dto.Telefon1;
                k.Adresa = dto.Adresa;
                k.StatusNaloga = dto.StatusNaloga;
                k.Naziv = dto.Naziv;
                k.Pib = dto.Pib;
                k.MaticniBroj = dto.MaticniBroj;
                k.KontaktOsoba = dto.KontaktOsoba;
                k.Sediste = dto.Sediste;
                s.SaveOrUpdate(k);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiKorisnika(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var karteIds = s.Query<PretplatnaKarta>()
                    .Where(karta => karta.Korisnik.KorisnikId == id)
                    .Select(karta => karta.KartaId)
                    .ToList();
                var vozilaIds = s.Query<Vozilo>()
                    .Where(v => v.Korisnik.KorisnikId == id)
                    .Select(v => v.VoziloId)
                    .ToList();

                var parkiranja = s.Query<Parkiranje>()
                    .Where(p => vozilaIds.Contains(p.Vozilo.VoziloId) || (p.Karta != null && karteIds.Contains(p.Karta.KartaId)))
                    .ToList();
                foreach (var p in parkiranja)
                    s.Delete(p);

                foreach (var kartaId in karteIds)
                    s.Delete(s.Load<PretplatnaKarta>(kartaId));

                foreach (var voziloId in vozilaIds)
                    s.Delete(s.Load<Vozilo>(voziloId));

                Korisnik k = s.Load<Korisnik>(id);
                s.Delete(k);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        // ============================================================
        // VOZILO
        // ============================================================
        public static List<VoziloPregled> VratiVozilaKorisnika(int korisnikId)
        {
            var lista = new List<VoziloPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var vozila = from v in s.Query<Vozilo>()
                             where v.Korisnik.KorisnikId == korisnikId
                             select v;
                foreach (var v in vozila)
                    lista.Add(new VoziloPregled
                    {
                        VoziloId = v.VoziloId,
                        KorisnikId = v.Korisnik.KorisnikId,
                        RegistarskaOznaka = v.RegistarskaOznaka,
                        Marka = v.Marka,
                        Model = v.Model,
                        TipVozila = v.TipVozila,
                        Pogon = v.Pogon
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static List<VoziloPregled> VratiSvaVozila()
        {
            var lista = new List<VoziloPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var vozila = from v in s.Query<Vozilo>() select v;
                foreach (var v in vozila)
                    lista.Add(new VoziloPregled
                    {
                        VoziloId = v.VoziloId,
                        KorisnikId = v.Korisnik.KorisnikId,
                        RegistarskaOznaka = v.RegistarskaOznaka,
                        Marka = v.Marka,
                        Model = v.Model,
                        TipVozila = v.TipVozila,
                        Pogon = v.Pogon
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static VoziloBasic VratiVozilo(int voziloId)
        {
            var dto = new VoziloBasic();
            try
            {
                ISession s = DataLayer.GetSession();
                Vozilo v = s.Load<Vozilo>(voziloId);
                dto.VoziloId = v.VoziloId;
                dto.KorisnikId = v.Korisnik.KorisnikId;
                dto.Korisnik = new KorisnikPregled
                {
                    KorisnikId = v.Korisnik.KorisnikId,
                    Email = v.Korisnik.Email,
                    TipKorisnika = v.Korisnik.TipKorisnika,
                    PunoIme = v.Korisnik is KorisnikFizicko f ? $"{f.Ime} {f.Prezime}" :
                              v.Korisnik is KorisnikPravno p ? p.Naziv : v.Korisnik.Email
                };
                dto.RegistarskaOznaka = v.RegistarskaOznaka;
                dto.DrzavaRegist = v.DrzavaRegist;
                dto.Marka = v.Marka;
                dto.Model = v.Model;
                dto.TipVozila = v.TipVozila;
                dto.DuzinaM = v.DuzinaM;
                dto.SirinaM = v.SirinaM;
                dto.Pogon = v.Pogon;
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void DodajVozilo(VoziloBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Korisnik k = s.Load<Korisnik>(dto.Korisnik.KorisnikId);
                var v = new Vozilo
                {
                    Korisnik = k,
                    RegistarskaOznaka = dto.RegistarskaOznaka,
                    DrzavaRegist = dto.DrzavaRegist ?? "SRB",
                    Marka = dto.Marka,
                    Model = dto.Model,
                    TipVozila = dto.TipVozila,
                    DuzinaM = dto.DuzinaM,
                    SirinaM = dto.SirinaM,
                    Pogon = dto.Pogon
                };
                s.Save(v);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniVozilo(VoziloBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Vozilo v = s.Load<Vozilo>(dto.VoziloId);
                if (dto.Korisnik != null)
                    v.Korisnik = s.Load<Korisnik>(dto.Korisnik.KorisnikId);
                v.RegistarskaOznaka = dto.RegistarskaOznaka;
                v.DrzavaRegist = dto.DrzavaRegist ?? "SRB";
                v.Marka = dto.Marka;
                v.Model = dto.Model;
                v.TipVozila = dto.TipVozila;
                v.DuzinaM = dto.DuzinaM;
                v.SirinaM = dto.SirinaM;
                v.Pogon = dto.Pogon;
                s.SaveOrUpdate(v);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiVozilo(int voziloId)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Vozilo v = s.Load<Vozilo>(voziloId);
                s.Delete(v);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        // ============================================================
        // PARKIRANJE
        // ============================================================
        public static List<ParkiranjePregled> VratiAktivnaParkiranja()
        {
            var lista = new List<ParkiranjePregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var parkiranja = from p in s.Query<Parkiranje>()
                                 where p.VremeZavrsetka == null
                                 select p;
                foreach (var p in parkiranja)
                    lista.Add(new ParkiranjePregled
                    {
                        ParkiranjeId = p.ParkiranjeId,
                        RegistarskaOznaka = p.Vozilo.RegistarskaOznaka,
                        Oznaka = p.Mesto.Oznaka,
                        NazivZone = p.Zona.Naziv,
                        VremePocetka = p.VremePocetka,
                        VremeZavrsetka = p.VremeZavrsetka,
                        ObracunatiIznos = p.ObracunatiIznos,
                        ImaKartu = p.Karta != null
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static List<ParkiranjePregled> VratiSvaParkiranja()
        {
            var lista = new List<ParkiranjePregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var parkiranja = from p in s.Query<Parkiranje>() select p;
                foreach (var p in parkiranja)
                    lista.Add(new ParkiranjePregled
                    {
                        ParkiranjeId = p.ParkiranjeId,
                        RegistarskaOznaka = p.Vozilo.RegistarskaOznaka,
                        Oznaka = p.Mesto.Oznaka,
                        NazivZone = p.Zona.Naziv,
                        VremePocetka = p.VremePocetka,
                        VremeZavrsetka = p.VremeZavrsetka,
                        ObracunatiIznos = p.ObracunatiIznos,
                        ImaKartu = p.Karta != null
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static ParkiranjeBasic VratiParkiranje(int parkiranjeId)
        {
            var dto = new ParkiranjeBasic();
            try
            {
                ISession s = DataLayer.GetSession();
                Parkiranje p = s.Load<Parkiranje>(parkiranjeId);
                dto.ParkiranjeId = p.ParkiranjeId;
                dto.Vozilo = new VoziloBasic
                {
                    VoziloId = p.Vozilo.VoziloId,
                    KorisnikId = p.Vozilo.Korisnik.KorisnikId,
                    RegistarskaOznaka = p.Vozilo.RegistarskaOznaka,
                    Marka = p.Vozilo.Marka,
                    Model = p.Vozilo.Model
                };
                dto.Mesto = new ParkingMestoBasic
                {
                    MestoId = p.Mesto.MestoId,
                    ZonaId = p.Mesto.Zona.ZonaId,
                    Oznaka = p.Mesto.Oznaka,
                    NazivZone = p.Mesto.Zona.Naziv
                };
                dto.Zona = new ZonaBasic
                {
                    ZonaId = p.Zona.ZonaId,
                    Naziv = p.Zona.Naziv,
                    TipZone = p.Zona.TipZone
                };
                dto.VremePocetka = p.VremePocetka;
                dto.VremeZavrsetka = p.VremeZavrsetka;
                dto.ObracunatiIznos = p.ObracunatiIznos;
                if (p.Karta != null)
                {
                    dto.Karta = new PretplatnaKartaBasic
                    {
                        KartaId = p.Karta.KartaId,
                        KorisnikId = p.Karta.Korisnik.KorisnikId,
                        TipPretplate = p.Karta.TipPretplate,
                        Status = p.Karta.Status
                    };
                }
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void ZavrsiParkiranje(int parkiranjeId, decimal iznos)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Parkiranje p = s.Load<Parkiranje>(parkiranjeId);
                p.VremeZavrsetka = DateTime.Now;
                p.ObracunatiIznos = iznos;
                s.SaveOrUpdate(p);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiParkiranje(int parkiranjeId)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Parkiranje p = s.Load<Parkiranje>(parkiranjeId);
                s.Delete(p);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void DodajParkiranje(ParkiranjeBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var p = new Parkiranje
                {
                    Vozilo = s.Load<Vozilo>(dto.Vozilo.VoziloId),
                    Mesto = s.Load<ParkingMesto>(dto.Mesto.MestoId),
                    Zona = s.Load<Zona>(dto.Zona.ZonaId),
                    VremePocetka = dto.VremePocetka,
                    VremeZavrsetka = dto.VremeZavrsetka,
                    ObracunatiIznos = dto.ObracunatiIznos,
                    Karta = dto.Karta != null ? s.Load<PretplatnaKarta>(dto.Karta.KartaId) : null
                };
                s.Save(p);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniParkiranje(ParkiranjeBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Parkiranje p = s.Load<Parkiranje>(dto.ParkiranjeId);
                p.Vozilo = s.Load<Vozilo>(dto.Vozilo.VoziloId);
                p.Mesto = s.Load<ParkingMesto>(dto.Mesto.MestoId);
                p.Zona = s.Load<Zona>(dto.Zona.ZonaId);
                p.VremePocetka = dto.VremePocetka;
                p.VremeZavrsetka = dto.VremeZavrsetka;
                p.ObracunatiIznos = dto.ObracunatiIznos;
                p.Karta = dto.Karta != null ? s.Load<PretplatnaKarta>(dto.Karta.KartaId) : null;
                s.SaveOrUpdate(p);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void RegistrujParkiranje(int voziloId, int mestoId, int zonaId, int? kartaId = null)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var p = new Parkiranje
                {
                    Vozilo = s.Load<Vozilo>(voziloId),
                    Mesto = s.Load<ParkingMesto>(mestoId),
                    Zona = s.Load<Zona>(zonaId),
                    VremePocetka = DateTime.Now,
                    Karta = kartaId.HasValue ? s.Load<PretplatnaKarta>(kartaId.Value) : null
                };
                s.Save(p);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        // ============================================================
        // PRETPLATNA KARTA
        // ============================================================
        public static List<PretplatnaKartaPregled> VratiKarteKorisnika(int korisnikId)
        {
            var lista = new List<PretplatnaKartaPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var karte = from k in s.Query<PretplatnaKarta>()
                            where k.Korisnik.KorisnikId == korisnikId
                            select k;
                foreach (var k in karte)
                    lista.Add(new PretplatnaKartaPregled
                    {
                        KartaId = k.KartaId,
                        KorisnikId = k.Korisnik.KorisnikId,
                        TipPretplate = k.TipPretplate,
                        DatumPocetka = k.DatumPocetka,
                        DatumKraja = k.DatumKraja,
                        Cena = k.Cena,
                        MaxVozila = k.MaxVozila,
                        Status = k.Status
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static List<PretplatnaKartaPregled> VratiSvePretplatneKarte()
        {
            var lista = new List<PretplatnaKartaPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var karte = from k in s.Query<PretplatnaKarta>() select k;
                foreach (var k in karte)
                    lista.Add(new PretplatnaKartaPregled
                    {
                        KartaId = k.KartaId,
                        KorisnikId = k.Korisnik.KorisnikId,
                        TipPretplate = k.TipPretplate,
                        DatumPocetka = k.DatumPocetka,
                        DatumKraja = k.DatumKraja,
                        Cena = k.Cena,
                        MaxVozila = k.MaxVozila,
                        Status = k.Status
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static PretplatnaKartaBasic VratiPretplatnuKartu(int kartaId)
        {
            var dto = new PretplatnaKartaBasic();
            try
            {
                ISession s = DataLayer.GetSession();
                PretplatnaKarta k = s.Load<PretplatnaKarta>(kartaId);
                dto.KartaId = k.KartaId;
                dto.KorisnikId = k.Korisnik.KorisnikId;
                dto.Korisnik = new KorisnikPregled
                {
                    KorisnikId = k.Korisnik.KorisnikId,
                    Email = k.Korisnik.Email,
                    TipKorisnika = k.Korisnik.TipKorisnika,
                    PunoIme = k.Korisnik is KorisnikFizicko f ? $"{f.Ime} {f.Prezime}" :
                              k.Korisnik is KorisnikPravno p ? p.Naziv : k.Korisnik.Email
                };
                dto.TipPretplate = k.TipPretplate;
                dto.DatumPocetka = k.DatumPocetka;
                dto.DatumKraja = k.DatumKraja;
                dto.Cena = k.Cena;
                dto.MaxVozila = k.MaxVozila;
                dto.Status = k.Status;
                dto.Zone = k.Zone.Select(z => new ZonaBasic
                {
                    ZonaId = z.ZonaId,
                    Naziv = z.Naziv,
                    TipZone = z.TipZone
                }).ToList();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void DodajPretplatnuKartu(PretplatnaKartaBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Korisnik kor = s.Load<Korisnik>(dto.KorisnikId);
                var k = new PretplatnaKarta
                {
                    Korisnik = kor,
                    TipPretplate = dto.TipPretplate,
                    DatumPocetka = dto.DatumPocetka,
                    DatumKraja = dto.DatumKraja,
                    Cena = dto.Cena,
                    MaxVozila = dto.MaxVozila,
                    Status = "AKTIVNA"
                };
                foreach (var z in dto.Zone)
                    k.Zone.Add(s.Load<Zona>(z.ZonaId));
                s.Save(k);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniPretplatnuKartu(PretplatnaKartaBasic dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                PretplatnaKarta k = s.Load<PretplatnaKarta>(dto.KartaId);
                k.Korisnik = s.Load<Korisnik>(dto.Korisnik.KorisnikId);
                k.TipPretplate = dto.TipPretplate;
                k.DatumPocetka = dto.DatumPocetka;
                k.DatumKraja = dto.DatumKraja;
                k.Cena = dto.Cena;
                k.MaxVozila = dto.MaxVozila;
                k.Status = dto.Status;
                k.Zone.Clear();
                foreach (var z in dto.Zone)
                    k.Zone.Add(s.Load<Zona>(z.ZonaId));
                s.SaveOrUpdate(k);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiPretplatnuKartu(int kartaId)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var parkiranja = s.Query<Parkiranje>()
                    .Where(p => p.Karta != null && p.Karta.KartaId == kartaId)
                    .ToList();
                foreach (var p in parkiranja)
                    p.Karta = null;

                PretplatnaKarta k = s.Load<PretplatnaKarta>(kartaId);
                s.Delete(k);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        // ============================================================
        // SENZOR
        // ============================================================
        public static List<SenzorPregled> VratiSenzoreMesta(int mestoId)
        {
            var lista = new List<SenzorPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var senzori = from senz in s.Query<Senzor>()
                              where senz.Mesto.MestoId == mestoId
                              select senz;
                foreach (var senz in senzori)
                    lista.Add(new SenzorPregled
                    {
                        SenzorId = senz.SenzorId,
                        MestoId = senz.Mesto.MestoId,
                        OznakaMesta = senz.Mesto.Oznaka,
                        Proizvodjac = senz.Proizvodjac,
                        Model = senz.Model,
                        SerijskiBroj = senz.SerijskiBroj,
                        DatumInstalacije = senz.DatumInstalacije,
                        Status = senz.Status,
                        TipSenzora = senz.TipSenzora
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static List<SenzorPregled> VratiSveSenzore()
        {
            var lista = new List<SenzorPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var senzori = from senz in s.Query<Senzor>() select senz;
                foreach (var senz in senzori)
                    lista.Add(new SenzorPregled
                    {
                        SenzorId = senz.SenzorId,
                        MestoId = senz.Mesto.MestoId,
                        OznakaMesta = senz.Mesto.Oznaka,
                        Proizvodjac = senz.Proizvodjac,
                        Model = senz.Model,
                        SerijskiBroj = senz.SerijskiBroj,
                        DatumInstalacije = senz.DatumInstalacije,
                        Status = senz.Status,
                        TipSenzora = senz.TipSenzora
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static SenzorPregled VratiSenzor(int senzorId)
        {
            var dto = new SenzorPregled();
            try
            {
                ISession s = DataLayer.GetSession();
                Senzor senz = s.Load<Senzor>(senzorId);
                dto.SenzorId = senz.SenzorId;
                dto.MestoId = senz.Mesto.MestoId;
                dto.OznakaMesta = senz.Mesto.Oznaka;
                dto.Proizvodjac = senz.Proizvodjac;
                dto.Model = senz.Model;
                dto.SerijskiBroj = senz.SerijskiBroj;
                dto.DatumInstalacije = senz.DatumInstalacije;
                dto.Status = senz.Status;
                dto.TipSenzora = senz.TipSenzora;
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void DodajSenzor(SenzorPregled dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var senz = new Senzor
                {
                    Mesto = s.Load<ParkingMesto>(dto.MestoId),
                    Proizvodjac = dto.Proizvodjac,
                    Model = dto.Model,
                    SerijskiBroj = dto.SerijskiBroj,
                    DatumInstalacije = dto.DatumInstalacije,
                    Status = dto.Status,
                    TipSenzora = dto.TipSenzora
                };
                s.Save(senz);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniSenzor(SenzorPregled dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Senzor senz = s.Load<Senzor>(dto.SenzorId);
                senz.Mesto = s.Load<ParkingMesto>(dto.MestoId);
                senz.Proizvodjac = dto.Proizvodjac;
                senz.Model = dto.Model;
                senz.SerijskiBroj = dto.SerijskiBroj;
                senz.DatumInstalacije = dto.DatumInstalacije;
                senz.Status = dto.Status;
                senz.TipSenzora = dto.TipSenzora;
                s.SaveOrUpdate(senz);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiSenzor(int senzorId)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var dogadjaji = s.Query<DogadjajSenzora>()
                    .Where(d => d.Senzor.SenzorId == senzorId || (d.PotvrdaSenzor != null && d.PotvrdaSenzor.SenzorId == senzorId))
                    .ToList();
                foreach (var d in dogadjaji)
                    s.Delete(d);

                var video = s.Get<SenzorVideo>(senzorId);
                if (video != null)
                    s.Delete(video);

                Senzor senz = s.Load<Senzor>(senzorId);
                s.Delete(senz);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static List<KarakteristikeMestaPregled> VratiKarakteristikeMesta()
        {
            var lista = new List<KarakteristikeMestaPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var mesta = from m in s.Query<ParkingMesto>() select m;
                foreach (var m in mesta)
                {
                    var fiz = s.Get<FiziKarakMesta>(m.MestoId);
                    var invalid = s.Get<MestoInvalid>(m.MestoId);
                    var punjac = s.Get<PunjacMesta>(m.MestoId);
                    lista.Add(new KarakteristikeMestaPregled
                    {
                        MestoId = m.MestoId,
                        OznakaMesta = m.Oznaka,
                        MaxDuzinaVozila = fiz?.MaxDuzinaVozila,
                        Natkrivenost = fiz?.Natkrivenost,
                        KameraSenzorId = fiz?.KameraSenzorId,
                        NivoPristupacnosti = invalid?.NivoPristupacnosti,
                        SnagaKw = punjac?.SnagaKw,
                        TipKonektora = punjac?.TipKonektora,
                        BrojPrikljucaka = punjac?.BrojPrikljucaka,
                        RezimiPunjenja = punjac?.RezimiPunjenja
                    });
                }
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static KarakteristikeMestaPregled VratiKarakteristikeMesta(int mestoId)
        {
            var dto = new KarakteristikeMestaPregled();
            try
            {
                ISession s = DataLayer.GetSession();
                ParkingMesto m = s.Load<ParkingMesto>(mestoId);
                var fiz = s.Get<FiziKarakMesta>(mestoId);
                var invalid = s.Get<MestoInvalid>(mestoId);
                var punjac = s.Get<PunjacMesta>(mestoId);
                dto.MestoId = m.MestoId;
                dto.OznakaMesta = m.Oznaka;
                dto.MaxDuzinaVozila = fiz?.MaxDuzinaVozila;
                dto.Natkrivenost = fiz?.Natkrivenost;
                dto.KameraSenzorId = fiz?.KameraSenzorId;
                dto.NivoPristupacnosti = invalid?.NivoPristupacnosti;
                dto.SnagaKw = punjac?.SnagaKw;
                dto.TipKonektora = punjac?.TipKonektora;
                dto.BrojPrikljucaka = punjac?.BrojPrikljucaka;
                dto.RezimiPunjenja = punjac?.RezimiPunjenja;
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void SacuvajKarakteristikeMesta(KarakteristikeMestaPregled dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                ParkingMesto mesto = s.Load<ParkingMesto>(dto.MestoId);

                FiziKarakMesta fiz = s.Get<FiziKarakMesta>(dto.MestoId);
                if (fiz == null)
                {
                    fiz = new FiziKarakMesta { Mesto = mesto };
                }
                fiz.MaxDuzinaVozila = dto.MaxDuzinaVozila;
                fiz.Natkrivenost = dto.Natkrivenost;
                fiz.KameraSenzorId = dto.KameraSenzorId;
                s.SaveOrUpdate(fiz);

                if (!string.IsNullOrWhiteSpace(dto.NivoPristupacnosti))
                {
                    MestoInvalid invalid = s.Get<MestoInvalid>(dto.MestoId);
                    if (invalid == null)
                        invalid = new MestoInvalid { Mesto = mesto };
                    invalid.NivoPristupacnosti = dto.NivoPristupacnosti;
                    s.SaveOrUpdate(invalid);
                }

                if (dto.SnagaKw.HasValue || !string.IsNullOrWhiteSpace(dto.TipKonektora) ||
                    dto.BrojPrikljucaka.HasValue || !string.IsNullOrWhiteSpace(dto.RezimiPunjenja))
                {
                    PunjacMesta punjac = s.Get<PunjacMesta>(dto.MestoId);
                    if (punjac == null)
                        punjac = new PunjacMesta { Mesto = mesto };
                    punjac.SnagaKw = dto.SnagaKw ?? 0;
                    punjac.TipKonektora = dto.TipKonektora;
                    punjac.BrojPrikljucaka = dto.BrojPrikljucaka ?? 1;
                    punjac.RezimiPunjenja = dto.RezimiPunjenja;
                    s.SaveOrUpdate(punjac);
                }

                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiKarakteristikeMesta(int mestoId)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var punjac = s.Get<PunjacMesta>(mestoId);
                var invalid = s.Get<MestoInvalid>(mestoId);
                var fiz = s.Get<FiziKarakMesta>(mestoId);
                if (punjac != null)
                    s.Delete(punjac);
                if (invalid != null)
                    s.Delete(invalid);
                if (fiz != null)
                    s.Delete(fiz);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        // ============================================================
        // TARIFNI INTERVAL
        // ============================================================
        public static List<TarifniIntervalPregled> VratiIntervaleZone(int zonaId)
        {
            var lista = new List<TarifniIntervalPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var intervali = from i in s.Query<TarifniInterval>()
                                where i.Zona.ZonaId == zonaId
                                select i;
                foreach (var i in intervali)
                    lista.Add(new TarifniIntervalPregled
                    {
                        IntervalId = i.IntervalId,
                        ZonaId = i.Zona.ZonaId,
                        NazivZone = i.Zona.Naziv,
                        TipDana = i.TipDana,
                        NazivIntervala = i.NazivIntervala,
                        VremeOd = i.VremeOd,
                        VremeDo = i.VremeDo,
                        CenaPosatu = i.CenaPosatu
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static List<TarifniIntervalPregled> VratiSveTarifneIntervale()
        {
            var lista = new List<TarifniIntervalPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var intervali = from i in s.Query<TarifniInterval>() select i;
                foreach (var i in intervali)
                    lista.Add(new TarifniIntervalPregled
                    {
                        IntervalId = i.IntervalId,
                        ZonaId = i.Zona.ZonaId,
                        NazivZone = i.Zona.Naziv,
                        TipDana = i.TipDana,
                        NazivIntervala = i.NazivIntervala,
                        VremeOd = i.VremeOd,
                        VremeDo = i.VremeDo,
                        CenaPosatu = i.CenaPosatu
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static TarifniIntervalPregled VratiTarifniInterval(int intervalId)
        {
            var dto = new TarifniIntervalPregled();
            try
            {
                ISession s = DataLayer.GetSession();
                TarifniInterval i = s.Load<TarifniInterval>(intervalId);
                dto.IntervalId = i.IntervalId;
                dto.ZonaId = i.Zona.ZonaId;
                dto.NazivZone = i.Zona.Naziv;
                dto.TipDana = i.TipDana;
                dto.NazivIntervala = i.NazivIntervala;
                dto.VremeOd = i.VremeOd;
                dto.VremeDo = i.VremeDo;
                dto.CenaPosatu = i.CenaPosatu;
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void DodajTarifniInterval(TarifniIntervalPregled dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var interval = new TarifniInterval
                {
                    Zona = s.Load<ZonaFiksna>(dto.ZonaId),
                    TipDana = dto.TipDana,
                    NazivIntervala = dto.NazivIntervala,
                    VremeOd = dto.VremeOd,
                    VremeDo = dto.VremeDo,
                    CenaPosatu = dto.CenaPosatu
                };
                s.Save(interval);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniTarifniInterval(TarifniIntervalPregled dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                TarifniInterval interval = s.Load<TarifniInterval>(dto.IntervalId);
                interval.Zona = s.Load<ZonaFiksna>(dto.ZonaId);
                interval.TipDana = dto.TipDana;
                interval.NazivIntervala = dto.NazivIntervala;
                interval.VremeOd = dto.VremeOd;
                interval.VremeDo = dto.VremeDo;
                interval.CenaPosatu = dto.CenaPosatu;
                s.SaveOrUpdate(interval);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiTarifniInterval(int intervalId)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                TarifniInterval interval = s.Load<TarifniInterval>(intervalId);
                s.Delete(interval);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static List<DinamickaTarifaPregled> VratiSveDinamickeTarife()
        {
            var lista = new List<DinamickaTarifaPregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var tarife = from t in s.Query<DinamickaTarifa>() select t;
                foreach (var t in tarife)
                    lista.Add(new DinamickaTarifaPregled
                    {
                        TarifaId = t.TarifaId,
                        ZonaId = t.Zona.ZonaId,
                        NazivZone = t.Zona.Naziv,
                        VaziOd = t.VaziOd,
                        VaziDo = t.VaziDo,
                        CenaPosatu = t.CenaPosatu,
                        FaktorPopunjenosti = t.FaktorPopunjenosti,
                        TrajanjeMin = t.TrajanjeMin,
                        PosebanDogadjaj = t.PosebanDogadjaj
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }

        public static DinamickaTarifaPregled VratiDinamickuTarifu(int tarifaId)
        {
            var dto = new DinamickaTarifaPregled();
            try
            {
                ISession s = DataLayer.GetSession();
                DinamickaTarifa t = s.Load<DinamickaTarifa>(tarifaId);
                dto.TarifaId = t.TarifaId;
                dto.ZonaId = t.Zona.ZonaId;
                dto.NazivZone = t.Zona.Naziv;
                dto.VaziOd = t.VaziOd;
                dto.VaziDo = t.VaziDo;
                dto.CenaPosatu = t.CenaPosatu;
                dto.FaktorPopunjenosti = t.FaktorPopunjenosti;
                dto.TrajanjeMin = t.TrajanjeMin;
                dto.PosebanDogadjaj = t.PosebanDogadjaj;
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return dto;
        }

        public static void DodajDinamickuTarifu(DinamickaTarifaPregled dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                var tarifa = new DinamickaTarifa
                {
                    Zona = s.Load<ZonaKomercijalna>(dto.ZonaId),
                    VaziOd = dto.VaziOd,
                    VaziDo = dto.VaziDo,
                    CenaPosatu = dto.CenaPosatu,
                    FaktorPopunjenosti = dto.FaktorPopunjenosti,
                    TrajanjeMin = dto.TrajanjeMin,
                    PosebanDogadjaj = dto.PosebanDogadjaj
                };
                s.Save(tarifa);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void IzmeniDinamickuTarifu(DinamickaTarifaPregled dto)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                DinamickaTarifa tarifa = s.Load<DinamickaTarifa>(dto.TarifaId);
                tarifa.Zona = s.Load<ZonaKomercijalna>(dto.ZonaId);
                tarifa.VaziOd = dto.VaziOd;
                tarifa.VaziDo = dto.VaziDo;
                tarifa.CenaPosatu = dto.CenaPosatu;
                tarifa.FaktorPopunjenosti = dto.FaktorPopunjenosti;
                tarifa.TrajanjeMin = dto.TrajanjeMin;
                tarifa.PosebanDogadjaj = dto.PosebanDogadjaj;
                s.SaveOrUpdate(tarifa);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static void ObrisiDinamickuTarifu(int tarifaId)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                DinamickaTarifa tarifa = s.Load<DinamickaTarifa>(tarifaId);
                s.Delete(tarifa);
                s.Flush();
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
        }

        public static List<PromenaDinTarifePregled> VratiSvePromeneDinamickihTarifa()
        {
            var lista = new List<PromenaDinTarifePregled>();
            try
            {
                ISession s = DataLayer.GetSession();
                var promene = from p in s.Query<PromenaDinTarife>() select p;
                foreach (var p in promene)
                    lista.Add(new PromenaDinTarifePregled
                    {
                        PromenaId = p.PromenaId,
                        TarifaId = p.Tarifa.TarifaId,
                        NazivZone = p.Tarifa.Zona.Naziv,
                        PocetakVazenja = p.PocetakVazenja,
                        KrajVazenja = p.KrajVazenja,
                        RazlogPromene = p.RazlogPromene,
                        Inicirao = p.Inicirao
                    });
                s.Close();
            }
            catch (Exception ex) { throw new InvalidOperationException("Greska pri radu sa bazom.", ex); }
            return lista;
        }
    }
}


