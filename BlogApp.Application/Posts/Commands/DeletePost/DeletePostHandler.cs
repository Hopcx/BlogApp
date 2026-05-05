using BlogApp.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Posts.Commands.DeletePost
{
    public class DeletePostHandler : IRequestHandler<DeletePostCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public DeletePostHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<bool> Handle(DeletePostCommand request, CancellationToken ct)
        {
            var post = await _uow.Posts.GetByIdAsync(request.Id, ct)
                ?? throw new Exception("Post not found.");

            _uow.Posts.Delete(post);
            await _uow.SaveChangesAsync(ct);
            return true;
        }
    }
}
