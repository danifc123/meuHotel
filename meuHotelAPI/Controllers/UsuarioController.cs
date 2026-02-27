using Microsoft.AspNetCore.Mvc;
using Model.Properties;
using Service;

namespace meuHotelAPI.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class UsuarioController : ControllerBase
  {
    private readonly UsuarioService _service;

    public UsuarioController(UsuarioService service)
    {
      _service = service;
    }

    [HttpGet]
    public Task<IEnumerable<Usuario>> getUsuarios()
    {
      return _service.getUsuarios();
    }
  }
}
