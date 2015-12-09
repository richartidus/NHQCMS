using System;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.SharePoint.Client;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.GroupLogoService;
using Text = DocumentFormat.OpenXml.Drawing.Text;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates an OpenXML presentation from a template.
    /// </summary>
    class PresentationCreator : TemplateCreatorBase
    {
        /// <summary>
        /// The unpublished revision the template will be created for.
        /// </summary>
        private readonly Revision m_unpublishedRevision;

        /// <summary>
        /// Service to use when working with group logos.
        /// </summary>
        private readonly IGroupLogoService m_groupLogoService;

        /// <summary>
        /// The user creating the presentation template.
        /// </summary>
        private readonly User m_creatingUser;

        /// <summary>
        /// Creates a new Presentation creator for a presentation document.
        /// </summary>
        /// <param name="sharePointContext">Context to use when communicating with SharePoint.</param>
        /// <param name="revision">The revision to create a template for.</param>
        /// <param name="groupLogoService">Service to use when accessing group logos.</param>
        /// <param name="creatingUser">User creating the template.</param>
        public PresentationCreator(ClientContext sharePointContext, Revision revision, IGroupLogoService groupLogoService, User creatingUser)
            : base(sharePointContext, PresentationContentType.CONTENT_TYPE_ID)
        {
            m_unpublishedRevision = revision;
            m_groupLogoService = groupLogoService;
            m_creatingUser = creatingUser;
        }

        /// <summary>
        /// Gets a stream containing a generated document as an OpenXML presentation document.
        /// </summary>
        /// <returns>Stream containing generated presentation document.</returns>
        public override Stream GenerateStream()
        {
            const int TITLE_SLIDE_POSITION = 0;

            var templateStream = GetTemplate();

            using (var presentationDocument = PresentationDocument.Open(templateStream, true))
            {
                PopulateSlideMaster(presentationDocument.GetSingleSlideMaster());

                PopulateTitleSlide(presentationDocument.GetSlideByPosition(TITLE_SLIDE_POSITION));

                presentationDocument.ChangeDocumentType(PresentationDocumentType.Presentation);
                presentationDocument.PresentationPart.Presentation.Save();
                presentationDocument.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }

        /// <summary>
        /// Populates the first title slide of the template.
        /// </summary>
        /// <param name="titleSlide">The title slide to populate.</param>
        private void PopulateTitleSlide(Slide titleSlide)
        {
            const string TITLE_SHAPE_NAME = "Document Title";
            const string AUTHOR_ENTITY_SHAPE_NAME = "Name / Entity";

            var titleRun = new Run(new Text(m_unpublishedRevision.Document.Title));
            titleSlide.GetShapeByName(TITLE_SHAPE_NAME)
                .Descendants<Paragraph>().Single().InsertAt(titleRun, 0);

            var authorName = string.Format("{0} ({1}) {2} {3}", m_creatingUser.NatoRankTitle.Name,
                m_creatingUser.Nationality.Abbreviation, m_creatingUser.FirstName, m_creatingUser.LastName);
            var authorNameRun = new Run(new Text(authorName));
            var authorEntity = string.Format("{0} / {1}", m_unpublishedRevision.Document.SubmittedTo().Name, m_creatingUser.GetParticipatingEntity().Name);
            var authorEntityRun = new Paragraph(new Run(new RunProperties{ FontSize = 1200 }, new Text(authorEntity)));
            var nameEntityParagraph = titleSlide.GetShapeByName(AUTHOR_ENTITY_SHAPE_NAME).Descendants<Paragraph>().Single();
            nameEntityParagraph.InsertAt(authorNameRun, 0);
            nameEntityParagraph.Parent.InsertAfter(authorEntityRun, nameEntityParagraph);
        }

        /// <summary>
        /// Populates the Slide Master of the template.
        /// </summary>
        /// <param name="slideMaster">The slide master to populate.</param>
        private void PopulateSlideMaster(SlideMaster slideMaster)
        {
            //The names of the shapes that contains placeholders to update.
            const string DOCUMENT_NUMBER_SHAPE_NAME = "Document Number";
            const string CLASSIFICATION_RELEASABILITY_SHAPE_NAME = "Classification / Releasability";
            const string DOCUMENT_DATE_SHAPE_NAME = "Document Date";

            slideMaster.GetShapeByName(DOCUMENT_NUMBER_SHAPE_NAME)
                .Descendants<Run>().Single().Text = new Text(m_unpublishedRevision.DocumentNumberForRevision);

            slideMaster.GetShapeByName(CLASSIFICATION_RELEASABILITY_SHAPE_NAME)
                .Descendants<Run>().First().Text = new Text(m_unpublishedRevision.Classification.Name);
            slideMaster.GetShapeByName(CLASSIFICATION_RELEASABILITY_SHAPE_NAME)
                .Descendants<Run>().Last().Text = new Text(m_unpublishedRevision.Releasability.DisplayName);

            slideMaster.GetShapeByName(DOCUMENT_DATE_SHAPE_NAME)
                .Descendants<Run>().Single().Text = new Text(DateTime.Now.ToString("d"));

            PopulateGroupLogo(slideMaster);
        }

        /// <summary>
        /// Sets the group logo on the slide master.
        /// </summary>
        /// <param name="slideMaster">The master slide to update the logo of.</param>
        private void PopulateGroupLogo(SlideMaster slideMaster)
        {
            //The name of the shape that contains the Group Logo.
            const string GROUP_LOGO_SHAPE_NAME = "Group Logo";

            var groupSubmittedTo = m_unpublishedRevision.Document.SubmittedTo();
            var logoStream = m_groupLogoService.GetGroupLogoStream(groupSubmittedTo);

            var groupLogoShape = slideMaster.GetShapeByName(GROUP_LOGO_SHAPE_NAME);

            groupLogoShape.FillUsingImage(slideMaster.SlideMasterPart, logoStream);
        }
    }
}
