using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.MetadataSynchronization.Ims.Models
{
    /// <summary>
    /// Contains metadata used by an AC/322 document.
    /// </summary>
    public class Ac322MetadataModel
    {
        /// <summary>
        /// The AC/322 document that is associated with the metadata.
        /// </summary>
        private readonly Ac322Document m_ac322Document;

        /// <summary>
        /// Group name to in the headers of AC/322 documents.
        /// Uses <see cref="Group.FullName"/> if it exists, otherwise uses <see cref="Group.Name"/>.
        /// </summary>
        public string Ac322GroupIdentification
        {
            get { return GetGroupDisplayNameForAc322(m_ac322Document.SubmittedTo()); }
        }

        /// <summary>
        /// Gets the group name to use in headers of AC/322 documents.
        /// </summary>
        /// <param name="group">The group to get the AC/322 display name of.</param>
        /// <returns>
        /// The <see cref="Group.FullName"/> property if it exists, otherwise uses <see cref="Group.Name"/>.
        /// </returns>
        private static string GetGroupDisplayNameForAc322(Group group)
        {
            var ac322Name = group.FullName;

            if (string.IsNullOrWhiteSpace(ac322Name))
            {
                ac322Name = group.Name;
            }

            return ac322Name;
        }

        /// <summary>
        /// Creates a new model containing metadata that is used in AC/322 documents.
        /// </summary>
        /// <param name="ac322Document">The AC/322 document to get the metadata of.</param>
        public Ac322MetadataModel(Ac322Document ac322Document)
        {
            m_ac322Document = ac322Document;
        }
    }
}
