using Microsoft.AspNetCore.Mvc;
using PametniParking;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TarifeController : ControllerBase
{
    [HttpGet("intervali")]
    public ActionResult<List<TarifniIntervalPregled>> VratiSveTarifneIntervale()
    {
        try { return Ok(DTOManager.VratiSveTarifneIntervale()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("intervali/zona/{zonaId:int}")]
    public ActionResult<List<TarifniIntervalPregled>> VratiIntervaleZone(int zonaId)
    {
        try { return Ok(DTOManager.VratiIntervaleZone(zonaId)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("intervali/{id:int}")]
    public ActionResult<TarifniIntervalPregled> VratiTarifniInterval(int id)
    {
        try { return Ok(DTOManager.VratiTarifniInterval(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost("intervali")]
    public IActionResult DodajTarifniInterval([FromBody] TarifniIntervalPregled interval)
    {
        try { DTOManager.DodajTarifniInterval(interval); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("intervali/{id:int}")]
    public IActionResult IzmeniTarifniInterval(int id, [FromBody] TarifniIntervalPregled interval)
    {
        try
        {
            interval.IntervalId = id;
            DTOManager.IzmeniTarifniInterval(interval);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("intervali/{id:int}")]
    public IActionResult ObrisiTarifniInterval(int id)
    {
        try { DTOManager.ObrisiTarifniInterval(id); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("dinamicke")]
    public ActionResult<List<DinamickaTarifaPregled>> VratiSveDinamickeTarife()
    {
        try { return Ok(DTOManager.VratiSveDinamickeTarife()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("dinamicke/{id:int}")]
    public ActionResult<DinamickaTarifaPregled> VratiDinamickuTarifu(int id)
    {
        try { return Ok(DTOManager.VratiDinamickuTarifu(id)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPost("dinamicke")]
    public IActionResult DodajDinamickuTarifu([FromBody] DinamickaTarifaPregled tarifa)
    {
        try { DTOManager.DodajDinamickuTarifu(tarifa); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("dinamicke/{id:int}")]
    public IActionResult IzmeniDinamickuTarifu(int id, [FromBody] DinamickaTarifaPregled tarifa)
    {
        try
        {
            tarifa.TarifaId = id;
            DTOManager.IzmeniDinamickuTarifu(tarifa);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("dinamicke/{id:int}")]
    public IActionResult ObrisiDinamickuTarifu(int id)
    {
        try { DTOManager.ObrisiDinamickuTarifu(id); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("dinamicke/promene")]
    public ActionResult<List<PromenaDinTarifePregled>> VratiSvePromeneDinamickihTarifa()
    {
        try { return Ok(DTOManager.VratiSvePromeneDinamickihTarifa()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }
}
