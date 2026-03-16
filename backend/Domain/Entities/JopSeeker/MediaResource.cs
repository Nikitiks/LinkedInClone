using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.JopSeeker
{
    public class MediaResource
    {
        public Guid Id { get; set; }
        public string Url { get; set; }
        public string Type { get; set; }
        public DateTime UploadedAt { get; set; }
        public Guid UserId { get; set; }
    }
}
