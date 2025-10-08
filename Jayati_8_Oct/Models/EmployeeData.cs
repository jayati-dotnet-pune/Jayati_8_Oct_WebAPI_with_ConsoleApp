using Jayati_8_Oct.Models;
using System.Collections.Generic;
using System.Linq;

namespace Jayati_8_Oct.Models
{
    public class EmployeeData 
    {
        public static List<Employee> Employees = new List<Employee>
        {
            new Employee { Id = 1, Name = "Jayati", Department = "IT", Mobile = 9876543210, Email = "jayati@gmail.com" },
            new Employee { Id = 2, Name = "Tarak", Department = "Design", Mobile = 9816945372, Email = "tarak@gmail.com" },
            new Employee { Id = 3, Name = "Utkarsha", Department = "Operations", Mobile = 8616945372, Email = "utkarsha@gmail.com" }
        };
    }
}

