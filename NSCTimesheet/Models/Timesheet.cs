using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace NSCToday.Models
{
    public class Timesheet
    {
        public int Id { get; set; }

        public string EmpID { get; set; }

        [Display(Name = "Date Worked")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:MM/dd/yyyy}")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [RegularExpression(@"([1-9]|1[0-2]):[0-5][0-9] (AM|PM|am|pm)", ErrorMessage = "Correct time format: 1:00 AM")]
        //[RegularExpression(@"^[0-9]{1,4}?$|^[G][0-9]{4}(a|p)?$", ErrorMessage = "Correct time format: 8a or 8p")]
        [Required]
        [Display(Name = "In")]
        public string In { get; set; }

        [RegularExpression(@"([1-9]|1[0-2]):[0-5][0-9] (AM|PM|am|pm)", ErrorMessage = "Correct time format: 1:00 PM")]
        [Display(Name = "Out")]
        public string LunchOut { get; set; }

        [RegularExpression(@"([1-9]|1[0-2]):[0-5][0-9] (AM|PM|am|pm)", ErrorMessage = "Correct time format: 1:00 AM")]
        [Display(Name = "In")]
        public string LunchIn { get; set; }

        [RegularExpression(@"([1-9]|1[0-2]):[0-5][0-9] (AM|PM|am|pm)", ErrorMessage = "Correct time format: 1:00 PM")]
        [Required]
        [Display(Name = "Out")]
        public string Out { get; set; }

        public enum EventTypes
        {
            [Display(Name = "--Please Select--")]
            Select,
            [Display(Name = "Time Worked")]
            TimeWorked,
            Annual,
            Sick,
            Holiday,
            [Display(Name = "Comp Time Used")]
            Comp,
            LWOP,
            [Display(Name = "Civil Leave")]
            CivilLeave,
            [Display(Name = "CB only - Personal Leave")]
            CBOnly,
            [Display(Name = "Campus Closure")]
            CampusClosure,
            [Display(Name = "Comp Time Holiday Worked")]
            CompTimeHolidayWorked
        }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        //[Range(1, int.MaxValue, ErrorMessage = "Please select a type")]
        [Required]
        public EventTypes Type { get; set; }
        
        [Display(Name = "Type")]
        //[RequiredIf("LunchIn == null", ErrorMessage = "Type is required if secondary in out is filled in")]
        //[Range(1, int.MaxValue, ErrorMessage = "Please select a type")]
        public EventTypes OtherType { get; set; }

        public string Comments { get; set; }

        public int StatusCode { get; set; }

        public string SubmissionId { get; set; }
    }

    public class MyValidateTime : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            DateTime dt;
            if (DateTime.TryParseExact((string)value, new[] { "hh:mm tt", "h:mm tt" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return ValidationResult.Success;
            else
                return new ValidationResult("Correct time formats: 01:00 AM or 1:00 AM");
        }
    }
}