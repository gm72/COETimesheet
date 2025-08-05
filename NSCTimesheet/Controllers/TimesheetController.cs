using Elmah;
using NSCTimesheet.App_Start;
using NSCToday.Models;
using PagedList;
using Postal;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace NSCToday.Controllers
{

    public class TimesheetController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        private static readonly log4net.ILog log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        //[AllowAnonymous]
        public ActionResult Reminder()
        {
            List<string> empItems = new List<string>();
            List<string> apprvrItems = new List<string>();


            //DateTime dtToday = DateTime.Today.AddDays(-1); //this will be wed
            DateTime dtToday = DateTime.Today;
            DateTime dtEndOfWk = dtToday.AddDays(-4); //remove 4 days from wed to get to fri
            DateTime dtStartWk = dtEndOfWk.AddDays(-5); //remove 5 days from fri to get to mon

            log.Info(dtStartWk + " to " + dtEndOfWk);

            //the following query is for employees who have entered times but not yet submitted
            var unsubTS =
            from a in db.Timesheet
            join b in db.Users
            on a.EmpID equals b.UserName
            where a.SubmissionId == null
            where a.Date >= dtStartWk && a.Date <= dtEndOfWk
            select new
            {
                EmpID = a.EmpID,
                Email = b.Email,
                Approver = b.Approver,
                FirstName = b.FirstName,
                LastName = b.LastName
            };

            var results = from p in unsubTS
                          group p by p.EmpID
                         into g
                          select new
                          {
                              EmpID = g.Select(a => a.EmpID),
                              Email = g.Select(a => a.Email),
                              Approver = g.Select(a => a.Approver),
                              FirstName = g.Select(a => a.FirstName),
                              LastName = g.Select(a => a.LastName)
                          };

            int count = results.Count();
            ViewBag.EmployeeCount = count;
            log.Info(count + " employee timesheet notifications for unsubittal sent.");

            foreach (var ts in results)
            {
                string FirstName = string.Join(", ", ts.FirstName).Split(',')[0];
                string LastName = string.Join(", ", ts.LastName).Split(',')[0];
                string EmployeeID = string.Join(", ", ts.EmpID).Split(',')[0];
                string EmployeeEmail = string.Join(", ", ts.Email).Split(',')[0];
                string TSApprover = string.Join(", ", ts.Approver).Split(',')[0];

                //send out reminder emails to employees who have entered time but not yet submitted
                try
                {
                    dynamic emailEmployee = new Email("ReminderEmployee");
                    emailEmployee.To = EmployeeEmail;
                    emailEmployee.Name = FirstName + " " + LastName;
                    //emailEmployee.To = "george.markarian@nevadastate.edu";
                    //emailEmployee.Cc = "Angela.Burnette@nevadastate.edu";
                    //emailEmployee.Cc = "and1solutionsllc@gmail.com";
                    emailEmployee.Subject = "Timesheet has not been submitted";
                    emailEmployee.WeekEnding = dtEndOfWk;
                    emailEmployee.Send();
                    log.Info("Employee ID: " + EmployeeID + "  Employee Email: " + EmployeeEmail);
                    empItems.Add(FirstName + " " + LastName + Environment.NewLine);
                }
                catch (Exception ex)
                {
                    ErrorSignal.FromCurrentContext().Raise(ex);
                    //SendErrorEmail(ex.Message.ToString(), ex.InnerException.ToString());
                }

            }

            //the following query is for approvers who have not approved
            var unapprvdTS =
            from a in db.Timesheet
            join b in db.Users
            on a.EmpID equals b.UserName
            where a.SubmissionId != null
            where a.StatusCode != 2
            where a.Date >= dtStartWk && a.Date <= dtEndOfWk
            select new
            {
                EmpID = a.EmpID,
                Email = b.Email,
                Approver = b.Approver,
                FirstName = b.FirstName,
                LastName = b.LastName
            };

            var resultsUnapprvd = from p in unapprvdTS
                                  group p by p.EmpID
                         into g
                                  select new
                                  {
                                      EmpID = g.Select(a => a.EmpID),
                                      Email = g.Select(a => a.Email),
                                      Approver = g.Select(a => a.Approver),
                                      FirstName = g.Select(a => a.FirstName),
                                      LastName = g.Select(a => a.LastName)
                                  };

            int countUnapprvd = resultsUnapprvd.Count();
            ViewBag.ApproverCount = countUnapprvd;
            log.Info(countUnapprvd + " approver timesheet notifications for unapproval sent.");

            foreach (var ts in resultsUnapprvd)
            {
                string FirstName = string.Join(", ", ts.FirstName).Split(',')[0];
                string LastName = string.Join(", ", ts.LastName).Split(',')[0];
                string EmployeeID = string.Join(", ", ts.EmpID).Split(',')[0];
                string EmployeeEmail = string.Join(", ", ts.Email).Split(',')[0];
                string TSApprover = string.Join(", ", ts.Approver).Split(',')[0];
               
                //emails for approvers who have received submitted timesheets but not yet approved
                try
                {
                    dynamic emailApprover = new Email("ReminderApprover");
                    emailApprover.To = TSApprover;
                    //emailApprover.To = "george.markarian@nevadastate.edu";
                    emailApprover.Name = FirstName + " " + LastName;
                    emailApprover.Subject = "Timesheet has not been approved";
                    emailApprover.WeekEnding = dtEndOfWk;
                    emailApprover.Send();
                    log.Info("Approver ID: " + EmployeeID + " Approver Email: " + TSApprover);
                    apprvrItems.Add(TSApprover + " for employee: " + FirstName + " " + LastName + Environment.NewLine);
                }
                catch (Exception ex)
                {
                    ErrorSignal.FromCurrentContext().Raise(ex);
                    //SendErrorEmail(ex.Message.ToString(), ex.InnerException.ToString());
                }
            }

            try
            {
                string empList = string.Join(", ", empItems);
                string apprvrList = string.Join(", ", apprvrItems);

                dynamic emailAdmin = new Email("ReminderAdmin");
                //emailApprover.To = TSApprover;
                emailAdmin.To = "angela.burnett@nevadastate.edu";
                emailAdmin.Cc = "george.markarian@nevadastate.edu";
                emailAdmin.EmpList = empList;
                emailAdmin.ApprvrList = apprvrList;
                emailAdmin.Subject = "COE Timesheet Report for Week Ending " + dtEndOfWk;
                emailAdmin.WeekEnding = dtEndOfWk;
                emailAdmin.Send();
            }
            catch (Exception ex)
            {
                ErrorSignal.FromCurrentContext().Raise(ex);
                //SendErrorEmail(ex.Message.ToString(), ex.InnerException.ToString());
            }
            //TODO locate employees who have not entered any times yet


            return View();
        }

        public ActionResult Index(string submit, string UserDetails, string endDate, string sortOrder, string CurrentSort, int? page)
        {
            //try
            //{
            //    dynamic emailSubmitter = new Email("Approve");
            //    emailSubmitter.To = "george.markarian@nsc";
            //    emailSubmitter.Name = "Test Error Email";
            //    emailSubmitter.Subject = "Test Error Email";
            //    emailSubmitter.SubmissionId = "000";
            //    emailSubmitter.Send();
            //}
            //catch (Exception ex)
            //{
            //    //Logs, Emails, does not inform user
            //    ErrorSignal.FromCurrentContext().Raise(ex);

            //    //Logs Error but no email, does not inform user
            //    //ErrorLog.GetDefault(null).Log(new Error(ex));
            //}

            ViewBag.showAdd = false;

            if (submit == "Refresh")
            {
                //Session.Remove("CurrentUser");
                Session.Clear();
            }

            if (UserDetails != null && UserDetails != "")
            {
                Session["CurrentUser"] = UserDetails;
            }

            var currUser = GetCurrentUser();

            string dateEnding = DetermineDateEnding(endDate);

            var day = Convert.ToDateTime(dateEnding).DayOfWeek.ToString();

            DateTime ws = Convert.ToDateTime(dateEnding).AddDays(-6);
            DateTime we = Convert.ToDateTime(dateEnding);

            ViewBag.myEndDate = we.ToString("MM/dd/yyyy");

            int pageSize = 9999999;
            int pageIndex = 1;
            pageIndex = page.HasValue ? Convert.ToInt32(page) : 1;
            ViewBag.CurrentSort = sortOrder;
            sortOrder = String.IsNullOrEmpty(sortOrder) ? "Name" : sortOrder;
            IPagedList<Timesheet> records = db.Timesheet.Where(a => a.Date >= ws && a.Date <= we).OrderBy(a => a.FirstName).ThenBy(a => a.Date).ToPagedList(pageIndex, pageSize);
            int count = records.Count();

            if (User.IsInRole("Approver") || User.IsInRole("Admin"))
            {
                var query = (from c in db.Users where c.UserName == User.Identity.Name select new { c.Email }).Single();
                string approverEmail = query.Email;
                var result = db.Users.Select(a => a.UserName).ToList();

                if (User.IsInRole("Approver"))
                    result = db.Users.Where(a => a.Approver == approverEmail).Select(a => a.UserName).ToList();

                var users = db.Users.OrderBy(a => a.FirstName).ToList();
                List<SelectListItem> myUsers = new List<SelectListItem>();
                myUsers.Add(new SelectListItem() { Text = "--Filter by User--", Value = "" });
                foreach (var user in users)
                {
                    if (result.Contains(user.UserName))
                        myUsers.Add(new SelectListItem() { Text = user.FirstName + " " + user.LastName, Value = user.UserName });
                }
                ViewBag.UserDetails = myUsers;
            }

            switch (sortOrder)
            {
                case "Name":
                    if (sortOrder.Equals(CurrentSort))
                        records = records.OrderByDescending
                                (m => m.FirstName).ToPagedList(pageIndex, pageSize);
                    else
                        records = records.OrderBy
                                (m => m.FirstName).ToPagedList(pageIndex, pageSize);
                    break;

                case "StatusCode":
                    if (sortOrder.Equals(CurrentSort))
                        records = records.OrderByDescending
                                (m => m.StatusCode).ToPagedList(pageIndex, pageSize);
                    else
                        records = records.OrderBy
                                (m => m.StatusCode).ToPagedList(pageIndex, pageSize);
                    break;

                case "Date":
                    if (sortOrder.Equals(CurrentSort))
                        records = records.OrderByDescending
                                (m => m.Date).ToPagedList(pageIndex, pageSize);
                    else
                        records = records.OrderBy
                                (m => m.Date).ToPagedList(pageIndex, pageSize);
                    break;

                case "Type":
                    if (sortOrder.Equals(CurrentSort))
                        records = records.OrderByDescending
                                (m => m.Type).ToPagedList(pageIndex, pageSize);
                    else
                        records = records.OrderBy
                                (m => m.Type).ToPagedList(pageIndex, pageSize);
                    break;

                case "OtherType":
                    if (sortOrder.Equals(CurrentSort))
                        records = records.OrderByDescending
                                (m => m.OtherType).ToPagedList(pageIndex, pageSize);
                    else
                        records = records.OrderBy
                                (m => m.OtherType).ToPagedList(pageIndex, pageSize);
                    break;

                case "Default":
                    records = records.OrderBy
                        (m => m.FirstName).ToPagedList(pageIndex, pageSize);
                    break;
            }

            if (UserDetails == null && Session["CurrentUser"] != null)
            {
                UserDetails = Session["CurrentUser"].ToString();
            }

            if (UserDetails != null && UserDetails != "")
            {
                records = records.Where(a => a.EmpID == UserDetails).ToPagedList(pageIndex, pageSize);
                ViewBag.SelectedUser = UserDetails;
            }
            else if (!User.IsInRole("Admin"))
                records = records.Where(a => a.EmpID == currUser).ToPagedList(pageIndex, pageSize);

            if (day != "Saturday")
            {
                ViewBag.Message = "End of week must be a Saturday";
                ViewBag.CSS = "alert alert-danger text-center";
                return View("Index", db.Timesheet.Where(a => a.Date == null).ToList());
            }

            //Calculate Hours Begin
            int recordCount = records.Count();

            bool proceed = false;

            if (recordCount != 0 && (!User.IsInRole("User") && UserDetails != null))
                proceed = true;
            else if (recordCount != 0)
                proceed = true;

            TimeSpan workTime = new TimeSpan();

            //var stat = records.Select(a => a.StatusCode).FirstOrDefault();

            var statList = records.Select(a => a.StatusCode).ToList();

            if (proceed)
            {
                double minutes = 0;
                foreach (var item in records)
                {
                    DateTime inTime = Convert.ToDateTime(item.In);
                    DateTime outTime = Convert.ToDateTime(item.Out);

                    if (item.LunchOut != null && item.LunchIn != null)
                    {
                        DateTime LOut = Convert.ToDateTime(item.LunchOut);
                        DateTime LIn = Convert.ToDateTime(item.LunchIn);

                        TimeSpan LunchTime = LIn.Subtract(LOut);

                        workTime = outTime.Subtract(inTime).Subtract(LunchTime);
                    }
                    else
                        workTime = outTime.Subtract(inTime);

                    minutes = minutes + workTime.TotalMinutes;

                    ViewBag.sid = item.SubmissionId;
                }

                TimeSpan spWorkMin = TimeSpan.FromMinutes(minutes);
                string workHours = string.Format("{0} Hours and {1} Minutes", (int)spWorkMin.TotalHours, spWorkMin.Minutes);
                ViewBag.TotalTime = workHours;

                Session["WeekStart"] = ws;

                //ViewBag.Message = "Showing entries for week ending: " + we.ToString("MM/dd/yyyy");
                ViewBag.CSS = "alert alert-info text-center";
                ViewBag.TimeCSS = "alert alert-success totalTime";

                var fte =
                 (from c in db.Users
                  where c.UserName == currUser
                  select new { c.FTE }).Single();

                double myFTE = Convert.ToDouble(fte.FTE);

                //Hide approval btn if user is not filtered
                if (UserDetails == null || UserDetails == "")
                {
                    ViewBag.showApprove = false;
                    //show submit button if its a user
                    if (!User.IsInRole("User"))
                        ViewBag.showSubmit = false;
                }
                else
                {
                    if (statList.Contains(1))
                    {
                        ViewBag.showSubmit = false;
                        ViewBag.showApprove = true;
                    }

                    if (statList.Contains(0))
                    {
                        ViewBag.showSubmit = true;
                        ViewBag.showApprove = false;
                    }
                }

                if (statList.Contains(0) || statList.Contains(4))
                {
                    ViewBag.showControls = true;
                    ViewBag.showAdd = true;
                    if (User.IsInRole("User"))
                        ViewBag.showSubmit = true;

                    if (myFTE < 100)
                    {
                        string myText = "Please submit your hours when you have entered all of your timesheet entries.";
                        ViewBag.SecondaryMessage = myText;
                        ViewBag.SecondaryCSS = "alert alert-success text-center";
                        ViewBag.TimeCSS = "alert alert-success totalTime";
                        ViewBag.showSubmit = true;
                    }
                    else
                    {
                        if (minutes > 2400)
                        {
                            ViewBag.SecondaryMessage = "Hours total more than 40.<br />Please enter any time exceptions (overtime or compensatory time) in Workday for approval.";
                            ViewBag.SecondaryCSS = "alert alert-warning text-center";
                            ViewBag.TimeCSS = "alert alert-warning totalTime";
                            ViewBag.showSubmit = true;
                        }
                        else if (minutes < 2400)
                        {
                            ViewBag.SecondaryMessage = "Hours must equal 40 or more in order to submit.";
                            ViewBag.SecondaryCSS = "alert alert-danger text-center";
                            ViewBag.TimeCSS = "alert alert-danger totalTime";
                            ViewBag.showSubmit = false;
                        }
                        else if (minutes == 2400)
                        {
                            ViewBag.SecondaryMessage = "Please submit your hours.";
                            ViewBag.SecondaryCSS = "alert alert-success text-center";
                            ViewBag.TimeCSS = "alert alert-success totalTime";
                            ViewBag.showSubmit = true;
                        }
                        else
                        {
                            ViewBag.TimeCSS = "alert alert-success totalTime";
                        }
                    }
                }
                else
                    ViewBag.showControls = false;
            }
            else if (UserDetails == null && !User.IsInRole("User"))
            {
                ViewBag.showAdd = true;
                ViewBag.Message = "Please filter by user to calculate hours and/or perform actions";
                ViewBag.CSS = "alert alert-warning text-center";
            }
            else
            {
                ViewBag.showAdd = true;
                ViewBag.Message = "No records found for week ending: " + we.ToString("MM/dd/yyyy");
                ViewBag.CSS = "alert alert-warning text-center";
            }

            ////if approved hide approve button
            //if (stat == 2)
            //    ViewBag.showApprove = false;
            ////if submitted hide submit button, show approve button
            //else if (stat == 1)
            //{
            //    ViewBag.showSubmit = false;
            //    ViewBag.showApprove = true;

            //    //Do not allow user to approve their own timesheet
            //    if (UserDetails != currUser)
            //    {
            //        if (UserDetails != null && (User.IsInRole("Admin") || User.IsInRole("Approver")))
            //            ViewBag.showApprove = true;
            //    }
            //}

            if ((UserDetails == null || UserDetails == "") && User.IsInRole("Admin"))
            {
                ViewBag.showSubmit = false;
                ViewBag.showAdd = false;
            }

            //if (UserDetails == null || UserDetails == "")
            //{
            //    ViewBag.showApprove = false;
            //    //show submit button if its a user
            //    if (!User.IsInRole("User"))
            //        ViewBag.showSubmit = false;
            //}

            //if (statList.Contains(0) || statList.Contains(4))
            //{
            //    ViewBag.showControls = true;
            //    ViewBag.showAdd = true;
            //    if (statList.Contains(4) && User.IsInRole("User"))
            //        ViewBag.showSubmit = true;
            //}
            //else
            //    ViewBag.showControls = false;

            Session["EndDate"] = we.ToString("MM/dd/yyyy");
            Session["CurrUser"] = currUser;

            return View("Index", records);
        }

        //public ActionResult PrevWeek()
        //{
        //    var Name = Session["Name"];
        //    var CurrUser = Session["CurrentUser"];
        //    Session.Clear();
        //    Session["Name"] = Name;
        //    Session["CurrentUser"] = CurrUser;

        //    Session["PrevWeek"] = true;
        //    return RedirectToAction("Index");
        //}

        public ActionResult PrevWeek()
        {
            DateTime curwk = new DateTime(2999, 1, 1);

            //Session.Remove("endDate");

            if (Session["endDate"] != null)
            {
                curwk = Convert.ToDateTime(Session["endDate"]);
            }
            else
            {
                TempData["Message"] = "Your session has expired. Please log back in.";
                return RedirectToAction("Index", "Home");
            }

            DateTime myEndDate = curwk;
            var endDate = myEndDate.AddDays(-7).ToString("M/dd/yyyy");

            Session["endDate"] = endDate;

            return RedirectToAction("Index");
        }

        public ActionResult Reset()
        {
            var Name = Session["Name"];
            var CurrUser = Session["CurrentUser"];
            Session.Clear();
            Session["Name"] = Name;
            Session["CurrentUser"] = CurrUser;
            return RedirectToAction("Index");
        }

        public ActionResult SendBack(string sid, string notes)
        {
            if (sid == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            //string weekEnding = Session["WeekEnd"].ToString();
            string weekEnding = Session["EndDate"].ToString();

            var records = (from a in db.Timesheet
                           where a.SubmissionId == sid
                           select a).ToList();

            string userName = records.FirstOrDefault().EmpID;

            string email = db.Users.Where(a => a.UserName == userName).FirstOrDefault().Email.ToString();

            if (email == "ps.mobile@nsc.edu")
                email = "george.markarian@nsc.edu";

            records.ForEach(a => a.StatusCode = 4);
            records.ForEach(a => a.Comments = a.Comments + " Send Back Notes: " + notes);

            db.SaveChanges();

            try
            {
                if (email != null)
                {
                    dynamic emailSubmitter = new Email("SentBack");
                    emailSubmitter.To = email;
                    emailSubmitter.Subject = "Timesheet Sent Back - Requires Attention";
                    emailSubmitter.SubmissionId = sid;
                    emailSubmitter.Notes = notes;
                    emailSubmitter.WeekEnding = weekEnding;
                    emailSubmitter.Send();
                }
            }
            catch (Exception ex)
            {
                ErrorSignal.FromCurrentContext().Raise(ex);
                //SendErrorEmail(ex.Message.ToString(), ex.InnerException.ToString());
            }

            //Session["Message"] = "Employee timesheet has been sent back to submitter for attention";
            //Session["CSS"] = "alert alert-success text-center";

            return RedirectToAction("Index");
        }

        public void Feedback(string name, string email, string body)
        {
            dynamic fb = new Email("Feedback");
            fb.To = "george.markarian@nsc.edu";
            fb.name = name;
            fb.email = email;
            fb.Subject = "Timesheet App Feedback";
            fb.body = body;
            fb.Send();

            //Session["Message"] = "Thank you for your Feedback!"
            //return RedirectToAction("Thanks", "Timesheet");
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

                //if (Session["PrevWeek"] != null)
                //{
                //    DateTime myEndDate = Convert.ToDateTime(endDate);
                //    endDate = myEndDate.AddDays(-7).ToString("M/dd/yyyy");
                //}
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

            //if (Session["PrevWeek"] != null)
            //{
            //    DateTime myEndDate = Convert.ToDateTime(endDate);
            //    endDate = myEndDate.AddDays(-7).ToString("M/dd/yyyy");
            //}

            return endDate;
        }

        public ActionResult SubmitHours()
        {
            var currUser = GetCurrentUser();

            var myws = DateTime.Now.AddDays(-6).ToString();
            var mywe = DateTime.Now.ToString();

            if (Session["WeekStart"] != null)
            {
                myws = Session["WeekStart"].ToString();
            }

            if (Session["EndDate"] != null)
            {
                mywe = Session["EndDate"].ToString();
            }

            //determine start of week
            DateTime ws = Convert.ToDateTime(myws);
            DateTime we = Convert.ToDateTime(mywe);

            var records = (from a in db.Timesheet
                           where a.Date >= ws && a.Date <= we
                           select a).OrderBy(a => a.Date).Where(a => a.EmpID == currUser).ToList();

            var SubmissionId = Guid.NewGuid().ToString();

            int recordCount = records.Count;

            //records.ForEach(a => a.SubmissionId = SubmissionId);
            //db.SaveChanges();

            records.ForEach(a => { a.StatusCode = 1; a.SubmissionId = SubmissionId; });
            db.SaveChanges();

            string realWE = DetermineDateEnding(mywe);

            ViewBag.Message = "Timesheet submitted successfully.";
            ViewBag.CSS = "alert alert-success text-center";

            var query1 = (from c in db.Users where c.UserName == currUser select new { c.Email, c.FirstName, c.LastName, c.Approver }).Single();

            //if (recordCount != 0)
            //{
            try
            {
                if (query1.Approver != null)
                {
                    dynamic email = new Email("Approve");
                    email.To = query1.Approver;
                    email.Subject = "Timesheet submitted for approval";
                    email.Body = query1.FirstName + " " + query1.LastName + "'s Timesheet for Week Ending " + realWE + " has been submitted for Approval";
                    email.Send();
                }
            }
            catch (Exception ex)
            {
                ErrorSignal.FromCurrentContext().Raise(ex);
                //SendErrorEmail(ex.Message.ToString(), ex.InnerException.ToString());
            }

            log.Info("Submittal Email notification sent to " + query1.FirstName + " " + query1.LastName + "'s approver: " + query1.Approver + " for week ending: " + realWE + " -- Id: " + SubmissionId);
            //}

            var result = db.Users.Select(a => a.UserName).ToList();

            if (User.IsInRole("Approver"))
                result = db.Users.Where(a => a.Approver == query1.Approver).Select(a => a.UserName).ToList();

            var users = db.Users.OrderBy(a => a.FirstName).ToList();
            List<SelectListItem> myUsers = new List<SelectListItem>();
            myUsers.Add(new SelectListItem() { Text = "--Filter by User--", Value = "" });
            foreach (var user in users)
            {
                if (result.Contains(user.UserName))
                    myUsers.Add(new SelectListItem() { Text = user.FirstName + " " + user.LastName, Value = user.UserName });
            }
            ViewBag.UserDetails = myUsers;

            Session.Clear();

            ViewBag.myEndDate = mywe;

            return View("Index", records);
        }

        private void SendErrorEmail(string exception, string details)
        {
            dynamic exceptionEmail = new Email("Exception");
            exceptionEmail.To = "george.markarian@nsc.edu";
            exceptionEmail.Subject = "Exception Captured";
            exceptionEmail.Body = "Message: " + exception + " Details: " + details;
            exceptionEmail.Send();
        }

        private string GetCurrentUser()
        {
            var currUser = User.Identity.Name;

            if (Session["CurrentUser"] != null)
            {
                currUser = Session["CurrentUser"].ToString();
            }

            return currUser;
        }

        public ActionResult ResetEntry(string sid)
        {
            DateTime EndDate = Convert.ToDateTime(Session["EndDate"]);
            string CurrUser = Session["CurrUser"].ToString();
            DateTime StartDate = EndDate.AddDays(-5);

            var records = (from a in db.Timesheet
                           where a.EmpID == CurrUser && a.Date >= StartDate && a.Date <= EndDate
                           select a).ToList();

            string submissionID = records[0].SubmissionId.ToString();

            var hoursRecords = (from a in db.Hours
                                where a.SubmissionId == submissionID
                                select a).ToList();

            if (hoursRecords.Count != 0)
            {
                Hours hours = db.Hours.Find(hoursRecords[0].HoursId);
                db.Hours.Remove(hours);
            }

            records.ForEach(a => a.StatusCode = 1);
            records.ForEach(a => a.SubmissionId = submissionID);
            db.SaveChanges();

            return RedirectToAction("Index", "Timesheet");
        }

        public ActionResult Approve(string SelectedUser, string sid, string time)
        {
            var currUser = GetCurrentUser();

            if (sid == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            string endDate = string.Empty;

            if (Session["EndDate"] == null)
            {
                DateTime someDay = DateTime.Today;
                var daysTillSat = (int)DayOfWeek.Saturday - (int)someDay.DayOfWeek;
                endDate = someDay.AddDays(daysTillSat).ToString("M/dd/yyyy");
            }
            else
                endDate = Session["EndDate"].ToString();

            var day = Convert.ToDateTime(endDate).DayOfWeek.ToString();
            if (day != "Saturday")
            {
                ViewBag.Message = "End of week must be a Saturday";
                ViewBag.CSS = "alert alert-warning text-center";
                return View("Index", db.Timesheet.OrderBy(a => a.Date).ToList());
            }

            DateTime ws = Convert.ToDateTime(endDate).AddDays(-6);
            DateTime we = Convert.ToDateTime(endDate);

            var records = (from a in db.Timesheet
                           where a.Date >= ws && a.Date <= we
                           select a).OrderBy(a => a.Date).ToList();

            if (User.IsInRole("Approver") || User.IsInRole("Admin"))
            {
                var query1 = (from c in db.Users where c.UserName == currUser select new { c.Email }).Single();
                string approverEmail = query1.Email;
                var result = db.Users.Select(a => a.UserName).ToList();

                if (User.IsInRole("Approver"))
                    result = db.Users.Where(a => a.Approver == approverEmail).Select(a => a.UserName).ToList();

                var users = db.Users.OrderBy(a => a.FirstName).ToList();
                List<SelectListItem> myUsers = new List<SelectListItem>();
                myUsers.Add(new SelectListItem() { Text = "--Filter by User--", Value = "" });
                foreach (var user in users)
                {
                    if (result.Contains(user.UserName))
                        myUsers.Add(new SelectListItem() { Text = user.FirstName + " " + user.LastName, Value = user.UserName });
                }
                ViewBag.UserDetails = myUsers;
            }

            if (SelectedUser != null && SelectedUser != "")
                records = records.Where(a => a.EmpID == SelectedUser).ToList();
            else if (!User.IsInRole("Admin"))
                records = records.Where(a => a.EmpID == currUser).ToList();

            if (sid != "123")
            {
                records = db.Timesheet.Where(a => a.SubmissionId == sid).ToList();
            }

            records.ForEach(a => a.StatusCode = 2);

            try
            {
                var item = (from e in db.Timesheet where e.SubmissionId == sid select new { e.Id }).FirstOrDefault();
                DateTime now = DateTime.Now;
                var hours = new Hours { EventsId = item.Id, SubmissionId = sid, HoursWorked = time, DateApproved = now, WeekEnding = we.ToString("M/d/yyyy") };
                db.Hours.Add(hours);
                db.SaveChanges();
            }
            catch (DbEntityValidationException ex)
            {
                // Retrieve the error messages as a list of strings.
                var errorMessages = ex.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => x.ErrorMessage);

                // Join the list to a single string.
                var fullErrorMessage = string.Join("; ", errorMessages);

                // Combine the original exception message with the new one.
                var exceptionMessage = string.Concat(ex.Message, " The validation errors are: ", fullErrorMessage);

                ErrorSignal.FromCurrentContext().Raise(ex);

                // Throw a new DbEntityValidationException with the improved exception message.
                //throw new DbEntityValidationException(exceptionMessage, ex.EntityValidationErrors);
            }

            //Email User status of approval begin
            string userName = records.FirstOrDefault().EmpID;

            var query =
                 (from c in db.Users
                  where c.UserName == userName
                  select new { c.Email, c.FirstName, c.LastName }).Single();

            string submitterEmail = query.Email;

            if (submitterEmail == "ps.mobile@nsc.edu")
                submitterEmail = "george.markarian@nsc.edu";

            try
            {
                if (submitterEmail != null)
                {
                    dynamic email = new Email("Approve");
                    email.To = submitterEmail;
                    email.Subject = "Timesheet approved";
                    email.Body = "Hello, " + query.FirstName + " " + query.LastName + ". Your Timesheet has been Approved for Week Ending " + we.ToString("M/dd/yyyy");
                    email.Send();
                }
            }
            catch (Exception ex)
            {
                ErrorSignal.FromCurrentContext().Raise(ex);
            }
            //Email End

            log.Info("Approval Email sent to " + submitterEmail + " for week ending: " + we.ToString("M/dd/yyyy") + " -- Id: " + sid);

            ViewBag.Message = "Employee timesheet has been approved successfully.";
            ViewBag.CSS = "alert alert-success text-center";
            ViewBag.SubmissionId = sid;

            ViewBag.myEndDate = we;

            return View("Index", records);
        }

        // GET: Timesheet/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Timesheet timesheet = db.Timesheet.Find(id);
            if (timesheet == null)
            {
                return HttpNotFound();
            }
            return View(timesheet);
        }

        // GET: Timesheet/Create

        public ActionResult jquery()
        {
            return View();
        }

        public ActionResult Create()
        {
            if (Session["CurrentUser"] != null)
            {
                string[] ADInfo = Functions.ADInfo(Session["CurrentUser"].ToString());
                ViewBag.OnBehalfOf = ADInfo[1].ToString() + " " + ADInfo[2].ToString();
            }

            return View();
        }

        // POST: Timesheet/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,EmpID,Date,In,Out,LunchOut,LunchIn,Type,Comments,OtherType")] Timesheet timesheet)
        {
            var currUser = GetCurrentUser();

            string[] ADInfo = Functions.ADInfo(currUser);

            if (ADInfo == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.NoContent);
            }

            //Rounding Rules
            string ActualIn = ReturnRounding(timesheet.In);
            string ActualOut = ReturnRounding(timesheet.Out);

            DateTime dtIn = Convert.ToDateTime(ActualIn);
            DateTime dtOut = Convert.ToDateTime(ActualOut);

            string ActualLOut = string.Empty;
            string ActualLIn = string.Empty;

            if (timesheet.LunchIn != null && timesheet.LunchOut != null)
            {
                ActualLOut = ReturnRounding(timesheet.LunchOut);
                ActualLIn = ReturnRounding(timesheet.LunchIn);

                DateTime LIn = Convert.ToDateTime(ActualLIn);
                DateTime LOut = Convert.ToDateTime(ActualLOut);
            }

            if ((timesheet.In != null && timesheet.Out != null) && timesheet.Type.ToString() == "Select")
            {
                ViewBag.Message = "Please select your timesheet entry type from the dropdown";
                ViewBag.CSS = "alert alert-danger text-center";
                return View();
            }

            if ((timesheet.LunchIn != null && timesheet.LunchOut != null) && timesheet.OtherType.ToString() == "Select")
            {
                ViewBag.Message = "Please select your timesheet entry type from the dropdown";
                ViewBag.CSS = "alert alert-danger text-center";
                return View();
            }

            if (dtOut < dtIn)
            {
                ViewBag.Message = "Time out must be greater than time in. Please check your input.";
                ViewBag.CSS = "alert alert-danger text-center";
                return View();
            }

            if (ModelState.IsValid)
            {
                timesheet.FirstName = ADInfo[1].ToString();
                timesheet.LastName = ADInfo[2].ToString();
                timesheet.In = ActualIn;
                timesheet.Out = ActualOut;
                if (timesheet.LunchIn != null && timesheet.LunchOut != null)
                {
                    timesheet.LunchOut = ActualLOut;
                    timesheet.LunchIn = ActualLIn;
                }
                timesheet.EmpID = currUser;
                db.Timesheet.Add(timesheet);
                db.SaveChanges();

                //log.Info("Entry Added for " + ADInfo[1].ToString() + " " + ADInfo[2].ToString() + "; Date/Time: " + timesheet.Date.ToShortDateString() + " " + ActualIn + " - " + ActualOut);

                return RedirectToAction("Index");
            }
            return View(timesheet);
        }

        private string ReturnRounding(string Time)
        {
            DateTime MyTime = Convert.ToDateTime(Time);

            int NewOut = 0;
            var newHour = MyTime.Hour;
            bool hourChanging = false;
            string NewTime = string.Empty;

            if (MyTime.Minute <= 7)
                NewOut = 0;
            else if (MyTime.Minute <= 22)
                NewOut = 15;
            else if (MyTime.Minute <= 37)
                NewOut = 30;
            else if (MyTime.Minute <= 52)
                NewOut = 45;
            else if (MyTime.Minute <= 59)
            {
                newHour = newHour + 1;
                hourChanging = true;
            }

            if (hourChanging)
                NewTime = MyTime.Date.Add(new TimeSpan(newHour, NewOut, 0)).ToShortTimeString();
            else
                NewTime = MyTime.Date.Add(new TimeSpan(MyTime.Hour, NewOut, 0)).ToShortTimeString();

            return NewTime;
        }

        // GET: Timesheet/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Timesheet timesheet = db.Timesheet.Find(id);
            if (timesheet == null)
            {
                return HttpNotFound();
            }
            return View(timesheet);
        }

        // POST: Timesheet/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,EmpID,FirstName,LastName,Date,In,Out,Type,Comments,LunchOut,LunchIn,OtherType")] Timesheet timesheet)
        {
            if (ModelState.IsValid)
            {
                db.Entry(timesheet).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(timesheet);
        }

        // GET: Timesheet/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Timesheet timesheet = db.Timesheet.Find(id);
            if (timesheet == null)
            {
                return HttpNotFound();
            }
            return View(timesheet);
        }

        // POST: Timesheet/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Timesheet timesheet = db.Timesheet.Find(id);
            db.Timesheet.Remove(timesheet);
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