using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Extensions;
using Nato.Cms.Domain.Services.GroupLogoService;
using Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes;
using Shape = DocumentFormat.OpenXml.Presentation.Shape;
using Text = DocumentFormat.OpenXml.Drawing.Text;
using User = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.DocumentService.TemplateCreators
{
    /// <summary>
    /// Creates an OpenXML presentation from a template.
    /// </summary>
    internal class PresentationCreator : TemplateCreatorBase
    {
        /// <summary>
        /// The string used by string.Format when formatting the releasability name.
        /// </summary>
        private const string ReleasabilityFormatString = "Releasable to {0}";

        /// <summary>
        /// Font size to use for second-level text.
        /// </summary>
        private const int SecondaryFontSize = 1200;

        /// <summary>
        /// Font size to use for third-level text.
        /// </summary>
        private const int TeriaryFontSize = 1100;

        /// <summary>
        /// The user creating the presentation template.
        /// </summary>
        private readonly User _creatingUser;

        /// <summary>
        /// Service to use when working with group logos.
        /// </summary>
        private readonly IGroupLogoService _groupLogoService;

        /// <summary>
        /// The unpublished revision the template will be created for.
        /// </summary>
        private readonly Revision _unpublishedRevision;

        /// <summary>
        /// Initializes a new instance of the <see cref="PresentationCreator"/> class, which creates a presentation document.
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
            _unpublishedRevision = revision;
            _groupLogoService = groupLogoService;
            _creatingUser = creatingUser;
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

        /// <summary>
        /// Populates the title slide of the template.
        /// </summary>
        /// <param name="titleSlide">The title slide to populate.</param>
        private void PopulateTitleSlide(Slide titleSlide)
        {
            const string TITLE_SHAPE_NAME = "Document Title";
            const string AUTHOR_ENTITY_SHAPE_NAME = "Name / Entity";

            var titleRun = new Run(new Text(_unpublishedRevision.Document.Title));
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

            authorBody.GetFirstChild<Paragraph>().PrependChild(GetAuthorsNameRun());
            authorBody.GetFirstChild<Paragraph>().PrependChild(new Break());
            authorBody.GetFirstChild<Paragraph>().PrependChild(new Run(new Text("presented by")));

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
            var titleRun = new Run(new Text(_unpublishedRevision.Document.Title));
            conclusionSlide.GetShapeByName(TITLE_SHAPE_NAME)
                .Descendants<Paragraph>().Single().InsertAt(titleRun, 0);

            PopulateContactShape(conclusionSlide.GetShapeByName(CONTACT_DETAILS_SHAPE_NAME));
        }

        /// <summary>
        /// Populates the contact shape with the creating users contact details.
        /// </summary>
        /// <param name="contactShape">The shape to populate.</param>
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

            elementList.AddRange(GetRunWithFollowingBreak(_creatingUser.FormattedPhone, TeriaryFontSize));

            if (!string.IsNullOrWhiteSpace(_creatingUser.NsnDsn))
            {
                elementList.AddRange(GetRunWithFollowingBreak(_creatingUser.NsnDsn, TeriaryFontSize));
            }

            elementList.Add(
                new Run(
                    new RunProperties { FontSize = TeriaryFontSize },
                    new Text(_creatingUser.Email)));

            return elementList;
        }

        /// <summary>
        /// Gets a run with the users entity in it.
        /// </summary>
        /// <returns>Run with users entity and font size set for the Entity run.</returns>
        private Run GetAuthorsEntityRun()
        {
            return new Run(
                new RunProperties { FontSize = SecondaryFontSize },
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
                _unpublishedRevision.Document.SubmittedTo().Name,
                _creatingUser.GetParticipatingEntity().Name);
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
                _creatingUser.NatoRankTitle.Name,
                _creatingUser.Nationality.Abbreviation,
                _creatingUser.FirstName,
                _creatingUser.LastName);
        }

        /// <summary>
        /// Gets the elements for the users address on the conclusion slide.
        /// </summary>
        /// <returns>Elements to add to a Paragraph element.</returns>
        private IEnumerable<OpenXmlElement> GetAddressTexts()
        {
            var returnList = new List<OpenXmlElement>();

            if (!string.IsNullOrWhiteSpace(_creatingUser.AddressLine1))
            {
                returnList.AddRange(GetRunWithFollowingBreak(_creatingUser.AddressLine1, SecondaryFontSize));
            }

            if (!string.IsNullOrWhiteSpace(_creatingUser.AddressLine2))
            {
                returnList.AddRange(GetRunWithFollowingBreak(_creatingUser.AddressLine2, SecondaryFontSize));
            }

            if (!string.IsNullOrWhiteSpace(_creatingUser.AddressLine3))
            {
                returnList.AddRange(GetRunWithFollowingBreak(_creatingUser.AddressLine3, SecondaryFontSize));
            }

            returnList.AddRange(GetRunWithFollowingBreak(_creatingUser.City, SecondaryFontSize));

            if (!string.IsNullOrWhiteSpace(_creatingUser.State))
            {
                returnList.AddRange(GetRunWithFollowingBreak(_creatingUser.State, SecondaryFontSize));
            }

            var zipCountry = string.Format("{0} {1}", _creatingUser.ZipCode, _creatingUser.Country.Name);
            returnList.AddRange(GetRunWithFollowingBreak(zipCountry, SecondaryFontSize));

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
                .Descendants<Run>().Single().Text = new Text(_unpublishedRevision.DocumentNumberForRevision);

            slideMaster.GetShapeByName(CLASSIFICATION_RELEASABILITY_SHAPE_NAME)
                .Descendants<Run>().First().Text = new Text(_unpublishedRevision.Classification.Name.ToUpper());
            slideMaster.GetShapeByName(CLASSIFICATION_RELEASABILITY_SHAPE_NAME)
                .Descendants<Run>().Last().Text = new Text(GetReleasability());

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

            var groupSubmittedTo = _unpublishedRevision.Document.SubmittedTo();
            var logoStream = _groupLogoService.GetGroupLogoStream(groupSubmittedTo);

            var groupLogoShape = slideMaster.GetShapeByName(GROUP_LOGO_SHAPE_NAME);

            groupLogoShape.FillUsingImage(slideMaster.SlideMasterPart, logoStream);
        }

        /// <summary>
        /// Gets the releasability string to display in headers.
        /// </summary>
        /// <returns>String to display in headers.</returns>
        private string GetReleasability()
        {
            var releasability = string.Empty;

            if (!ReleasabilityIsNone(_unpublishedRevision))
            {
                releasability = string.Format(
                    ReleasabilityFormatString,
                    _unpublishedRevision.Releasability.DisplayName);
            }

            return releasability;
        }

        /// <summary>
        /// Checks if a revisions releasability is the "None" releasability.
        /// </summary>
        /// <param name="revision">The revision to check the releasability of.</param>
        /// <returns>True if the releasability is None, false otherwise.</returns>
        private bool ReleasabilityIsNone(Revision revision)
        {
            return string.Equals(
                revision.Releasability.DisplayName,
                Releasability.NONE_RELEASABILITY_NAME,
                StringComparison.OrdinalIgnoreCase);
        }
    }
}
