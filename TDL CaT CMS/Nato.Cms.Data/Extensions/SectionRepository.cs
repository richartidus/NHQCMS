using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extensions for the Section repository.
    /// </summary>
    public static class SectionRepository
    {
        /// <summary>
        /// Gets a Section from the database.
        /// </summary>
        /// <param name="repository">The section repository.</param>
        /// <param name="sectionCode">The section to get from the database.</param>
        /// <returns>Section from the database.</returns>
        public static Section GetSection(this GenericRepository<Section> repository, SectionCode sectionCode)
        {
            var sectionName = default(string);

            switch (sectionCode)
            {
                case SectionCode.B:
                    sectionName = "B";
                    break;
                case SectionCode.C:
                    sectionName = "C";
                    break;
                case SectionCode.D:
                    sectionName = "D";
                    break;
                case SectionCode.E:
                    sectionName = "E";
                    break;
                case SectionCode.F:
                    sectionName = "F";
                    break;
                case SectionCode.G:
                    sectionName = "G";
                    break;
                case SectionCode.H:
                    sectionName = "H";
                    break;
                case SectionCode.I:
                    sectionName = "I";
                    break;
                case SectionCode.U:
                    sectionName = "U";
                    break;
                case SectionCode.W:
                    sectionName = "W";
                    break;
            }

            return repository.Get(section => section.Name == sectionName).First();
        }
    }
}
