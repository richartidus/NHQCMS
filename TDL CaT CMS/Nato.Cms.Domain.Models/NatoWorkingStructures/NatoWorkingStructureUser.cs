using System;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.NatoWorkingStructures
{
    /// <summary>
    /// Creates a Nato Working Structure
    /// </summary>
    public class NatoWorkingStructureUser
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoWorkingStructureUser"/> class.
        /// </summary>
        public NatoWorkingStructureUser()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoWorkingStructureUser"/> class.
        /// </summary>
        /// <param name="natoWorkingStructure">a</param>
        /// <param name="user">b</param>
        public NatoWorkingStructureUser(NatoWorkingStructure natoWorkingStructure, User user)
        {
            NatoWorkingStructure = natoWorkingStructure;
            User = user;
        }

        /// <summary>
        /// Gets or sets the associated <see cref="NatoWorkingStructure"/>.
        /// </summary>
        public NatoWorkingStructure NatoWorkingStructure { get; set; }

        /// <summary>
        /// Gets or sets the associated <see cref="User"/>.
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// Gets something.
        /// </summary>
        public NatoWorkingStructureType Type
        {
            get
            {
                NatoWorkingStructureType natoWorkingStructureType = NatoWorkingStructureType.Unknown;

                try
                {
                    natoWorkingStructureType = (NatoWorkingStructureType)Enum.Parse(typeof(NatoWorkingStructureType), NatoWorkingStructure.GetType().Name);
                }
                catch (ArgumentException)
                {
                    natoWorkingStructureType = (NatoWorkingStructureType)Enum.Parse(typeof(NatoWorkingStructureType), NatoWorkingStructure.GetType().BaseType.Name);
                }

                return natoWorkingStructureType;
            }
        }

        /// <summary>
        /// Gets a fully formed title, name and country field from the account user.
        /// </summary>
        public string TitleNameAndCountry
        {
            get
            {
                string titleNameAndCountry = string.Empty;

                if (User != null)
                {
                    titleNameAndCountry = (User.NatoRankTitle?.Name ?? string.Empty).Trim();

                    titleNameAndCountry = (titleNameAndCountry + " " + (User.FirstName ?? string.Empty).Trim()).Trim();
                    titleNameAndCountry = (titleNameAndCountry + " " + (User.LastName ?? string.Empty).Trim()).Trim();

                    if (titleNameAndCountry != string.Empty)
                    {
                        if ((User.Nationality?.Abbreviation ?? string.Empty).Trim() != string.Empty)
                        {
                            titleNameAndCountry += $", {User.Nationality.Abbreviation.Trim()}";
                        }
                        else if ((User.Nationality?.Name ?? string.Empty).Trim() != string.Empty)
                        {
                            titleNameAndCountry += $", {User.Nationality.Name.Trim()}";
                        }
                    }
                }

                return titleNameAndCountry;
            }
        }
    }
}
