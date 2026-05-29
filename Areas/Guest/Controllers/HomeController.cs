using Microsoft.AspNetCore.Mvc;


namespace HomeTaste.Areas.Guest.Controllers
{
    [Area("Guest")]
    public class HomeController : Controller
    {
        
        public ActionResult Index()
        {
            return View();
        }
    }
}