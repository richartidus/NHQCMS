using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Interfaces
{
    /// <summary>
    /// Used on the Agenda and Record of Meeting. Ensures that the Position is referenced the same
    /// across all the models and is used with the Generic method that figures out the next position for the 
    /// given item.
    /// </summary>
    public interface IAgendaModel
    {
        int Position { get; set; }
    }
}
