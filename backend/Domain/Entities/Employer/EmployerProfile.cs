using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Employer
{
    public class EmployerProfile
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }

        public string CompanyName { get; set; }
    }
}
