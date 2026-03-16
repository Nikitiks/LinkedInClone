using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Application.DTOs
{
    public class JobSeekerMainInfoDto
    {
        public string Title { get; set; }
        public string LastJobPlace { get; set; }
        public IEnumerable<string> Positions { get; set; }
    }
}
