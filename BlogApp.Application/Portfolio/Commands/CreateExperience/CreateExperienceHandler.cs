using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Portfolio.DTOs;
using BlogApp.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.CreateExperience
{
    public class CreateExperienceHandler : IRequestHandler<CreateExperienceCommand, ExperienceDto>
    {
        private readonly IUnitOfWork _uow;
        public CreateExperienceHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<ExperienceDto> Handle(CreateExperienceCommand request, CancellationToken ct)
        {
            var exp = new Experience
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Company = request.Company,
                CompanyUrl = request.CompanyUrl,
                Period = request.Period,
                Location = request.Location,
                Description = JsonSerializer.Serialize(request.Bullets),
                IsCurrent = request.IsCurrent,
                SortOrder = request.SortOrder
            };

            await _uow.Experiences.AddAsync(exp, ct);
            await _uow.SaveChangesAsync(ct);

            return new ExperienceDto
            {
                Id = exp.Id,
                Title = exp.Title,
                Company = exp.Company,
                CompanyUrl = exp.CompanyUrl,
                Period = exp.Period,
                Location = exp.Location,
                Bullets = request.Bullets,
                IsCurrent = exp.IsCurrent,
                SortOrder = exp.SortOrder
            };
        }
    }
}
