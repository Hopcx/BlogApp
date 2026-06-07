using BlogApp.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.DeleteProject
{
    public class DeleteProjectHandler : IRequestHandler<DeleteProjectCommand, bool>
    {
        private readonly IUnitOfWork _uow;
        public DeleteProjectHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<bool> Handle(DeleteProjectCommand request, CancellationToken ct)
        {
            var project = await _uow.Projects.GetByIdAsync(request.Id, ct)
                ?? throw new KeyNotFoundException("Project not found.");

            _uow.Projects.Delete(project);
            await _uow.SaveChangesAsync(ct);
            return true;
        }
    }
}
