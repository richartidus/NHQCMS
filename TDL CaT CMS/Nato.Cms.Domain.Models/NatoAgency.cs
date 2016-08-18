using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a NATO agency.
    /// </summary>
    public class NatoAgency : DataStoreEntityBase
    {
        /// <summary>
        /// Maximum length allowed for <see cref="Name"/>.
        /// </summary>
        public const int NameMaxLength = 60;

        /// <summary>
        /// Regular expression to validate <see cref="NatoWorkingStructureEntity.Name"/>.
        /// </summary>
        public const string NameCharactersRegex = "^[a-zA-Z1-9-& ]+$";

        /// <summary>
        /// Variable behind <see cref="SeniorNatoBody"/> property.
        /// </summary>
        private NatoBody _seniorNatoBody;

        /// <summary>
        /// Member variable for the <see cref="Name"/> property.
        /// </summary>
        private string _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoAgency"/> class.
        /// </summary>
        /// <param name="name">Name for the agency.</param>
        /// <param name="seniorNatoBody">The <see cref="NatoBody"/> the agency belongs to.</param>
        /// <param name="id">Database ID for the agency.</param>
        public NatoAgency(string name, NatoBody seniorNatoBody, int id = default(int))
            : base(id)
        {
            SeniorNatoBody = seniorNatoBody;
            if (!string.IsNullOrEmpty(name))
            {
                Name = name;
            }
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
        /// Gets or sets the full name of the entity.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                value = value.Trim();

                if (NameContainsIllegalCharacters(value, NameValidRegex))
                {
                    throw new ArgumentException(nameof(Name));
                }

                _name = value;
            }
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
        /// Gets the regex to check for a valid <see cref="NatoAgency.Name"/>.
        /// </summary>
        public string NameValidRegex => NameCharactersRegex;

        /// <summary>
        /// Gets the <see cref="Name"/> of the entity.
        /// </summary>
        /// <returns><see cref="Name"/> of the structure entity.</returns>
        public override string ToString()
        {
            return Name;
        }

        /// <summary>
        /// Checks that <see cref="Name"/> doesn't contain invalid characters.
        /// </summary>
        /// <param name="name">Name to check.</param>
        /// <param name="nameRegex">Regex to use to validate the name.</param>
        /// <returns>Result of test.</returns>
        private static bool NameContainsIllegalCharacters(string name, string nameRegex)
        {
            var regEx = new Regex(nameRegex);
            return regEx.IsMatch(name) == false;
        }
    }
}
