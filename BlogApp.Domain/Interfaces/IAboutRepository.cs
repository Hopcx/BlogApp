using BlogApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogApp.Domain.Interfaces
{
    public interface IAboutRepository
    {
        Task<AboutInfo?> GetAsync(CancellationToken ct = default);
        Task UpsertAsync(AboutInfo info, CancellationToken ct = default);
    }
}
