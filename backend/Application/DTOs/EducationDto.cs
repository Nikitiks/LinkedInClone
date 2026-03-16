using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class EducationDto
    {
        public string Title { get; set; }
        /// <summary>
        /// $"{education.StartDate:MMM yyyy} - {education.EndDate:MMM yyyy}"
        /// </summary>
        public string Period { get; set; }
        public string? ImageUrl { get; set; }
    }
}
