using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class User : IdentityUser<Guid>
    {
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    }
}
