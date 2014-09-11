using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for the Classification model
    /// </summary>
    public class ClassificationRepository : EntityFrameworkRepositoryBase<Classification, int>, IClassificationRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionStringName">Name of the connection string in the config file</param>
        public ClassificationRepository(string connectionStringName)
            : base(connectionStringName) { }
    }
}
