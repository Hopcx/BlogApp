using BlogApp.Application.Posts.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Queries.GetPostBySlug
{
    public record GetPostBySlugQuery(string Slug) : IRequest<PostDto>;
}
