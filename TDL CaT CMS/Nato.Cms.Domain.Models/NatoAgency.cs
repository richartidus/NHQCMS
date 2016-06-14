using System;
using System.Collections.Generic;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a NATO agency within the domain
    /// </summary>
    public class NatoAgency : NatoWorkingStructureEntity
    {
        /// <summary>
        /// Regular expression to validate name
        /// </summary>
        public const string VALID_NAME_CHARACTERS_REGULAR_EXPRESSION = "^[a-zA-Z1-9-& ]+$";

        /// <summary>
        /// Variable behind <see cref="SeniorNatoBody"/> property
        /// </summary>
        private NatoBody m_seniorNatoBody;

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected NatoAgency()
            : this(string.Empty, null)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public NatoAgency(string name, NatoBody seniorNatoBody, int id = default(int))
            : base(name, VALID_NAME_CHARACTERS_REGULAR_EXPRESSION, id)
        {
            if (seniorNatoBody != null)
            {
                SeniorNatoBody = seniorNatoBody;
            }
        }

        /// <summary>
        /// The NATO body the agency is subordinate to
        /// </summary>
        public virtual NatoBody SeniorNatoBody
        {
            get
            {
                return m_seniorNatoBody;
            }

            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("SeniorNatoBody");
                }

                m_seniorNatoBody = value;
                SeniorNatoBodyId = SeniorNatoBody.Id;
            }
        }

        /// <summary>
        /// Used by EF for SeniorBodyProperty
        /// </summary>
        public int SeniorNatoBodyId { get; private set; }

        /// <summary>
        /// Gets or sets the associated <see cref="OfficeSymbol"/>s.
        /// </summary>
        public virtual ICollection<OfficeSymbol> OfficeSymbols { get; set; }
    }
}
