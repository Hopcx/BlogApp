using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Entities
{
    public class PostTag
    {
        public Guid PostId { get; set; }
        public Guid TagId { get; set; }

        // Navigation
        public Post Post { get; set; } = null!;
        public Tag Tag { get; set; } = null!;
    }
}
