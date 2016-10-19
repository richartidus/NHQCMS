using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Defines all the <see cref="Style"/>s for the standard document.
    /// </summary>
    internal class StandardAgendaWordDocumentStyler : IWordDocumentStyler
    {
        /// <summary>
        /// Appends the <see cref="Style"/>s to the document.
        /// </summary>
        /// <param name="document">The document to append <see cref="Style"/>s to.</param>
        public virtual void AppendStylesToDocument(WordprocessingDocumentFacade document)
        {
            wordDocument.AppendStyle(CreateSectionHeaderStyle());
            wordDocument.AppendStyle(CreateStrikedThroughSectionHeaderStyle());
            wordDocument.AppendStyle(CreateAgendaItemStyle());
            wordDocument.AppendStyle(CreateStrikeThroughAgendaItemStyle());
            wordDocument.AppendStyle(CreateMeetingActionStyle());
            wordDocument.AppendStyle(CreateAgendaReferenceStyle());
            wordDocument.AppendStyle(CreateAgendaStrikeThroughReferenceStyle());
            wordDocument.AppendStyle(CreateNewAgendaStrikeThroughReferenceStyle());
            wordDocument.AppendStyle(CreateNewAgendaReferenceStyle());
            wordDocument.AppendStyle(CreateNewAgendaStyle());
            wordDocument.AppendStyle(CreateFreeTextStyle());
            wordDocument.AppendStyle(CreateBoldStrikeMeetingActionStyle());
            wordDocument.AppendStyle(CreateStrikeMeetingActionStyle());
            wordDocument.AppendStyle(FreeTextStyle());
            wordDocument.AppendStyle(IndentedNationStyle());
            wordDocument.AppendStyle(CreateNewAgendaReferenceStyle());
            wordDocument.AppendStyle(CreateAgendaReferenceStyleLink());
            wordDocument.AppendStyle(NewAgendaReferenceStyleLink());
            document.AppendDocumentDefaultStyle(CreateDocumentDefaultStyle());
        }

        /// <summary>
        /// Creates the defaults for the document.
        /// </summary>
        /// <returns>The defaults for the document.</returns>
        private DocDefaults CreateDocumentDefaultStyle()
        {
            var defaultStyle = new DocDefaults();

            // Create base font style.
            var baseRunStyle = new RunPropertiesBaseStyle();
            baseRunStyle.FontSize = new FontSize() { Val = "24" };
            baseRunStyle.RunFonts = new RunFonts() { Ascii = "Arial" };

            // Set base font style.
            var documentRunDefaults = new RunPropertiesDefault();
            documentRunDefaults.RunPropertiesBaseStyle = baseRunStyle;
            defaultStyle.RunPropertiesDefault = documentRunDefaults;

            // Set paragraph defaults.
            defaultStyle.ParagraphPropertiesDefault = new ParagraphPropertiesDefault();

            return defaultStyle;
        }

        /// <summary>
        /// Generates a base <see cref="Style"/> for section headers.
        /// </summary>
        /// <param name="styleIdentifier">The <see cref="Style"/> identifier.</param>
        /// <param name="styleName">The <see cref="Style"/> name.</param>
        /// <returns>The base <see cref="Style"/> for section headers.</returns>
        private Style CreateBaseSectionHeaderStyle(string styleIdentifier, string styleName)
        {
            var headerStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.DocumentNumberInstanceID,
                AgendaDocumentStyleInformation.SectionHeaderLevelIndex,
                styleIdentifier,
                styleName,
                "Arial",
                "28",
                1.25,
                WordprocessingMLHelper.PointToCemtimetre(18.0),
                WordprocessingMLHelper.PointToCemtimetre(6.0));
            headerStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            return headerStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for section headers.
        /// </summary>
        /// <returns>The <see cref="Style"/> for section headers.</returns>
        private Style CreateSectionHeaderStyle()
        {
            return CreateBaseSectionHeaderStyle(AgendaDocumentStyleInformation.SectionHeaderStyleId, "Section Header Style");
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for striked-through section headers.
        /// </summary>
        /// <returns>The <see cref="Style"/> for striked-through section headers.</returns>
        private Style CreateStrikedThroughSectionHeaderStyle()
        {
            var headerStyle = CreateBaseSectionHeaderStyle(AgendaDocumentStyleInformation.SectionHeaderStrikedThroughStyleId, "Section Header Striked-Through Style");
            headerStyle.StyleRunProperties.AppendChild<Strike>(new Strike());
            headerStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.SectionHeaderStyleId };
            return headerStyle;
        }

        /// <summary>
        /// Generates a base <see cref="Style"/> for agenda items.
        /// </summary>
        /// <param name="styleIdentifier">The <see cref="Style"/> identifier.</param>
        /// <param name="styleName">The <see cref="Style"/> name.</param>
        /// <returns>The base <see cref="Style"/> for agenda items.</returns>
        private Style CreateBaseAgendaItemStyle(string styleIdentifier, string styleName)
        {
            Style agendaItemStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.DocumentNumberInstanceID,
                AgendaDocumentStyleInformation.AgendaItemLevelIndex,
                styleIdentifier,
                styleName,
                "Arial",
                "24",
                1.25,
                WordprocessingMLHelper.PointToCemtimetre(14.15),
                WordprocessingMLHelper.PointToCemtimetre(2.8));
            agendaItemStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            return agendaItemStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for agenda items.
        /// </summary>
        /// <returns>The <see cref="Style"/> for agenda items.</returns>
        private Style CreateAgendaItemStyle()
        {
            return CreateBaseAgendaItemStyle(AgendaDocumentStyleInformation.AgendaItemStyleId, "Agenda Item Style");
        }


        /// <summary>
        /// Generates a <see cref="Style"/> for striked-through agenda items.
        /// </summary>
        /// <returns>The <see cref="Style"/> for striked-through agenda items.</returns>
        private Style CreateStrikeThroughAgendaItemStyle()
        {
            var agendaItemStyle = CreateBaseAgendaItemStyle(AgendaDocumentStyleInformation.AgendaItemStrikedThroughStyleId, "Agenda Item Striked-Through Style");
            agendaItemStyle.StyleRunProperties.AppendChild<Strike>(new Strike());
            agendaItemStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.AgendaItemStyleId };
            return agendaItemStyle;
        }

        private Style CreateFreeTextStyle()
        {
            Style agendaItemStyle = CreateNumberedStyleHelper(
                2,
                AgendaDocumentStyleInformation.FreeTextId,
                "Agenda Item Style",
                "Arial",
                "24",
                0,
                0.5,
                0.1);
            agendaItemStyle.StyleRunProperties.Color = new Color { Val = "000000" };
            agendaItemStyle.StyleRunProperties.AppendChild<Italic>(new Italic());

            agendaItemStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.AgendaItemStyleId };

            return agendaItemStyle;
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        private Style CreateAgendaReferenceStyle()
        {
            return CreateBaseAgendaReferenceStyle(
                AgendaDocumentStyleInformation.AgendaReferenceStyleId,
                "Agenda Reference Style");
        }

        /// <summary>
        /// Style for the meeting comments in the Record of Meeting
        /// </summary>
        /// <returns></returns>
        private Style FreeTextStyle()
        {
            Style style5 = new Style() { Type = StyleValues.Paragraph, StyleId = "ListParagraph" };

            StyleParagraphProperties styleParagraphProperties1 = new StyleParagraphProperties();
            Indentation indentation1 = new Indentation() { Start = "720" };

            styleParagraphProperties1.Append(indentation1);

            styleParagraphProperties1.NumberingProperties = new NumberingProperties();
            styleParagraphProperties1.NumberingProperties.NumberingLevelReference = new NumberingLevelReference()
            {
                Val = 4
            };
            styleParagraphProperties1.NumberingProperties.NumberingId = new NumberingId() { Val = 4 };

            style5.Append(styleParagraphProperties1);

            return style5;
        }

        private Style CreateAgendaStrikeThroughReferenceStyle()
        {
            var style =
                CreateBaseAgendaReferenceStyle(
                    AgendaDocumentStyleInformation.AgendaStrikeThroughReferenceStyleId,
                    "Agenda Reference Style");
            style.StyleRunProperties.AppendChild<Italic>(new Italic());

            return style;
        }

        /// <summary>
        /// References added during the meeting period should appear bold this style should be applied to those instead of the normal agenda reference style.
        /// </summary>
        /// <returns></returns>
        private Style CreateNewAgendaReferenceStyle()
        {
            Style newReferenceStyle = new Style();

            newReferenceStyle.StyleId = AgendaDocumentStyleInformation.NewAgendaReferenceStyleLinkId;
            newReferenceStyle.StyleName = new StyleName { Val = "New Agenda Reference Style" };
            newReferenceStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId };

            // add bold property
            newReferenceStyle.StyleRunProperties = new StyleRunProperties();
            newReferenceStyle.StyleRunProperties.Color = new Color { Val = "242990" };
            newReferenceStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            return newReferenceStyle;
        }

        /// <summary>
        /// References added during the meeting period should appear bold this style should be applied to those instead of the normal agenda reference style.
        /// </summary>
        /// <returns></returns>
        private Style CreateAgendaReferenceStyleLink()
        {
            Style newReferenceStyle = new Style();

            newReferenceStyle.StyleId = AgendaDocumentStyleInformation.AgendaReferenceStyleLinkId;
            newReferenceStyle.StyleName = new StyleName { Val = "New Agenda Reference Style" };
            newReferenceStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId };
            newReferenceStyle.StyleRunProperties = new StyleRunProperties();
            newReferenceStyle.StyleRunProperties.Color = new Color { Val = "242990" };

            return newReferenceStyle;
        }

        private Style NewAgendaReferenceStyleLink()
        {
            Style newReferenceStyle = new Style();

            newReferenceStyle.StyleId = AgendaDocumentStyleInformation.NewAgendaReferenceStyleId;
            newReferenceStyle.StyleName = new StyleName { Val = "New Agenda Reference Style" };
            newReferenceStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId };

            // add bold property
            newReferenceStyle.StyleRunProperties = new StyleRunProperties();
            newReferenceStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            return newReferenceStyle;
        }

        private Style CreateNewAgendaStrikeThroughReferenceStyle()
        {
            Style newReferenceStyle = new Style();

            newReferenceStyle.StyleId = AgendaDocumentStyleInformation.NewAgendaStrikeThroughReferenceStyleId;
            newReferenceStyle.StyleName = new StyleName { Val = "New Agenda Reference Style" };
            newReferenceStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.AgendaReferenceStyleId };

            newReferenceStyle.StyleRunProperties = new StyleRunProperties();
            newReferenceStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            newReferenceStyle.StyleRunProperties.AppendChild<Strike>(new Strike());
            newReferenceStyle.StyleRunProperties.Color = new Color { Val = "000000" };
            return newReferenceStyle;
        }

        private Style CreateNewAgendaStyle()
        {
            Style newReferenceStyle = new Style();

            newReferenceStyle.StyleId = AgendaDocumentStyleInformation.NewAgendaItemStyleId;
            newReferenceStyle.StyleName = new StyleName { Val = "New Agenda Style" };
            newReferenceStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.ExistingAgendaItemStyleId };

            // add bold property
            newReferenceStyle.StyleRunProperties = new StyleRunProperties();
            newReferenceStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            return newReferenceStyle;
        }

        private Style IndentedNationStyle()
        {
            Style indentStyle = new Style();
            indentStyle.StyleName = new StyleName { Val = "Nation Style" };
            indentStyle.StyleId = AgendaDocumentStyleInformation.IndentedNationStyleId;

            indentStyle.StyleParagraphProperties = new StyleParagraphProperties();
            indentStyle.StyleParagraphProperties.AppendChild<Indentation>(new Indentation() { Start = "720" });

            return indentStyle;
        }

        private Style CreateBaseAgendaReferenceStyle(string referenceStyleID, string referenceStyleName)
        {
            Style referenceBaseStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.DocumentNumberInstanceID,
                AgendaDocumentStyleInformation.ReferenceLevelIndex,
                referenceStyleID,
                referenceStyleName,
                "Arial",
                "24",
                1.25,
                0.1,
                0.1);
            referenceBaseStyle.StyleRunProperties.Color = new Color { Val = "000000" };
            referenceBaseStyle.StyleRunProperties.AppendChild<Italic>(new Italic());
            return referenceBaseStyle;
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        private Style CreateMeetingActionStyle()
        {
            Style meetingActionStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.DocumentNumberInstanceID,
                AgendaDocumentStyleInformation.ActionLevelIndex,
                AgendaDocumentStyleInformation.ExistingAgendaItemStyleId,
                "Meeting Action Style",
                "Arial",
                "24",
                1.25,
                0.1,
                0.1);
            meetingActionStyle.StyleRunProperties.Color = new Color { Val = "000000" };
            return meetingActionStyle;
        }

        private Style CreateBoldStrikeMeetingActionStyle()
        {
            Style meetingActionStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.DocumentNumberInstanceID,
                AgendaDocumentStyleInformation.ActionLevelIndex,
                AgendaDocumentStyleInformation.NewActionStrikeThroughItemStyleId,
                "Meeting Action Style",
                "Arial",
                "24",
                1.25,
                0.1,
                0.1);
            meetingActionStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            meetingActionStyle.StyleRunProperties.AppendChild<Strike>(new Strike());
            meetingActionStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.ExistingAgendaItemStyleId };
            return meetingActionStyle;
        }

        private Style CreateStrikeMeetingActionStyle()
        {
            Style meetingActionStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.DocumentNumberInstanceID,
                AgendaDocumentStyleInformation.ActionLevelIndex,
                AgendaDocumentStyleInformation.ActionStrikeThroughItemStyleId,
                "Meeting Action Style",
                "Arial",
                "24",
                1.25,
                0.1,
                0.1);
            meetingActionStyle.StyleRunProperties.AppendChild<Strike>(new Strike());
            meetingActionStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.ExistingAgendaItemStyleId };
            return meetingActionStyle;
        }

        /// <summary>
        /// Creates a base numbering list <see cref="Style"/>.
        /// </summary>
        /// <param name="numberingInstance">The numbering instance to use.</param>
        /// <param name="itemLevel">The level of the item within the numbering instance.</param>
        /// <param name="styleIdentifier">The <see cref="Style"/> identifier.</param>
        /// <param name="styleName">The <see cref="Style"/> name.</param>
        /// <param name="fontName">The <see cref="Style"/> font name.</param>
        /// <param name="fontSize">The <see cref="Style"/> font size, in half-points.</param>
        /// <param name="indent">Line indent, in cm.</param>
        /// <param name="lineSpacingBefore">Line spacing before the line, in cm.</param>
        /// <param name="lineSpaceingAfter">Line spacing after the line, in cm.</param>
        /// <returns>The populated style.</returns>
        private Style CreateNumberedStyleHelper(
            int numberingInstance,
            int itemLevel,
            string styleIdentifier,
            string styleName,
            string fontName,
            string fontSize,
            double indent,
            double lineSpacingBefore,
            double lineSpaceingAfter)
        {
            // Create the base style.
            var style = CreateStyleHelper(styleIdentifier, styleName, fontName, fontSize);

            // Set the line spacing.
            style.StyleParagraphProperties.AppendChild<SpacingBetweenLines>(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(lineSpacingBefore),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(lineSpaceingAfter)
            });

            // Set the line indent.
            var lineIndentInTwips = WordprocessingMLHelper.CentimetreToTwipAsString(indent);
            style.StyleParagraphProperties.AppendChild<Indentation>(new Indentation
            {
                FirstLine = "0",
                Left = lineIndentInTwips,
                Hanging = lineIndentInTwips
            });

            // Set the number style.
            style.StyleParagraphProperties.NumberingProperties = new NumberingProperties();
            style.StyleParagraphProperties.NumberingProperties.NumberingLevelReference = new NumberingLevelReference
            {
                Val = itemLevel
            };
            style.StyleParagraphProperties.NumberingProperties.NumberingId = new NumberingId
            {
                Val = numberingInstance
            };

            return style;
        }

        /// <summary>
        /// Creates a base <see cref="Style"/>.
        /// </summary>
        /// <param name="styleIdentifier">The <see cref="Style"/> identifier.</param>
        /// <param name="styleName">The <see cref="Style"/> name.</param>
        /// <param name="fontName">The <see cref="Style"/> font name.</param>
        /// <param name="fontSize">The <see cref="Style"/> font size, in half-points.</param>
        /// <returns>The base <see cref="Style"/>.</returns>
        private Style CreateStyleHelper(string styleIdentifier, string styleName, string fontName, string fontSize)
        {
            var baseStyle = new Style();

            // Set the style identifier/name.
            baseStyle.StyleId = styleIdentifier;
            baseStyle.StyleName = new StyleName() { Val = styleName };

            // Ensure the paragraph properties are initilaised.
            baseStyle.StyleParagraphProperties = new StyleParagraphProperties();

            // Set the font name and size.
            var styleRunProperties = new StyleRunProperties();
            styleRunProperties.RunFonts = new RunFonts() { Ascii = fontName };
            styleRunProperties.FontSize = new FontSize() { Val = fontSize };
            baseStyle.StyleRunProperties = styleRunProperties;

            return baseStyle;
        }
    }
}
