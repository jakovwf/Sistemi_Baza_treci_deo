using Microsoft.AspNetCore.Mvc;
using PametniParking;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KorisniciController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<KorisnikPregled>> VratiSveKorisnike()
    {
        try { return Ok(DTOManager.VratiSveKorisnike()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("{id:int}/fizicko")]
    public ActionResult<KorisnikFizickoBasic> VratiKorisnikaFizicko(int id)
    {
        try { return Ok(DTOManager.VratiKorisnikaFizicko(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("{id:int}/pravno")]
    public ActionResult<KorisnikPravnoBasic> VratiKorisnikaPravno(int id)
    {
        try { return Ok(DTOManager.VratiKorisnikaPravno(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost("fizicko")]
    public IActionResult DodajKorisnikaFizicko([FromBody] KorisnikFizickoBasic korisnik)
    {
        try { DTOManager.DodajKorisnikaFizicko(korisnik); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost("pravno")]
    public IActionResult DodajKorisnikaPravno([FromBody] KorisnikPravnoBasic korisnik)
    {
        try { DTOManager.DodajKorisnikaPravno(korisnik); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("{id:int}/fizicko")]
    public IActionResult IzmeniKorisnikaFizicko(int id, [FromBody] KorisnikFizickoBasic korisnik)
    {
        try
        {
            korisnik.KorisnikId = id;
            DTOManager.IzmeniKorisnikaFizicko(korisnik);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("{id:int}/pravno")]
    public IActionResult IzmeniKorisnikaPravno(int id, [FromBody] KorisnikPravnoBasic korisnik)
    {
        try
        {
            korisnik.KorisnikId = id;
            DTOManager.IzmeniKorisnikaPravno(korisnik);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult ObrisiKorisnika(int id)
    {
        try { DTOManager.ObrisiKorisnika(id); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }
}
