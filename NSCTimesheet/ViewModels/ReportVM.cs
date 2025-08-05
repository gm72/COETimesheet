using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NSCToday.ViewModels
{
    public class ReportVM
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int StatusCode { get; set; }

        public string EmpID { get; set; }
        
        public DateTime Date { get; set; }

        public string Approver { get; set; }
    }
}
