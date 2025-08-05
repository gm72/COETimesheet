using Microsoft.AspNet.Identity;
using NSCToday.Models;
using System.Web.Mvc;

namespace Digest.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        private static readonly log4net.ILog log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);


        public ActionResult Partial()
        {
            return PartialView("_PartialPage1");
        }

        public ActionResult Help()
        {
            return View();
        }

        public ActionResult NotAuthorized()
        {
            return View();
        }

        [AllowAnonymous]
        public ActionResult Index()
        {

            if (Request.IsAuthenticated)
            {
                var id = User.Identity.GetUserId();
                ApplicationUser applicationUser = db.Users.Find(id);
                if (applicationUser != null)
                    Session["Name"] = applicationUser.FirstName;
            }

            return View();
        }



        public string msg = "Initializing and Preparing...";
        public int count = 100;

    }
}