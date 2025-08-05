using Kendo.Mvc.Extensions;
using Microsoft.AspNet.Identity;
using NSCTimesheet.ViewModels;
using NSCToday.Models;
using NSCToday.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace NSCToday.Controllers
{
    [Authorize]
    public class HoursController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        [Authorize(Roles = "Admin")]
        // GET: Hours
        public ActionResult Index()
        {
            return View(db.Hours.ToList());
        }

        public ActionResult Reset()
        {
            var Name = Session["Name"];
            Session.Clear();
            Session["Name"] = Name;
            //Session["Reset"] = "1";
            return RedirectToAction("MyHours");
        }

        [Authorize(Roles = "Admin, Approver")]
        public ActionResult Custom(string UserDetails, string endDate)
        {
            var actualUser = string.Empty;

            string dateEnding = endDate;

            if (dateEnding == null)
            {
                endDate = DetermineDateEnding(endDate);
            }

            DateTime thisEndDate = Convert.ToDateTime(endDate);
            var thisStart = thisEndDate.AddDays(-6).ToString("M/dd/yyyy");
            DateTime startDate = Convert.ToDateTime(thisStart);

            if (!Request.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { ReturnUrl = "Timesheet/Index?sid=" + Request.QueryString["sid"] });
            }
            else
            {
                var uid = User.Identity.GetUserId();
                ApplicationUser applicationUserUid = db.Users.Find(uid);
                Session["Name"] = applicationUserUid.FirstName;
                actualUser = applicationUserUid.UserName;
            }

            using (var context = new ApplicationDbContext())
            {
                var users = context.Users.OrderBy(a => a.FirstName).ToList();

                List<SelectListItem> myUsers = new List<SelectListItem>();

                myUsers.Add(new SelectListItem() { Text = "--Filter by User--", Value = "" });
                foreach (var user in users)
                {
                    myUsers.Add(new SelectListItem() { Text = user.FirstName + " " + user.LastName, Value = user.UserName });
                }

                ViewBag.UserDetails = myUsers;
            }

            var id = User.Identity.GetUserId();
            ApplicationUser applicationUser = db.Users.Find(id);

            //var hours = from a in db.Timesheet
            //            where a.Date >= startDate && a.Date <= thisEndDate
            //            && a.StatusCode == '0' || a.StatusCode == '1'
            //            select a;

            var qryMyEntries = from a in db.Timesheet
                               join b in db.Users on a.EmpID equals b.UserName
                               where a.Date >= startDate && a.Date <= thisEndDate
                               orderby a.StatusCode
                               select new ReportVM
                               {
                                   FirstName = a.FirstName,
                                   LastName = a.LastName,
                                   Date = a.Date,
                                   EmpID = a.EmpID,
                                   StatusCode = a.StatusCode,
                                   Approver = b.Approver
                               };

            var query = (from c in db.Users where c.UserName == User.Identity.Name select new { c.Email }).Single();
            string approverEmail = query.Email;

            var result = db.Users.Where(a => a.Approver == approverEmail).Select(a => a.UserName).ToList();

            if (UserDetails != null && UserDetails != "")
                qryMyEntries = qryMyEntries.Where(a => a.EmpID == UserDetails);

            if (User.IsInRole("Approver"))
                qryMyEntries = qryMyEntries.Where(x => result.Contains(x.EmpID));

            ViewBag.myEndDate = endDate;

            return View(qryMyEntries.OrderBy(a => a.FirstName).ToList());
        }

        [Authorize(Roles = "Admin, Approver")]
        public ActionResult Historical(string UserDetails, string fromDate, string toDate, string cbNotSubmitted, string cbSubmitted, string cbApproved, string cbSentBack)
        {
            var actualUser = string.Empty;

            if (fromDate == null)
                fromDate = DateTime.Now.AddYears(-2).ToString("M/dd/yyyy");

            if (toDate == null)
                toDate = DateTime.Now.ToString("M/dd/yyyy");

            DateTime thisFromDate = Convert.ToDateTime(fromDate);
            DateTime thisToDate = Convert.ToDateTime(toDate);

            ViewBag.cbSubmitted = false;
            ViewBag.cbNotSubmitted = false;
            ViewBag.cbApproved = false;
            ViewBag.cbSentBack = false;

            if (!Request.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { ReturnUrl = "Timesheet/Index?sid=" + Request.QueryString["sid"] });
            }
            else
            {
                var uid = User.Identity.GetUserId();
                ApplicationUser applicationUserUid = db.Users.Find(uid);
                Session["Name"] = applicationUserUid.FirstName;
                actualUser = applicationUserUid.UserName;
            }

            using (var context = new ApplicationDbContext())
            {
                var users = context.Users.OrderBy(a => a.FirstName).ToList();

                List<SelectListItem> myUsers = new List<SelectListItem>();

                myUsers.Add(new SelectListItem() { Text = "--Filter by User--", Value = "" });
                foreach (var user in users)
                {
                    myUsers.Add(new SelectListItem() { Text = user.FirstName + " " + user.LastName, Value = user.UserName });
                }

                ViewBag.UserDetails = myUsers;
            }

            var id = User.Identity.GetUserId();
            ApplicationUser applicationUser = db.Users.Find(id);

            //0 Not Submitted 
            //1 Submitted
            //2 Approved
            //4 Sent Back

            //var selectedStatus = new List<string>();
            //if (cbNotSubmitted == "true") selectedStatus.Add("0");
            //if (cbSubmitted == "true") selectedStatus.Add("1");
            //if (cbApproved == "true") selectedStatus.Add("2");
            //if (cbSentBack == "true") selectedStatus.Add("4");

            var qryMyEntries = from a in db.Timesheet
                               join b in db.Users on a.EmpID equals b.UserName
                               where a.Date >= thisFromDate && a.Date <= thisToDate
                               select new ReportVM
                               {
                                   FirstName = a.FirstName,
                                   LastName = a.LastName,
                                   Date = a.Date,
                                   EmpID = a.EmpID,
                                   StatusCode = a.StatusCode,
                                   Approver = b.Approver
                               };

            var query = (from c in db.Users where c.UserName == User.Identity.Name select new { c.Email }).Single();
            string approverEmail = query.Email;

            var result = db.Users.Where(a => a.Approver == approverEmail).Select(a => a.UserName).ToList();

            if (UserDetails != null && UserDetails != "")
                qryMyEntries = qryMyEntries.Where(a => a.EmpID == UserDetails);

            if (User.IsInRole("Approver"))
                qryMyEntries = qryMyEntries.Where(x => result.Contains(x.EmpID));


            if (cbNotSubmitted != null && cbNotSubmitted == "true")
            {
                qryMyEntries = qryMyEntries.Where(a => a.StatusCode == 0);
                ViewBag.cbNotSubmitted = true;
            }

            if (cbSubmitted != null && cbSubmitted == "true")
            {
                qryMyEntries = qryMyEntries.Where(a => a.StatusCode == 1);
                ViewBag.cbSubmitted = true;
            }

            if (cbApproved != null && cbApproved == "true")
            {
                qryMyEntries = qryMyEntries.Where(c => c.StatusCode == 2);
                ViewBag.cbApproved = true;
            }

            if (cbSentBack != null && cbSentBack == "true")
            {
                qryMyEntries = qryMyEntries.Where(a => a.StatusCode == 4);
                ViewBag.cbSentBack = true;
            }

            ViewBag.Message = "Results for date range: " + fromDate + " - " + toDate + " (Record Count: " + qryMyEntries.Count() + ")";
            ViewBag.CSS = "alert alert-success text-center";

            ViewBag.ToDate = toDate;
            ViewBag.FromDate = fromDate;
            
            Session["QueryResults"] = qryMyEntries.OrderBy(a => a.FirstName).ToList();
            
            return View(qryMyEntries.OrderBy(a => a.FirstName).ToList());
        }


        [Authorize(Roles = "Admin, Approver")]
        public ActionResult MyHours(string UserDetails, string endDate)
        {
            var actualUser = string.Empty;

            string dateEnding = endDate;

            if (dateEnding == null)
            {
                endDate = DetermineDateEnding(endDate);
            }

            if (!Request.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { ReturnUrl = "Timesheet/Index?sid=" + Request.QueryString["sid"] });
            }
            else
            {
                var uid = User.Identity.GetUserId();
                ApplicationUser applicationUserUid = db.Users.Find(uid);
                Session["Name"] = applicationUserUid.FirstName;
                actualUser = applicationUserUid.UserName;
            }

            using (var context = new ApplicationDbContext())
            {
                var users = context.Users.OrderBy(a => a.FirstName).ToList();

                List<SelectListItem> myUsers = new List<SelectListItem>();

                myUsers.Add(new SelectListItem() { Text = "--Filter by User--", Value = "" });
                foreach (var user in users)
                {
                    myUsers.Add(new SelectListItem() { Text = user.FirstName + " " + user.LastName, Value = user.UserName });
                }

                ViewBag.UserDetails = myUsers;
            }

            var id = User.Identity.GetUserId();
            ApplicationUser applicationUser = db.Users.Find(id);

            var hours = from a in db.Timesheet
                        join b in db.Users on a.EmpID equals b.UserName
                        join c in db.Hours on a.Id equals c.EventsId
                        select new HoursVM
                        {
                            EventsId = a.Id,
                            HoursId = c.HoursId,
                            EmpID = a.EmpID,
                            WeekEnding = c.WeekEnding,
                            SubmissionId = a.SubmissionId,
                            FirstName = b.FirstName,
                            LastName = b.LastName,
                            HoursWorked = c.HoursWorked,
                            DateApproved = c.DateApproved
                        };

            var query = (from c in db.Users where c.UserName == User.Identity.Name select new { c.Email }).Single();
            string approverEmail = query.Email;

            var result = db.Users.Where(a => a.Approver == approverEmail).Select(a => a.UserName).ToList();

            var message = "Approvals Page";

            if (endDate != null || endDate != "")
            {
                hours = hours.Where(a => a.WeekEnding == endDate);
                Session["EndDate"] = endDate;
                message = "Approvals for week ending " + endDate;
                ViewBag.myEndDate = endDate;
            }

            if (UserDetails != null && UserDetails != "")
                hours = hours.Where(a => a.EmpID == UserDetails);

            if (User.IsInRole("Approver"))
                hours = hours.Where(x => result.Contains(x.EmpID));

            ViewBag.UserID = actualUser;
            ViewBag.ThisUser = UserDetails;

            List<HoursVM> model = hours.ToList();

            ViewBag.Message = message;
            ViewBag.CSS = "alert alert-success text-center";

            return View(model.OrderBy(s => s.FirstName).ToList());
        }



        private string DetermineDateEnding(string endDate)
        {
            if (endDate != null && endDate != "")
            {
                Session["EndDate"] = endDate;
            }

            if (Session["EndDate"] != null)
            {
                endDate = Session["EndDate"].ToString();
            }
            else
            {
                if (endDate == string.Empty || endDate == "" || endDate == null)
                {
                    DateTime someDay = DateTime.Today;
                    var daysTillSat = (int)DayOfWeek.Saturday - (int)someDay.DayOfWeek;
                    endDate = someDay.AddDays(daysTillSat).ToString("M/dd/yyyy");
                }
            }

            return endDate;
        }

        [Authorize(Roles = "Admin")]
        public ActionResult ExportToExcel(string id)
        {
            string endDate = string.Empty;

            if (Session["EndDate"] != null)
                endDate = Session["EndDate"].ToString();


            var events = from h in db.Hours
                         join t in db.Timesheet on h.SubmissionId equals t.SubmissionId
                         join u in db.Users on t.EmpID equals u.UserName
                         select new HoursVM
                         {
                             EventsId = t.Id,
                             HoursId = h.HoursId,
                             EmpID = t.EmpID,
                             WeekEnding = h.WeekEnding,
                             SubmissionId = t.SubmissionId,
                             FirstName = u.FirstName,
                             LastName = u.LastName,
                             HoursWorked = h.HoursWorked,
                             In = t.In,
                             Out = t.Out,
                             DateApproved = h.DateApproved
                         };

            if (endDate != string.Empty)
            {
                events = events.Where(a => a.WeekEnding == endDate);
                Session.Remove("endDate");
            }

            List<HoursVM> tsEvents = events.ToList();

            var grid = new GridView();
            grid.DataSource = tsEvents;
            grid.DataBind();

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=TimeSheetExport.xls");
            Response.ContentType = "application/ms-excel";

            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();

            return View("Reporting");
        }

        [Authorize(Roles = "Admin")]
        public ActionResult ExportHistoricalReport()
        {
            var grid = new GridView();
            grid.DataSource = Session["QueryResults"];
            grid.DataBind();

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=HistoricalDataExport_COEApp.xls");
            Response.ContentType = "application/ms-excel";

            Response.Charset = "";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htw = new HtmlTextWriter(sw);

            grid.RenderControl(htw);

            Response.Output.Write(sw.ToString());
            Response.Flush();
            Response.End();

            return View("Reporting");
        }

        [Authorize(Roles = "Admin")]
        // GET: Hours/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Hours hours = db.Hours.Find(id);
            if (hours == null)
            {
                return HttpNotFound();
            }
            return View(hours);
        }

        [Authorize(Roles = "Admin")]
        // GET: Hours/Create
        public ActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        // POST: Hours/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "HoursId,EventsId,SubmissionId,HoursWorked")] Hours hours)
        {
            if (ModelState.IsValid)
            {
                db.Hours.Add(hours);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(hours);
        }

        [Authorize(Roles = "Admin")]
        // GET: Hours/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Hours hours = db.Hours.Find(id);
            if (hours == null)
            {
                return HttpNotFound();
            }
            return View(hours);
        }

        [Authorize(Roles = "Admin")]
        // POST: Hours/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "HoursId,EventsId,SubmissionId,HoursWorked")] Hours hours)
        {
            if (ModelState.IsValid)
            {
                db.Entry(hours).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(hours);
        }

        [Authorize(Roles = "Admin")]
        // GET: Hours/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Hours hours = db.Hours.Find(id);
            if (hours == null)
            {
                return HttpNotFound();
            }
            return View(hours);
        }

        [Authorize(Roles = "Admin")]
        // POST: Hours/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Hours hours = db.Hours.Find(id);
            db.Hours.Remove(hours);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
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