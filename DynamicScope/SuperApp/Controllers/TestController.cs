using Microsoft.AspNetCore.Mvc;

namespace SuperApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController(IDeviceVersionService deviceVersionService) : ControllerBase
    {

        [HttpGet]
        public IActionResult Get()
        {
            var deviceVersion = deviceVersionService.GetDeviceVersion();

            return Ok(deviceVersion);
        }
    }
}
