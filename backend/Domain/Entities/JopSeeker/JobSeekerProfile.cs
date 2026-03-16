using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Domain.Entities.JopSeeker
{
    public class JobSeekerProfile
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; }

        public Guid JobSeekerMainInfoId { get; set; }
        public JobSeekerMainInfo JobSeekerMainInfo { get; set; }
        public IEnumerable<Publication> Publications { get; set; }
        public IEnumerable<Skill> Skills { get; set; }
        public IEnumerable<Recommendation> Recommendations { get; set; }
        public IEnumerable<Resume> Resumes { get; set; }
        public IEnumerable<Certification> Certifications { get; set; }
    }
}
