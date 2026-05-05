using BlogApp.Application.Comments.DTOs;
using BlogApp.Application.Common.Interfaces;
using BlogApp.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Comments.Commands.AddComment
{
    public class AddCommentHandler : IRequestHandler<AddCommentCommand, CommentDto>
    {
        private readonly IUnitOfWork _uow;

        public AddCommentHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<CommentDto> Handle(AddCommentCommand request, CancellationToken ct)
        {
            // Validate post tồn tại
            var post = await _uow.Posts.GetByIdAsync(request.PostId, ct)
                ?? throw new Exception("Post not found.");

            // Validate parent comment 
            if (request.ParentId.HasValue)
            {
                var parent = await _uow.Comments.GetByIdAsync(request.ParentId.Value, ct)
                    ?? throw new Exception("Parent comment not found.");

                // Chỉ cho phép reply 1 cấp (parent phải là root comment)
                if (parent.ParentId.HasValue)
                    throw new Exception("Cannot reply to a reply.");
            }

            var comment = new PostComment
            {
                Id = Guid.NewGuid(),
                PostId = request.PostId,
                AuthorId = request.AuthorId,
                Content = request.Content,
                ParentId = request.ParentId,
                IsApproved = true
            };

            await _uow.Comments.AddAsync(comment, ct);
            await _uow.SaveChangesAsync(ct);

            var author = await _uow.Users.GetByIdAsync(request.AuthorId, ct);

            return new CommentDto
            {
                Id = comment.Id,
                Content = comment.Content,
                IsApproved = comment.IsApproved,
                CreatedAt = comment.CreatedAt,
                ParentId = comment.ParentId,
                Author = new AuthorCommentDto
                {
                    Id = author!.Id,
                    Username = author.Username,
                    DisplayName = author.DisplayName,
                    AvatarUrl = author.AvatarUrl
                }
            };
        }
    }
}
