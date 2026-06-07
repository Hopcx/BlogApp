using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Portfolio.DTOs;
using BlogApp.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.CreateSkill
{
    public class CreateSkillHandler : IRequestHandler<CreateSkillCommand, SkillDto>
    {
        private readonly IUnitOfWork _uow;
        public CreateSkillHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<SkillDto> Handle(CreateSkillCommand request, CancellationToken ct)
        {
            var skill = new Skill
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                IconUrl = request.IconUrl,
                Category = request.Category,
                SortOrder = request.SortOrder
            };

            await _uow.Skills.AddAsync(skill, ct);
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
