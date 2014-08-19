using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for nations
    /// </summary>
    public class NationRepository:EntityFrameworkRepository<Nation,ushort>
    {

        /// <summary>
        /// Database context
        /// </summary>
        /// <param name="context">Context to the database</param>
        public NationRepository(DbContext context):base(context)
        {}

       
    }
}
