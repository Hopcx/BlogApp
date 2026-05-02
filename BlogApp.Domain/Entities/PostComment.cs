using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Entities
{
    public class PostComment
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // FK
        public Guid PostId { get; set; }
        public Guid AuthorId { get; set; }
        public Guid? ParentId { get; set; } // tree comment

        // Navigation
        public Post Post { get; set; } = null!;
        public User Author { get; set; } = null!;
        public PostComment? Parent { get; set; }
        public ICollection<PostComment> Replies { get; set; } = new List<PostComment>();
    }
}
