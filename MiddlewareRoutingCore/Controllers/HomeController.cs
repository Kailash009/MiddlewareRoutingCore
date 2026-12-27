using Microsoft.AspNetCore.Mvc;

namespace MiddlewareRoutingCore.Controllers
{
    [Route("[controller]/[action]")]
    public class NishuController : Controller
    {
        [Route("")]
        [Route("/")]
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }
    }
}
