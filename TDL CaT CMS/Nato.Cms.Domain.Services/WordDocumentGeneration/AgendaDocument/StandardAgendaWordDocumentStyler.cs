using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Defines all the correct styles for the standard word document
    /// </summary>
    internal class StandardAgendaWordDocumentStyler : IWordDocumentStyler
    {
        protected WordprocessingDocumentFacade m_document = default(WordprocessingDocumentFacade);

        public virtual void AppendStylesToWordDocument(WordprocessingDocumentFacade wordDocument)
        {
            m_document = wordDocument;

            DocDefaults documentDefaultStyling = CreateDocumentDefaultStyle();
            wordDocument.AppendDocumentDefaultStyle(documentDefaultStyling);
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
        }

        /// <summary>
        /// Creates the defaults for the document
        /// </summary>
        /// <returns>Object containing the documents default information</returns>
        private DocDefaults CreateDocumentDefaultStyle()
        {
            DocDefaults documentDefaultStyling = new DocDefaults();
            ParagraphPropertiesDefault documentDefaultParagraphStyling = new ParagraphPropertiesDefault();
            RunPropertiesDefault documentRunDefaults = new RunPropertiesDefault();
            RunPropertiesBaseStyle baseRunStyle = new RunPropertiesBaseStyle();
            baseRunStyle.FontSize = new FontSize() { Val = "22" };
            baseRunStyle.RunFonts = new RunFonts() { Ascii = "Arial" };
            documentRunDefaults.RunPropertiesBaseStyle = baseRunStyle;
            documentDefaultStyling.RunPropertiesDefault = documentRunDefaults;
            documentDefaultStyling.ParagraphPropertiesDefault = documentDefaultParagraphStyling;
            return documentDefaultStyling;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for section headers.
        /// </summary>
        /// <returns>The <see cref="Style"/> for section headers.</returns>
        private Style CreateSectionHeaderStyle()
        {
            Style headerStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.SectionHeaderLevelIndex,
                AgendaDocumentStyleInformation.SectionHeaderStyleId,
                "Section Header Style",
                "Arial",
                "28",
                1.25,
                WordprocessingMLHelper.PointToCemtimetre(18.0),
                WordprocessingMLHelper.PointToCemtimetre(6.0));
            headerStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            return headerStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for striked-through section headers.
        /// </summary>
        /// <returns>The <see cref="Style"/> for striked-through section headers.</returns>
        private Style CreateStrikedThroughSectionHeaderStyle()
        {
            Style headerStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.SectionHeaderLevelIndex,
                AgendaDocumentStyleInformation.SectionStrikeThroughHeaderStyleId,
                "Section Header Style",
                "Arial",
                "28",
                1.25,
                WordprocessingMLHelper.PointToCemtimetre(18.0),
                WordprocessingMLHelper.PointToCemtimetre(6.0));
            headerStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            headerStyle.StyleRunProperties.AppendChild<Strike>(new Strike());
            headerStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.SectionHeaderStyleId };
            return headerStyle;
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        private Style CreateAgendaItemStyle()
        {
            Style agendaItemStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.AgendaItemLevelIndex,
                AgendaDocumentStyleInformation.AgendaItemStyleId,
                "Agenda Item Style",
                "Arial",
                "24",
                1,
                0.5,
                0.1);
            agendaItemStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
            return agendaItemStyle;
        }

        private Style CreateStrikeThroughAgendaItemStyle()
        {
            Style agendaItemStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.AgendaItemLevelIndex,
                AgendaDocumentStyleInformation.AgendaStrikeThroughItemStyleId,
                "Agenda Item Style",
                "Arial",
                "24",
                1,
                0.5,
                0.1);
            agendaItemStyle.StyleRunProperties.AppendChild<Bold>(new Bold());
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
                AgendaDocumentStyleInformation.ActionItemLevelIndex,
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
                AgendaDocumentStyleInformation.ActionItemLevelIndex,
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
                AgendaDocumentStyleInformation.ActionItemLevelIndex,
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
        /// Creates a style for use in a numbered list
        /// </summary>
        /// <param name="itemLevelInList">Level in numbering instance that this style will use</param>
        /// <param name="styleId">Style Id for the new style</param>
        /// <param name="name">Style name for the new style</param>
        /// <param name="fontName">Font type for the new style</param>
        /// <param name="fontSize">Font size for the new style, in half-points.</param>
        /// <param name="indent">Line indent, in cm.</param>
        /// <param name="lineSpacingBefore">Line spacing before the line, in cm.</param>
        /// <param name="lineSpaceingAfter">Line spacing after the line, in cm.</param>
        /// <returns>The populated style.</returns>
        private Style CreateNumberedStyleHelper(
            int itemLevelInList,
            string styleId,
            string name,
            string fontName,
            string fontSize,
            double indent,
            double lineSpacingBefore,
            double lineSpaceingAfter)
        {
            // uses the simple style helper function and then adds numbering properties
            Style newListStyle = CreateStyleHelper(styleId, name, fontName, fontSize);
            newListStyle.StyleParagraphProperties = new StyleParagraphProperties();
            string lineIndentInTwips = WordprocessingMLHelper.CentimetreToTwipAsString(indent);

            string lineSpacingBeforeTwip = WordprocessingMLHelper.CentimetreToTwipAsString(lineSpacingBefore);
            string lineSpacingAfterTwip = WordprocessingMLHelper.CentimetreToTwipAsString(lineSpaceingAfter);
            SpacingBetweenLines lineSpacing = new SpacingBetweenLines
            {
                Before = lineSpacingBeforeTwip,
                After = lineSpacingAfterTwip
            };
            newListStyle.StyleParagraphProperties.AppendChild<SpacingBetweenLines>(lineSpacing);
            newListStyle.StyleParagraphProperties.AppendChild<Indentation>(
                new Indentation { FirstLine = "0", Left = lineIndentInTwips, Hanging = lineIndentInTwips });
            newListStyle.StyleParagraphProperties.NumberingProperties = new NumberingProperties();
            newListStyle.StyleParagraphProperties.NumberingProperties.NumberingLevelReference =
                new NumberingLevelReference() { Val = itemLevelInList };
            newListStyle.StyleParagraphProperties.NumberingProperties.NumberingId = new NumberingId()
            {
                Val = AgendaDocumentStyleInformation.AgendaWordDocumentNumberInstanceID
            };

            // all list will have same indentation
            return newListStyle;
        }

        /// <summary>
        /// Helper function that creates a basic style object for use in the word document
        /// </summary>
        /// <param name="styleId">Style Id for the new style</param>
        /// <param name="name">Style name for the new style</param>
        /// <param name="fontName">Font type for the new style</param>
        /// <param name="fontSize">Font size for the new style</param>
        /// <returns>New style made using basic </returns>
        private Style CreateStyleHelper(string styleId, string name, string fontName, string fontSize)
        {
            Style newStyle = new Style();
            newStyle.StyleId = styleId;
            newStyle.StyleName = new StyleName() { Val = name };
            newStyle.StyleParagraphProperties = new StyleParagraphProperties();
            StyleRunProperties styleRunProperties = new StyleRunProperties();
            RunFonts runFont = new RunFonts() { Ascii = fontName };
            styleRunProperties.RunFonts = runFont;
            styleRunProperties.FontSize = new FontSize() { Val = fontSize };
            newStyle.StyleRunProperties = styleRunProperties;
            newStyle.StyleRunProperties = styleRunProperties;
            return newStyle;
        }
    }
}
