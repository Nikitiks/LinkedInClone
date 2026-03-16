using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.JopSeeker
{
    public class JobSeekerMainInfo
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }
        public string Title { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Location { get; set; }
        public string? Contact { get; set; }
        public IEnumerable<string> Positions { get; set; }
        public IEnumerable<MediaResource> MediaResources { get; set; }
    }
}
