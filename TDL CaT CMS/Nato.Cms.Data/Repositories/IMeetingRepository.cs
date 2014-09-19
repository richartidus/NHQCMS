using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Additional functionality that a meeting repository requires
    /// </summary>
    public interface IMeetingRepository:IBasicRepository<Meeting,int>
    {

    }
}
