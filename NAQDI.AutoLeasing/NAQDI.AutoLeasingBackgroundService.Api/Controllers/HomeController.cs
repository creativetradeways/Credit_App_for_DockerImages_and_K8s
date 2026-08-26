using Microsoft.AspNetCore.Mvc;

namespace NAQDI.AutoLeasingBackgroundService.Api.Controllers
{


    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [Route("[action]")]
        public IActionResult CheckHealth()
        {
            return Ok(true);
        }
    }
}