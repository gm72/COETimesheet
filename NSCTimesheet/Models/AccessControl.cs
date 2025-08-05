using System.ComponentModel.DataAnnotations;

namespace NSCToday.Models
{
    public class AccessControl
    {
        [Key]
        public int AccessControlId { get; set; }

        [MaxLength(10)]
        [MinLength(1)]
        [RegularExpression("^[0-9]*$", ErrorMessage = "NSHE must be numeric & 10 digits")]
        public string Employee { get; set; }

        [MaxLength(10)]
        [MinLength(1)]
        [RegularExpression("^[0-9]*$", ErrorMessage = "NSHE must be numeric & 10 digits")]
        public string Manager { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }
    }
}