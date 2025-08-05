using System;
using System.ComponentModel.DataAnnotations;

namespace NSCTimesheet.ViewModels
{
    public class EventVM
    {
        [Key]
        public int EventsId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public DateTime Start { get; set; }

        public string Description { get; set; }

        public bool IsAllDay { get; set; }

        public string EmpID { get; set; }

        public int EventType { get; set; }

        public int StatusCode { get; set; }

        public string SubmissionId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }
    }
}