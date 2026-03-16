using Domain.Entities;
using Domain.Entities.JopSeeker;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public class ApplicationContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public DbSet<JobSeekerProfile> ProfilesSettings { get; set; }
        public ApplicationContext(DbContextOptions<ApplicationContext> options): base(options)
        {
            
        }

    }
}
