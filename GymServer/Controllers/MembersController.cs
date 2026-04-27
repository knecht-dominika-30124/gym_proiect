using Microsoft.AspNetCore.Mvc;

namespace GymServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new string[] { "merge!" });
        }
    }
}