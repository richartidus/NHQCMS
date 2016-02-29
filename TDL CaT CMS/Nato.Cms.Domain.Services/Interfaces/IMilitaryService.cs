using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Domain.Services.Interfaces
{
    /// <summary>
    /// Interface for a Military Service.
    /// </summary>
    public interface IMilitaryService
    {
        /// <summary>
        /// Gets or sets the unique identifier for the military service.
        /// </summary>
        int Id { get; set; }

        /// <summary>
        /// Gets or sets the name for the military service.
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation for the military service.
        /// </summary>
        string Abbreviation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the military service is archived.
        /// </summary>
        bool Archived { get; set; }
    }
}
