using Microsoft.AspNetCore.Mvc;
using PametniParking;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SenzoriController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<SenzorPregled>> VratiSveSenzore()
    {
        try { return Ok(DTOManager.VratiSveSenzore()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("mesto/{mestoId:int}")]
    public ActionResult<List<SenzorPregled>> VratiSenzoreMesta(int mestoId)
    {
        try { return Ok(DTOManager.VratiSenzoreMesta(mestoId)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("{id:int}")]
    public ActionResult<SenzorPregled> VratiSenzor(int id)
    {
        try { return Ok(DTOManager.VratiSenzor(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost]
    public IActionResult DodajSenzor([FromBody] SenzorPregled senzor)
    {
        try { DTOManager.DodajSenzor(senzor); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("{id:int}")]
    public IActionResult IzmeniSenzor(int id, [FromBody] SenzorPregled senzor)
    {
        try
        {
            senzor.SenzorId = id;
            DTOManager.IzmeniSenzor(senzor);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult ObrisiSenzor(int id)
    {
        try { DTOManager.ObrisiSenzor(id); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }
}
