using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.JopSeeker
{
    public class Recommendation
    {
        public Guid Id { get; set; }
        public Guid SenderId { get; set; }
        public User Sender { get; set; }
        public Guid RecipientId { get; set; }
        public User Recipient { get; set; }
        public string Text { get; set; }

    }
}
