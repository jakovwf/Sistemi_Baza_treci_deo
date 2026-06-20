using Microsoft.AspNetCore.Mvc;
using PametniParking;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KarakteristikeMestaController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<KarakteristikeMestaPregled>> VratiKarakteristikeMesta()
    {
        try { return Ok(DTOManager.VratiKarakteristikeMesta()); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpGet("{mestoId:int}")]
    public ActionResult<KarakteristikeMestaPregled> VratiKarakteristikeMesta(int mestoId)
    {
        try { return Ok(DTOManager.VratiKarakteristikeMesta(mestoId)); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpPut("{mestoId:int}")]
    public IActionResult SacuvajKarakteristikeMesta(int mestoId, [FromBody] KarakteristikeMestaPregled karakteristike)
    {
        try
        {
            karakteristike.MestoId = mestoId;
            DTOManager.SacuvajKarakteristikeMesta(karakteristike);
            return Ok();
        }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }

    [HttpDelete("{mestoId:int}")]
    public IActionResult ObrisiKarakteristikeMesta(int mestoId)
    {
        try { DTOManager.ObrisiKarakteristikeMesta(mestoId); return Ok(); }
        catch (Exception ex) { return Problem(ex.InnerException?.Message ?? ex.Message); }
    }
}
