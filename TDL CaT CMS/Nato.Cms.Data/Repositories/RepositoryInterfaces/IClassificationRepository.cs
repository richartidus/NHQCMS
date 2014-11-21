using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional operations a nation repository must support over the <see cref="IBasicRepository"/>
    /// </summary>
    public interface IClassificationRepository : IBasicRepository<Classification, int> { }
}
