using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the NatoRankTitle model
    /// </summary>
    public class NatoRankTitleRepository : EntityFrameworkRepositoryBase<NatoRankTitle, int>, INatoRankTitleRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionStringName">Name of the connection string in the config file</param>
        public NatoRankTitleRepository(CmsDbContext dbContext) : base(dbContext) { }
    }
}
