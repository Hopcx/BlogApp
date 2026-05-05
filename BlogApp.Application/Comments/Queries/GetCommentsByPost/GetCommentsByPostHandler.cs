using BlogApp.Application.Comments.DTOs;
using BlogApp.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Comments.Queries.GetCommentsByPost
{
    public class GetCommentsByPostHandler : IRequestHandler<GetCommentsByPostQuery, List<CommentDto>>
    {
        private readonly IUnitOfWork _uow;

        public GetCommentsByPostHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<List<CommentDto>> Handle(GetCommentsByPostQuery request, CancellationToken ct)
        {
            var comments = await _uow.Comments.GetByPostIdAsync(request.PostId, ct);

            return comments.Select(c => new CommentDto
            {
                Id = c.Id,
                Content = c.Content,
                IsApproved = c.IsApproved,
                CreatedAt = c.CreatedAt,
                ParentId = c.ParentId,
                Author = new AuthorCommentDto
                {
                    Id = c.Author.Id,
                    Username = c.Author.Username,
                    DisplayName = c.Author.DisplayName,
                    AvatarUrl = c.Author.AvatarUrl
                },
                Replies = c.Replies.Select(r => new CommentDto
                {
                    Id = r.Id,
                    Content = r.Content,
                    IsApproved = r.IsApproved,
                    CreatedAt = r.CreatedAt,
                    ParentId = r.ParentId,
                    Author = new AuthorCommentDto
                    {
                        Id = r.Author.Id,
                        Username = r.Author.Username,
                        DisplayName = r.Author.DisplayName,
                        AvatarUrl = r.Author.AvatarUrl
                    }
                }).ToList()
            }).ToList();
        }
    }
}
