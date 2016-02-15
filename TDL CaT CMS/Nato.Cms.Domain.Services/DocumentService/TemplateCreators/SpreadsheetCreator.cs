using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    internal class SpreadsheetCreator : TemplateCreatorBase
    {
        /// <summary>
        /// The string used by string.Format when formatting the releasability name.
        /// </summary>
        private const string RELEASABILITY_FORMAT_STRING = "Releasable to {0}";

        /// <summary>
        /// The revision to get data from.
        /// </summary>
        private readonly Revision m_unpublishedRevision;

        /// <summary>
        /// Creates a new Spreadsheet Creator.
        /// </summary>
        /// <param name="sharePointContext">Context to use when working with SharePoint.</param>
        /// <param name="sharePointContentTypeId">The Content Type ID for the template being created.</param>
        /// <param name="unpublishedRevision">The revision containing data to use in the template.</param>
        public SpreadsheetCreator(
            ClientContext sharePointContext, 
            string sharePointContentTypeId, 
            Revision unpublishedRevision)
            : base(sharePointContext, sharePointContentTypeId)
        {
            m_unpublishedRevision = unpublishedRevision;
        }

        /// <summary>
        /// Generates a stream with a spreadsheet template in it.
        /// </summary>
        /// <returns>Stream containing generated spreadsheet.</returns>
        public override Stream GenerateStream()
        {
            var templateStream = GetTemplate();

            using (var spreadsheetDocument = SpreadsheetDocument.Open(templateStream, true))
            {
                var stringTable = spreadsheetDocument.WorkbookPart.SharedStringTablePart.SharedStringTable;
                stringTable.ReplaceString("<Title>", m_unpublishedRevision.Document.Title);

                var worksheet = spreadsheetDocument.WorkbookPart.WorksheetParts.Single().Worksheet;
                var headerFooter = worksheet.Elements<HeaderFooter>().Single();

                var header = headerFooter.GetFirstChild<OddHeader>();
                header.Text = string.Format(
                    "&C&\"Arial,Bold\"&12{0}\n{1}", 
                    m_unpublishedRevision.Classification.Name.ToUpper(), 
                    GetReleasability());

                var footer = headerFooter.GetFirstChild<OddFooter>();
                var imsDocument = m_unpublishedRevision.Document as ImsDocument;
                if (imsDocument == null)
                {
                    footer.Text = string.Format(
                        "&C&\"Arial,Regular\"&12Page &P of &N\n{0}", 
                        m_unpublishedRevision.Classification.Name.ToUpper());
                }
                else
                {
                    var formattedActionOfficerName = string.Format(
                        "{0} {1}. {2}, {3}", 
                        imsDocument.ActionOfficer.NatoRankTitle.Name, 
                        imsDocument.ActionOfficer.FirstName[0], 
                        imsDocument.ActionOfficer.LastName, 
                        imsDocument.ActionOfficer.GetParticipatingEntity().Abbreviation);
                    footer.Text =
                        string.Format(
                            "&C&\"Arial,Regular\"&12Page &P of &N\n{0}&RAction Officer: {1}\nOriginal: English", 
                            m_unpublishedRevision.Classification.Name.ToUpper(), 
                            formattedActionOfficerName);
                }

                spreadsheetDocument.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }

        /// <summary>
        /// Gets the releasability string to display in headers.
        /// </summary>
        /// <returns>String to display in headers.</returns>
        private string GetReleasability()
        {
            var releasability = string.Empty;

            if (!ReleasabilityIsNone(m_unpublishedRevision))
            {
                releasability = string.Format(
                    RELEASABILITY_FORMAT_STRING, 
                    m_unpublishedRevision.Releasability.DisplayName);
            }

            return releasability;
        }

        /// <summary>
        /// Checks if a revisions releasability is the "None" releasability.
        /// </summary>
        /// <param name="revision">The revision to check the releasability of.</param>
        /// <returns>True if the releasability is None, false otherwise.</returns>
        private static bool ReleasabilityIsNone(Revision revision)
        {
            return string.Equals(
                revision.Releasability.DisplayName, 
                Releasability.NONE_RELEASABILITY_NAME, 
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
