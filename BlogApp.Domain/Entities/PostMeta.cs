using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Entities
{
    public class PostMeta
    {
        public Guid Id { get; set; }
        public string MetaKey { get; set; } = string.Empty;
        public string? MetaValue { get; set; }

        // FK
        public Guid PostId { get; set; }

        // Navigation
        public Post Post { get; set; } = null!;
    }
}
