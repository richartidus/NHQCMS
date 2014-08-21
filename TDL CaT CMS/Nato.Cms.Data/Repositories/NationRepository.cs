using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Repository for Nation Entity
    /// </summary>
    public class NationRepository:EntityFrameworkRepositoryBase<Nation>
    {
    }
}
