using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeManagement.Models;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        [Required]
        public int EmployeeID { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public string Name { get; set; } = "";
        [Required]
        public string Phone { get; set; } = "";
        [Required]
        public string Gender { get; set; } = "";
        [Required]
        public string Email { get; set; } = "";
        [Required]
        public string Role { get; set; } = "";
        [Required]
        public string? Address { get; set; }
        [Required]
        public DateTime DOB { get; set; }
        [Required]
        public decimal? Salary { get; set; }
       // public string CreatedDate { get; set; }
    }
}


 