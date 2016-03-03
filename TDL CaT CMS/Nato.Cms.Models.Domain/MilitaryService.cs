using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a service for a military entity.
    /// </summary>
    public class MilitaryService : DataStoreEntityBase
    {

        /// <summary>
        /// Indicates the maximum length for the <see cref="MilitaryService.Abbreviation"/> property.
        /// </summary>
        public const int MaximumAbbreviationLength = 2;

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryService"/> class.
        /// </summary>
        /// <param name="id">Id of the military service.</param>
        public MilitaryService(int id = 0)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryService"/> class.
        /// </summary>
        /// <remarks>Required by Entity Framework.</remarks>
        protected MilitaryService()
        {
        }

        /// <summary>
        /// Gets or sets the name of the service.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the abbreviation of the service.
        /// </summary>
        public string Abbreviation { get; set; }
    }
}
