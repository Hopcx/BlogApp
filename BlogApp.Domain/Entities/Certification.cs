using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Entities
{
    public class Certification
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Issuer { get; set; }
        public string? ImageUrl { get; set; }
        public string? CertUrl { get; set; }
        public DateTime IssuedAt { get; set; }
        public int SortOrder { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
