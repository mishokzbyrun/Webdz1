using Microsoft.AspNetCore.Mvc;

namespace ArtistApp.Controllers
{
    public class ArtistController : Controller
    {
        public ActionResult Biography()
        {
            return View();
        }

        public ActionResult Life()
        {
            return View();
        }

        public ActionResult Paintings()
        {
            return View();
        }

        public ActionResult Contacts()
        {
            return View();
        }
    }
}