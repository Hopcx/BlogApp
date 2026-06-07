using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.UpdateExperience
{
    public class UpdateExperienceHandler : IRequestHandler<UpdateExperienceCommand, ExperienceDto>
    {
        private readonly IUnitOfWork _uow;
        public UpdateExperienceHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<ExperienceDto> Handle(UpdateExperienceCommand request, CancellationToken ct)
        {
            var exp = await _uow.Experiences.GetByIdAsync(request.Id, ct)
                ?? throw new KeyNotFoundException("Experience not found.");

            exp.Title = request.Title;
            exp.Company = request.Company;
            exp.CompanyUrl = request.CompanyUrl;
            exp.Period = request.Period;
            exp.Location = request.Location;
            exp.Description = JsonSerializer.Serialize(request.Bullets);
            exp.IsCurrent = request.IsCurrent;
            exp.SortOrder = request.SortOrder;

            _uow.Experiences.Update(exp);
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
