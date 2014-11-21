using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional functionality that repository must implement over a <see cref="IBasicRepository"/>
    /// </summary>
    public interface INatoRankTitleRepository : IBasicRepository<NatoRankTitle, int> { }
}
