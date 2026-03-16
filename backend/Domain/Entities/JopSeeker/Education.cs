using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.JopSeeker
{
    public class Education
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }

        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? ImageUrl { get; set; }
    }
}
