using System;
using System.ComponentModel.DataAnnotations;

namespace NSCToday.Models
{
    public class Hours
    {
        [Key]
        public int HoursId { get; set; }

        public int EventsId { get; set; }

        public string SubmissionId { get; set; }

        public string HoursWorked { get; set; }

        public string WeekEnding { get; set; }

        public DateTime DateApproved { get; set; }
    }
}