using Microsoft.AspNetCore.Mvc;
using PametniParking;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParkiranjaController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<ParkiranjePregled>> VratiSvaParkiranja()
    {
        try { return Ok(DTOManager.VratiSvaParkiranja()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("aktivna")]
    public ActionResult<List<ParkiranjePregled>> VratiAktivnaParkiranja()
    {
        try { return Ok(DTOManager.VratiAktivnaParkiranja()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("{id:int}")]
    public ActionResult<ParkiranjeBasic> VratiParkiranje(int id)
    {
        try { return Ok(DTOManager.VratiParkiranje(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost]
    public IActionResult DodajParkiranje([FromBody] ParkiranjeBasic parkiranje)
    {
        try { DTOManager.DodajParkiranje(parkiranje); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost("registruj")]
    public IActionResult RegistrujParkiranje([FromBody] RegistrujParkiranjeZahtev zahtev)
    {
        try
        {
            DTOManager.RegistrujParkiranje(zahtev.VoziloId, zahtev.MestoId, zahtev.ZonaId, zahtev.KartaId);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("{id:int}")]
    public IActionResult IzmeniParkiranje(int id, [FromBody] ParkiranjeBasic parkiranje)
    {
        try
        {
            parkiranje.ParkiranjeId = id;
            DTOManager.IzmeniParkiranje(parkiranje);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPatch("{id:int}/zavrsi")]
    public IActionResult ZavrsiParkiranje(int id, [FromBody] decimal iznos)
    {
        try { DTOManager.ZavrsiParkiranje(id, iznos); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult ObrisiParkiranje(int id)
    {
        try { DTOManager.ObrisiParkiranje(id); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }
}

public class RegistrujParkiranjeZahtev
{
    public int VoziloId { get; set; }
    public int MestoId { get; set; }
    public int ZonaId { get; set; }
    public int? KartaId { get; set; }
}
