using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    public interface IReleasabilityService : IBaseDbEntityService<Releasability>
    {
        IQueryable<Releasability> GetSelectableReleasabilities();
    }
}