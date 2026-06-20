using Microsoft.AspNetCore.Mvc;
using PametniParking;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParkingMestaController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<ParkingMestoPregled>> VratiSvaMesta()
    {
        try { return Ok(DTOManager.VratiSvaMesta()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("zona/{zonaId:int}")]
    public ActionResult<List<ParkingMestoPregled>> VratiMestaZone(int zonaId)
    {
        try { return Ok(DTOManager.VratiMestaZone(zonaId)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("{id:int}")]
    public ActionResult<ParkingMestoBasic> VratiParkingMesto(int id)
    {
        try { return Ok(DTOManager.VratiParkingMesto(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost]
    public IActionResult DodajParkingMesto([FromBody] ParkingMestoBasic mesto)
    {
        try { DTOManager.DodajParkingMesto(mesto); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("{id:int}")]
    public IActionResult IzmeniParkingMesto(int id, [FromBody] ParkingMestoBasic mesto)
    {
        try
        {
            mesto.MestoId = id;
            DTOManager.IzmeniParkingMesto(mesto);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPatch("{id:int}/status")]
    public IActionResult IzmeniStatusMesta(int id, [FromBody] string status)
    {
        try { DTOManager.IzmeniStatusMesta(id, status); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("{id:int}")]
    public IActionResult ObrisiParkingMesto(int id)
    {
        try { DTOManager.ObrisiParkingMesto(id); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }
}
