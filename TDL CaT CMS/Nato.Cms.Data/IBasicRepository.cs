using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Base interface for repository
    /// </summary>
    public interface IBasicRepository : IDisposable
    {
        DbContextTransaction BeginTransaction();
    }
}
