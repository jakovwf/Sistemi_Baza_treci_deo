using Microsoft.AspNetCore.Mvc;
using PametniParking;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VozilaController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<VoziloPregled>> VratiSvaVozila()
    {
        try { return Ok(DTOManager.VratiSvaVozila()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("korisnik/{korisnikId:int}")]
    public ActionResult<List<VoziloPregled>> VratiVozilaKorisnika(int korisnikId)
    {
        try { return Ok(DTOManager.VratiVozilaKorisnika(korisnikId)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("{id:int}")]
    public ActionResult<VoziloBasic> VratiVozilo(int id)
    {
        try { return Ok(DTOManager.VratiVozilo(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost]
    public IActionResult DodajVozilo([FromBody] VoziloBasic vozilo)
    {
        try { DTOManager.DodajVozilo(vozilo); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("{id:int}")]
    public IActionResult IzmeniVozilo(int id, [FromBody] VoziloBasic vozilo)
    {
        try
        {
            vozilo.VoziloId = id;
            DTOManager.IzmeniVozilo(vozilo);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult ObrisiVozilo(int id)
    {
        try { DTOManager.ObrisiVozilo(id); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }
}
