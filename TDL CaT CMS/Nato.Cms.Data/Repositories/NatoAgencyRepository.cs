using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Nato Agency repository
    /// </summary>
    public class NatoAgencyRepository:EntityFrameworkRepositoryBase<NatoAgency,int>,INatoAgencyRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">context</param>
        public NatoAgencyRepository(CmsDbContext dbContext) : base(dbContext)
        {
        }
    }
}
