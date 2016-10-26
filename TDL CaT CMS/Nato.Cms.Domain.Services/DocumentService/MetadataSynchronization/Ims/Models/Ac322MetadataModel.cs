using System.Text;
using Nato.Cms.Domain.Models;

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
        /// Creates a new model containing metadata that is used in AC/322 documents.
        /// </summary>
        /// <param name="ac322Document">The AC/322 document to get the metadata of.</param>
        public Ac322MetadataModel(Ac322Document ac322Document)
        {
            m_ac322Document = ac322Document;
        }

        /// <summary>
        /// Group name(s) to use in the headers of AC/322 documents.
        /// Returns a string with each parent group on a different line.
        /// </summary>
        /// <example>
        /// Group Grandparent (GRAND)
        /// Group Parent (PARENT)
        /// Group Submitted To (GROUP)
        /// </example>
        public string Ac322GroupIdentification
        {
            get
            {
                var ac322GroupIdentificationBuilder = new StringBuilder();

                // Add Board and Panel level groups (these always exist).
                ac322GroupIdentificationBuilder.AppendLine(m_ac322Document.TargetSubstructure.Parent.GetGroupDocumentName());
                ac322GroupIdentificationBuilder.Append(m_ac322Document.TargetSubstructure.GetGroupDocumentName());

                // Add capability team if it exists.
                if (m_ac322Document.CapabilityTeam != null)
                {
                    ac322GroupIdentificationBuilder.AppendLine();
                    ac322GroupIdentificationBuilder.Append(m_ac322Document.CapabilityTeam.GetGroupDocumentName());
                }

                // Add subordinate group if it exists.
                if (m_ac322Document.SubordinateGroup != null)
                {
                    ac322GroupIdentificationBuilder.AppendLine();
                    ac322GroupIdentificationBuilder.AppendLine("IN");
                    ac322GroupIdentificationBuilder.Append(m_ac322Document.SubordinateGroup.GetGroupDocumentName());
                }

                return ac322GroupIdentificationBuilder.ToString();
            }
        }
    }
}
