using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional interface required that a Nato Agency repository must implement
    /// </summary>
    public interface INatoAgencyRepository: IBasicRepository<NatoAgency, int> { }
  
}
