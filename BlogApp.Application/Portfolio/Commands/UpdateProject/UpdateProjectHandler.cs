using BlogApp.Application.Common.Interfaces;
using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Commands.UpdateProject
{
    public class UpdateProjectHandler : IRequestHandler<UpdateProjectCommand, ProjectDto>
    {
        private readonly IUnitOfWork _uow;
        public UpdateProjectHandler(IUnitOfWork uow) => _uow = uow;

        public async Task<ProjectDto> Handle(UpdateProjectCommand request, CancellationToken ct)
        {
            var project = await _uow.Projects.GetByIdAsync(request.Id, ct)
                ?? throw new KeyNotFoundException("Project not found.");

            project.Title = request.Title;
            project.Description = request.Description;
            project.ShortDescription = request.ShortDescription;
            project.ImageUrl = request.ImageUrl;
            project.LiveUrl = request.LiveUrl;
            project.GithubUrl = request.GithubUrl;
            project.Tags = JsonSerializer.Serialize(request.Tags);
            project.IsFeatured = request.IsFeatured;
            project.SortOrder = request.SortOrder;

            _uow.Projects.Update(project);
            await _uow.SaveChangesAsync(ct);

            return new ProjectDto
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                ShortDescription = project.ShortDescription,
                ImageUrl = project.ImageUrl,
                LiveUrl = project.LiveUrl,
                GithubUrl = project.GithubUrl,
                Tags = request.Tags,
                IsFeatured = project.IsFeatured,
                SortOrder = project.SortOrder
            };
        }
    }
}
