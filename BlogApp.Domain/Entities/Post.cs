using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Entities
{
    public class Post
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Excerpt { get; set; }
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = "Draft"; // "Draft" | "Published"
        public string? ThumbnailUrl { get; set; }
        public int ViewCount { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PublishedAt { get; set; }

        // FK
        public Guid AuthorId { get; set; }
        public Guid? ParentId { get; set; } // self-reference

        // Navigation
        public User Author { get; set; } = null!;
        public Post? Parent { get; set; }
        public ICollection<Post> Children { get; set; } = new List<Post>();
        public ICollection<PostComment> Comments { get; set; } = new List<PostComment>();
        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
        public ICollection<PostCategory> PostCategories { get; set; } = new List<PostCategory>();
        public ICollection<PostMeta> Metas { get; set; } = new List<PostMeta>();

    }
}
