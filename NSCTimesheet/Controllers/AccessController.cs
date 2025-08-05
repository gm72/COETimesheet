using NSCTimesheet.App_Start;
using NSCToday.Models;
using System.Data;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace NSCToday.Controllers
{
    public class AccessController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Access
        public ActionResult Index()
        {
            return View(db.AccessControl.OrderBy(a => a.FirstName).ToList());
        }

        // GET: Access/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Access/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "AccessControlId,Employee,FirstName,LastName")] AccessControl accessControl)
        {
            string[] ADInfo = Functions.ADInfo(accessControl.Employee);
            //string[] ADInfoMgr = Functions.ADInfo(accessControl.Manager);

            if (ADInfo == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.NoContent);
            }

            if (ModelState.IsValid)
            {
                accessControl.FirstName = ADInfo[1].ToString();
                accessControl.LastName = ADInfo[2].ToString();
                db.AccessControl.Add(accessControl);
                bool exists = db.AccessControl.Any(u => u.Employee == accessControl.Employee);
                if (!exists)
                    db.SaveChanges();
                else
                    Session["AccessExists"] = "show";
                return RedirectToAction("Index");
            }

            return View(accessControl);
        }

        // GET: Access/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            AccessControl accessControl = db.AccessControl.Find(id);
            if (accessControl == null)
            {
                return HttpNotFound();
            }
            return View(accessControl);
        }

        // POST: Access/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            AccessControl accessControl = db.AccessControl.Find(id);
            db.AccessControl.Remove(accessControl);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}