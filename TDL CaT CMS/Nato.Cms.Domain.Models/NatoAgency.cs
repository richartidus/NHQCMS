using System;
using System.Collections.Generic;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a NATO agency.
    /// </summary>
    public class NatoAgency : NatoWorkingStructureEntity
    {
        /// <summary>
        /// Regular expression to validate <see cref="NatoWorkingStructureEntity.Name"/>.
        /// </summary>
        public const string NameCharactersRegex = "^[a-zA-Z1-9-& ]+$";

        /// <summary>
        /// Variable behind <see cref="SeniorNatoBody"/> property.
        /// </summary>
        private NatoBody _seniorNatoBody;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgency"/> class.
        /// </summary>
        /// <param name="name">Name for the agency.</param>
        /// <param name="seniorNatoBody">The <see cref="NatoBody"/> the agency belongs to.</param>
        /// <param name="id">Database ID for the agency.</param>
        public NatoAgency(string name, NatoBody seniorNatoBody, int id = default(int))
            : base(name, id)
        {
            SeniorNatoBody = seniorNatoBody;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgency"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected NatoAgency()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="NatoBody"/> the agency is subordinate to.
        /// </summary>
        public virtual NatoBody SeniorNatoBody
        {
            get
            {
                return _seniorNatoBody;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(SeniorNatoBody));
                }

                _seniorNatoBody = value;
            }
        }

        /// <summary>
        /// Gets or sets the associated <see cref="OfficeSymbol"/>s.
        /// </summary>
        /// <remarks>
        /// Required for EF to solve the many to many to <see cref="OfficeSymbols"/>.
        /// </remarks>
        public virtual ICollection<OfficeSymbol> OfficeSymbols { get; set; }

        /// <summary>
        /// Gets the regex to check for a valid <see cref="NatoWorkingStructureEntity.Name"/>.
        /// </summary>
        protected override string NameValidRegex => NameCharactersRegex;
    }
}
