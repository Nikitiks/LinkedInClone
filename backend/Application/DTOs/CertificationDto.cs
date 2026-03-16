using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class CertificationDto
    {
        public string Name { get; set; }
        public string Organization { get; set; }
        public DateTime DateOfIssue { get; set; }
        public DateTime ExpityDate { get; set; }
        public string AccreditationId { get; set; }
        public string OrganizationUrl { get; set; }
        public CertificationType Type { get; set; }
    }
}
