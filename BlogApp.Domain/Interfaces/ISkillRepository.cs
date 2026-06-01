using BlogApp.Domain.Common;
using BlogApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Interfaces
{
    public interface ISkillRepository : IBaseRepository<Skill>
    {
        Task<IEnumerable<Skill>> GetByCategoryAsync(string category, CancellationToken ct = default);
        Task<IEnumerable<Skill>> GetAllOrderedAsync(CancellationToken ct = default);
        Task<IEnumerable<string>> GetCategoriesAsync(CancellationToken ct = default);
    }
}
