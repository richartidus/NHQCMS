using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using Shape = DocumentFormat.OpenXml.Presentation.Shape;
using Text = DocumentFormat.OpenXml.Drawing.Text;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates an OpenXML presentation from a template.
    /// </summary>
    internal class PresentationCreator : TemplateCreatorBase
    {
        /// <summary>
        /// Font size to use for second-level text.
        /// </summary>
        private const int SECONDARY_FONT_SIZE = 1200;

        /// <summary>
        /// Font size to use for third-level text.
        /// </summary>
        private const int TERTIARY_FONT_SIZE = 1100;

        /// <summary>
        /// The user creating the presentation template.
        /// </summary>
        private readonly User m_creatingUser;

        /// <summary>
        /// Service to use when working with group logos.
        /// </summary>
        private readonly IGroupLogoService m_groupLogoService;

        /// <summary>
        /// The unpublished revision the template will be created for.
        /// </summary>
        private readonly Revision m_unpublishedRevision;

        /// <summary>
        /// Creates a new Presentation creator for a presentation document.
        /// </summary>
        /// <param name="sharePointContext">Context to use when communicating with SharePoint.</param>
        /// <param name="revision">The revision to create a template for.</param>
        /// <param name="groupLogoService">Service to use when accessing group logos.</param>
        /// <param name="creatingUser">User creating the template.</param>
        public PresentationCreator(
            ClientContext sharePointContext, 
            Revision revision, 
            IGroupLogoService groupLogoService, 
            User creatingUser)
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
            const int CONCLUSION_SLIDE_POSITION = 2;

            var templateStream = GetTemplate();

            using (var presentationDocument = PresentationDocument.Open(templateStream, true))
            {
                PopulateSlideMaster(presentationDocument.GetSingleSlideMaster());

                PopulateTitleSlide(presentationDocument.GetSlideByPosition(TITLE_SLIDE_POSITION));
                PopulateConclusionSlide(presentationDocument.GetSlideByPosition(CONCLUSION_SLIDE_POSITION));

                presentationDocument.ChangeDocumentType(PresentationDocumentType.Presentation);
                presentationDocument.PresentationPart.Presentation.Save();
                presentationDocument.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }

        /// <summary>
        /// Populates the title slide of the template.
        /// </summary>
        /// <param name="titleSlide">The title slide to populate.</param>
        private void PopulateTitleSlide(Slide titleSlide)
        {
            const string TITLE_SHAPE_NAME = "Document Title";
            const string AUTHOR_ENTITY_SHAPE_NAME = "Name / Entity";

            var titleRun = new Run(new Text(m_unpublishedRevision.Document.Title));
            titleSlide.GetShapeByName(TITLE_SHAPE_NAME)
                .Descendants<Paragraph>().Single().InsertAt(titleRun, 0);

            PopulateAuthorShape(titleSlide.GetShapeByName(AUTHOR_ENTITY_SHAPE_NAME));
        }

        /// <summary>
        /// Populates the author shape on the Title slide.
        /// </summary>
        /// <param name="authorShape">The shape to populate.</param>
        private void PopulateAuthorShape(Shape authorShape)
        {
            var authorBody = authorShape.TextBody;

            var authorNameRun = GetAuthorsNameRun();
            authorBody.GetFirstChild<Paragraph>().PrependChild(authorNameRun);

            var entityParagraph = new Paragraph(GetAuthorsEntityRun());
            authorBody.AppendChild(entityParagraph);
        }

        /// <summary>
        /// Populates the conclusion slide of the template.
        /// </summary>
        /// <param name="conclusionSlide">The conclusion slide to populate.</param>
        private void PopulateConclusionSlide(Slide conclusionSlide)
        {
            const string TITLE_SHAPE_NAME = "Document Title";
            const string CONTACT_DETAILS_SHAPE_NAME = "Contact Details";

            // Placeholder already has a paragraph; adding title as a run to it.
            var titleRun = new Run(new Text(m_unpublishedRevision.Document.Title));
            conclusionSlide.GetShapeByName(TITLE_SHAPE_NAME)
                .Descendants<Paragraph>().Single().InsertAt(titleRun, 0);

            PopulateContactShape(conclusionSlide.GetShapeByName(CONTACT_DETAILS_SHAPE_NAME));
        }

        /// <summary>
        /// Populates the contact shape with the creating users contact details.
        /// </summary>
        /// <param name="contactShape"></param>
        private void PopulateContactShape(Shape contactShape)
        {
            var shapeBody = contactShape.TextBody;

            var authorNameRun = GetAuthorsNameRun();
            shapeBody.GetFirstChild<Paragraph>().PrependChild(authorNameRun);

            var entityParagraph = new Paragraph(GetAuthorsEntityRun());
            shapeBody.AppendChild(entityParagraph);

            var addressParagraph = new Paragraph(GetAddressTexts());
            shapeBody.AppendChild(addressParagraph);

            var phoneEmailParagraph = new Paragraph(GetPhoneEmailTexts());
            shapeBody.AppendChild(phoneEmailParagraph);
        }

        /// <summary>
        /// Gets the elements for the users phone/NSN/email on the conclusion slide.
        /// </summary>
        /// <returns>Elements to add to a Paragraph element.</returns>
        private IEnumerable<OpenXmlElement> GetPhoneEmailTexts()
        {
            var elementList = new List<OpenXmlElement>();

            elementList.AddRange(GetRunWithFollowingBreak(m_creatingUser.FormattedPhone, TERTIARY_FONT_SIZE));

            if (!string.IsNullOrWhiteSpace(m_creatingUser.NsnDsn))
            {
                elementList.AddRange(GetRunWithFollowingBreak(m_creatingUser.NsnDsn, TERTIARY_FONT_SIZE));
            }

            elementList.Add(
                new Run(
                    new RunProperties { FontSize = TERTIARY_FONT_SIZE }, 
                    new Text(m_creatingUser.Email))
                );

            return elementList;
        }

        /// <summary>
        /// Gets a run with the users entity in it.
        /// </summary>
        /// <returns>Run with users entity and font size set for the Entity run.</returns>
        private Run GetAuthorsEntityRun()
        {
            return new Run(
                new RunProperties { FontSize = SECONDARY_FONT_SIZE }, 
                new Text(GetAuthorsFormattedEntity()));
        }

        /// <summary>
        /// Gets the authors entity formatted for the presentation.
        /// </summary>
        /// <returns>The group the presentation is submitted to along with the authors entity.</returns>
        private string GetAuthorsFormattedEntity()
        {
            return string.Format(
                "{0} / {1}", 
                m_unpublishedRevision.Document.SubmittedTo().Name, 
                m_creatingUser.GetParticipatingEntity().Name);
        }

        /// <summary>
        /// Gets a run containing the authors name formatted for a presentation.
        /// </summary>
        /// <returns>The authors name in presentation format.</returns>
        private Run GetAuthorsNameRun()
        {
            return new Run(new Text(GetsAuthorsFormattedName()));
        }

        /// <summary>
        /// Formats the authors name for a presentation document.
        /// </summary>
        /// <returns>Authors name in format "TITLE (NATIONALITY) FIRST LAST".</returns>
        private string GetsAuthorsFormattedName()
        {
            return string.Format(
                "{0} ({1}) {2} {3}", 
                m_creatingUser.NatoRankTitle.Name, 
                m_creatingUser.Nationality.Abbreviation, 
                m_creatingUser.FirstName, 
                m_creatingUser.LastName);
        }

        /// <summary>
        /// Gets the elements for the users address on the conclusion slide.
        /// </summary>
        /// <returns>Elements to add to a Paragraph element.</returns>
        private IEnumerable<OpenXmlElement> GetAddressTexts()
        {
            var returnList = new List<OpenXmlElement>();

            if (!string.IsNullOrWhiteSpace(m_creatingUser.AddressLine1))
            {
                returnList.AddRange(GetRunWithFollowingBreak(m_creatingUser.AddressLine1, SECONDARY_FONT_SIZE));
            }

            if (!string.IsNullOrWhiteSpace(m_creatingUser.AddressLine2))
            {
                returnList.AddRange(GetRunWithFollowingBreak(m_creatingUser.AddressLine2, SECONDARY_FONT_SIZE));
            }

            if (!string.IsNullOrWhiteSpace(m_creatingUser.AddressLine3))
            {
                returnList.AddRange(GetRunWithFollowingBreak(m_creatingUser.AddressLine3, SECONDARY_FONT_SIZE));
            }

            returnList.AddRange(GetRunWithFollowingBreak(m_creatingUser.City, SECONDARY_FONT_SIZE));

            if (!string.IsNullOrWhiteSpace(m_creatingUser.State))
            {
                returnList.AddRange(GetRunWithFollowingBreak(m_creatingUser.State, SECONDARY_FONT_SIZE));
            }

            var zipCountry = string.Format("{0} {1}", m_creatingUser.ZipCode, m_creatingUser.Country.Name);
            returnList.AddRange(GetRunWithFollowingBreak(zipCountry, SECONDARY_FONT_SIZE));

            return returnList;
        }

        /// <summary>
        /// Populates the Slide Master of the template.
        /// </summary>
        /// <param name="slideMaster">The slide master to populate.</param>
        private void PopulateSlideMaster(SlideMaster slideMaster)
        {
            // The names of the shapes that contains placeholders to update.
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
            // The name of the shape that contains the Group Logo.
            const string GROUP_LOGO_SHAPE_NAME = "Group Logo";

            var groupSubmittedTo = m_unpublishedRevision.Document.SubmittedTo();
            var logoStream = m_groupLogoService.GetGroupLogoStream(groupSubmittedTo);

            var groupLogoShape = slideMaster.GetShapeByName(GROUP_LOGO_SHAPE_NAME);

            groupLogoShape.FillUsingImage(slideMaster.SlideMasterPart, logoStream);
        }

        /// <summary>
        /// Gets a enumerable containing a Run element with the passed text followed by a Break element.
        /// </summary>
        /// <param name="runText">The text to use for the Run element.</param>
        /// <param name="fontSize">The font size to create the Run/Break with.</param>
        /// <returns>Enumerable containing the Run and Break.</returns>
        private static IEnumerable<OpenXmlElement> GetRunWithFollowingBreak(string runText, int fontSize)
        {
            var textRun = new Run(new RunProperties { FontSize = fontSize }, new Text(runText));
            var breakRun = new Break(new RunProperties { FontSize = fontSize });

            return new OpenXmlElement[] { textRun, breakRun };
        }
    }
}
