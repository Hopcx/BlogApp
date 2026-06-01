using BlogApp.Application.Portfolio.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Application.Portfolio.Queries
{
    public record GetPortfolioQuery : IRequest<PortfolioDto>;

    public class PortfolioDto
    {
        public AboutInfoDto? About { get; set; }
        public List<ProjectDto> Projects { get; set; } = new();
        public List<ExperienceDto> Experiences { get; set; } = new();
        public List<SkillDto> Skills { get; set; } = new();
        public List<string> SkillCategories { get; set; } = new();
        public List<CertificationDto> Certifications { get; set; } = new();
        public List<ReviewDto> Reviews { get; set; } = new();
    }
}
