using BlogApp.Application.Posts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Queries.GetPosts
{
    public record GetPostsQuery(
        int Page = 1, 
        int PageSize = 10,
        string? Status = null,
        string? Search = null,       
        Guid? CategoryId = null,     
        string? Tag = null,
         Guid? AuthorId = null
     ) : IRequest<PagedResult<PostDto>>;

    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public int Total { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
    }
}
