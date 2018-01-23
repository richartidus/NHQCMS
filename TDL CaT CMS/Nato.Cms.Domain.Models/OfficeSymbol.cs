using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a NATO Office Symbol.
    /// </summary>
    /// <remarks>A NATO user must have an office symbol.</remarks>
    public class OfficeSymbol : DataStoreEntityBase
    {
        /// <summary>
        /// Maximum length for <see cref="Name"/>.
        /// </summary>
        public const int NameMaxLength = 25;

        /// <summary>
        /// Member variable for the <see cref="Name"/> property.
        /// </summary>
        private string _name;

        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbol"/> class.
        /// </summary>
        /// <param name="name">The name of the office.</param>
        /// <param name="id">Database ID for the office.</param>
        public OfficeSymbol(string name, int id = 0)
            : base(id)
        {
            Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbol"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework.</remarks>
        protected OfficeSymbol()
        {
        }

        /// <summary>
        /// Gets or sets the name of the office.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Value cannot be null or whitespace.", nameof(Name));
                }

                var trimValue = value.Trim();

                if (!Regex.IsMatch(trimValue, CommonRegex.UppercaseAlphaNumericHyphenAmpersandExpression))
                {
                    throw new ArgumentException(
                        $"Value must match the regex expression: {CommonRegex.UppercaseAlphaNumericHyphenAmpersandExpression}",
                        nameof(Name));
                }

                if (trimValue.Length > NameMaxLength)
                {
                    throw new ArgumentException(
                        $"Value cannot exceed {NameMaxLength} characters.",
                        nameof(Name));
                }

                _name = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets the <see cref="NatoAgency"/> associated with the <see cref="OfficeSymbol"/>.
        /// </summary>
        public virtual ICollection<NatoAgency> NatoAgencies { get; set; }
            = new List<NatoAgency>();

        /// <summary>
        /// Gets or sets the <see cref="NatoBody"/> associated with the <see cref="OfficeSymbol"/>.
        /// </summary>
        public virtual ICollection<NatoBody> NatoBodies { get; set; }
            = new List<NatoBody>();

        /// <summary>
        /// Gets or sets a value indicating whether or not NHQC3S is associated with the <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <remarks>Uses a boolean value since NHQC3S is not an actual domain object that can be referenced.</remarks>
        public bool IncludesNhqc3s { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> associated with this <see cref="OfficeSymbol"/>.
        /// </summary>
        public virtual ICollection<User> Users { get; set; }
    }
}
