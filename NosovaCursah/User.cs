using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NosovaCursah
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int OrdersCount { get; set; }
        public decimal TotalSpent { get; set; }

        public string FullName => $"{FirstName} {LastName}";
    }
}