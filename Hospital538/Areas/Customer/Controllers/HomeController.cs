using Microsoft.AspNetCore.Mvc;

namespace Hospital538.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        // Home page with the two main buttons
        public IActionResult Index()
        {
            return View();
        }
    }
}
