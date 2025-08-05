using System;
using System.ComponentModel.DataAnnotations;

namespace NSCTimesheet.ViewModels
{
    public class HoursVM
    {
        [Key]
        public int HoursId { get; set; }

        public int EventsId { get; set; }

        public string SubmissionId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string HoursWorked { get; set; }

        public string EmpID { get; set; }

        public string WeekEnding { get; set; }

        public string In { get; set; }

        public string Out { get; set; }

        public DateTime Start { get; set; }

        public DateTime DateApproved { get; set; }

        public string Approver { get; set; }
    }
}