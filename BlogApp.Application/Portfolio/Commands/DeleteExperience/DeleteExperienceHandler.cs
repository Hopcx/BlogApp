using BlogApp.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.DeleteExperience
{
    public class DeleteExperienceHandler : IRequestHandler<DeleteExperienceCommand, bool>
    {
        private readonly IUnitOfWork _uow;
        public DeleteExperienceHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<bool> Handle(DeleteExperienceCommand request, CancellationToken ct)
        {
            var exp = await _uow.Experiences.GetByIdAsync(request.Id, ct)
                ?? throw new KeyNotFoundException("Experience not found.");
            _uow.Experiences.Delete(exp);
            await _uow.SaveChangesAsync(ct);
            return true;
        }
    }
}
