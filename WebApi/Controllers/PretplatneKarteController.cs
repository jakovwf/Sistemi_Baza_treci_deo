using Microsoft.AspNetCore.Mvc;
using PametniParking;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PretplatneKarteController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<PretplatnaKartaPregled>> VratiSvePretplatneKarte()
    {
        try { return Ok(DTOManager.VratiSvePretplatneKarte()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("korisnik/{korisnikId:int}")]
    public ActionResult<List<PretplatnaKartaPregled>> VratiKarteKorisnika(int korisnikId)
    {
        try { return Ok(DTOManager.VratiKarteKorisnika(korisnikId)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("{id:int}")]
    public ActionResult<PretplatnaKartaBasic> VratiPretplatnuKartu(int id)
    {
        try { return Ok(DTOManager.VratiPretplatnuKartu(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost]
    public IActionResult DodajPretplatnuKartu([FromBody] PretplatnaKartaBasic karta)
    {
        try { DTOManager.DodajPretplatnuKartu(karta); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("{id:int}")]
    public IActionResult IzmeniPretplatnuKartu(int id, [FromBody] PretplatnaKartaBasic karta)
    {
        try
        {
            karta.KartaId = id;
            DTOManager.IzmeniPretplatnuKartu(karta);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult ObrisiPretplatnuKartu(int id)
    {
        try { DTOManager.ObrisiPretplatnuKartu(id); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }
}
