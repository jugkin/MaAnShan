using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaAnShan
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeePassword { get; set; }
        public string EmployeeCount { get; set; }
        public string EmployeeWork { get; set; }
        public string EmployeeAddress { get; set; }
        public int RoleId { get; set; }
        [NotMapped]
        public string RoleName => ((RoleEnum)RoleId).ToString();

    }
}
