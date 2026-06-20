using Microsoft.AspNetCore.Mvc;
using PametniParking;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ZoneController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<ZonaPregled>> VratiSveZone()
    {
        try { return Ok(DTOManager.VratiSveZone()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("{id:int}")]
    public ActionResult<ZonaBasic> VratiZonu(int id)
    {
        try { return Ok(DTOManager.VratiZonu(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost]
    public IActionResult DodajZonu([FromBody] ZonaBasic zona)
    {
        try { DTOManager.DodajZonu(zona); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("{id:int}")]
    public IActionResult IzmeniZonu(int id, [FromBody] ZonaBasic zona)
    {
        try
        {
            zona.ZonaId = id;
            DTOManager.IzmeniZonu(zona);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult ObrisiZonu(int id)
    {
        try { DTOManager.ObrisiZonu(id); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }
}
