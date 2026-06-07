using BlogApp.Application.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.DeleteSkill
{
    public class DeleteSkillHandler : IRequestHandler<DeleteSkillCommand, bool>
    {
        private readonly IUnitOfWork _uow;
        public DeleteSkillHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<bool> Handle(DeleteSkillCommand request, CancellationToken ct)
        {
            var skill = await _uow.Skills.GetByIdAsync(request.Id, ct)
                ?? throw new KeyNotFoundException("Skill not found.");
            _uow.Skills.Delete(skill);
            await _uow.SaveChangesAsync(ct);
            return true;
        }
    }
}
