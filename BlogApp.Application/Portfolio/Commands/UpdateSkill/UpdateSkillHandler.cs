using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.UpdateSkill
{
    public class UpdateSkillHandler : IRequestHandler<UpdateSkillCommand, SkillDto>
    {
        private readonly IUnitOfWork _uow;
        public UpdateSkillHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<SkillDto> Handle(UpdateSkillCommand request, CancellationToken ct)
        {
            var skill = await _uow.Skills.GetByIdAsync(request.Id, ct)
                ?? throw new KeyNotFoundException("Skill not found.");

            skill.Name = request.Name;
            skill.IconUrl = request.IconUrl;
            skill.Category = request.Category;
            skill.SortOrder = request.SortOrder;

            _uow.Skills.Update(skill);
            await _uow.SaveChangesAsync(ct);

            return new SkillDto
            {
                Id = skill.Id,
                Name = skill.Name,
                IconUrl = skill.IconUrl,
                Category = skill.Category,
                SortOrder = skill.SortOrder
            };
        }
    }
}
