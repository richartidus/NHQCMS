using System;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.NatoWorkingStructures
{
    /// <summary>
    /// fffff
    /// </summary>
    public class NatoWorkingStructureAccount
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NatoWorkingStructureAccount"/> class.
        /// </summary>
        public NatoWorkingStructureAccount()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoWorkingStructureAccount"/> class.
        /// </summary>
        /// <param name="natoWorkingStructure">a</param>
        /// <param name="account">b</param>
        public NatoWorkingStructureAccount(NatoWorkingStructure natoWorkingStructure, Account account)
        {
            NatoWorkingStructure = natoWorkingStructure;
            Account = account;
        }

        /// <summary>
        /// Gets or sets the associated <see cref="NatoWorkingStructure"/>.
        /// </summary>
        public NatoWorkingStructure NatoWorkingStructure { get; set; }

        /// <summary>
        /// Gets or sets the associated <see cref="Account"/>.
        /// </summary>
        public Account Account { get; set; }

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

                if (Account != null)
                {
                    titleNameAndCountry = (Account.User.NatoRankTitle?.Name ?? string.Empty).Trim();

                    titleNameAndCountry = (titleNameAndCountry + " " + (Account.User.FirstName ?? string.Empty).Trim()).Trim();
                    titleNameAndCountry = (titleNameAndCountry + " " + (Account.User.LastName ?? string.Empty).Trim()).Trim();

                    if (titleNameAndCountry != string.Empty)
                    {
                        if ((Account.User.Nationality?.Abbreviation ?? string.Empty).Trim() != string.Empty)
                        {
                            titleNameAndCountry += $", {Account.User.Nationality.Abbreviation.Trim()}";
                        }
                        else if ((Account.User.Nationality?.Name ?? string.Empty).Trim() != string.Empty)
                        {
                            titleNameAndCountry += $", {Account.User.Nationality.Name.Trim()}";
                        }
                    }
                }

                return titleNameAndCountry;
            }
        }
    }
}
