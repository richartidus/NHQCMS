using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Meeting repository 
    /// </summary>
    public class MeetingRepository:EntityFrameworkRepositoryBase<Meeting,int>,IMeetingRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="context">Context</param>
        public MeetingRepository(CmsDbContext context) : base(context) { }

    }
}
