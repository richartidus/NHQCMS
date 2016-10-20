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
            document.AppendDocumentDefaultStyle(CreateDocumentDefaultStyle());
            document.AppendStyle(CreateTitleStyle());
            document.AppendStyle(CreateSectionHeaderStyle());
            document.AppendStyle(CreateSectionHeaderStrikedThroughStyle());
            document.AppendStyle(CreateAgendaItemStyle());
            document.AppendStyle(CreateAgendaItemStrikeThroughStyle());
            document.AppendStyle(CreateReferenceTitleStyle());
            document.AppendStyle(CreateReferenceStyle());
            document.AppendStyle(CreateReferenceBoldStyle());
            document.AppendStyle(CreateReferenceBoldStrikeThroughStyle());
            document.AppendStyle(CreateReferenceStrikeThroughStyle());
            document.AppendStyle(CreateActionTitleStyle());
            document.AppendStyle(CreateActionStyle());
            document.AppendStyle(CreateActionBoldStyle());
            document.AppendStyle(CreateActionBoldStrikeThroughStyle());
            document.AppendStyle(CreateActionStrikeThroughStyle());
            document.AppendStyle(CreateCommentStyle());

            document.AppendStyle(CreateMeetingActionStyle());
            document.AppendStyle(CreateAgendaReferenceStyle());
            document.AppendStyle(CreateAgendaStrikeThroughReferenceStyle());
            document.AppendStyle(CreateNewAgendaStrikeThroughReferenceStyle());
            document.AppendStyle(CreateNewAgendaReferenceStyle());
            document.AppendStyle(CreateNewAgendaStyle());
            document.AppendStyle(CreateBoldStrikeMeetingActionStyle());
            document.AppendStyle(CreateStrikeMeetingActionStyle());
            document.AppendStyle(IndentedNationStyle());
            document.AppendStyle(CreateNewAgendaReferenceStyle());
            document.AppendStyle(CreateAgendaReferenceStyleLink());
            document.AppendStyle(NewAgendaReferenceStyleLink());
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
            var runDefaults = new RunPropertiesDefault();
            runDefaults.RunPropertiesBaseStyle = baseRunStyle;
            defaultStyle.RunPropertiesDefault = runDefaults;

            // Create base paragraph style.
            var baseParagraphStyle = new ParagraphPropertiesBaseStyle();

            // Set base paragraph style.
            var paragraphDefaults = new ParagraphPropertiesDefault();
            paragraphDefaults.ParagraphPropertiesBaseStyle = baseParagraphStyle;
            defaultStyle.ParagraphPropertiesDefault = paragraphDefaults;

            return defaultStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for title.
        /// </summary>
        /// <returns>The <see cref="Style"/> for title.</returns>
        private Style CreateTitleStyle()
        {
            // Create the base style.
            var titleStyle = CreateStyleHelper(
                AgendaDocumentStyleInformation.TitleStyleId,
                "Title Style",
                "Arial",
                "28");

            // Set bold.
            titleStyle.StyleRunProperties.AppendChild(new Bold());

            // Set center aligned.
            titleStyle.StyleParagraphProperties.Justification = new Justification { Val = JustificationValues.Center };

            return titleStyle;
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
            headerStyle.StyleRunProperties.AppendChild(new Bold());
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
        private Style CreateSectionHeaderStrikedThroughStyle()
        {
            var headerStyle = CreateBaseSectionHeaderStyle(AgendaDocumentStyleInformation.SectionHeaderStrikedThroughStyleId, "Section Header Striked-Through Style");
            headerStyle.StyleRunProperties.AppendChild(new Strike());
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
            var agendaItemStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.DocumentNumberInstanceID,
                AgendaDocumentStyleInformation.AgendaItemLevelIndex,
                styleIdentifier,
                styleName,
                "Arial",
                "24",
                1.25,
                WordprocessingMLHelper.PointToCemtimetre(14.15),
                WordprocessingMLHelper.PointToCemtimetre(2.8));
            agendaItemStyle.StyleRunProperties.AppendChild(new Bold());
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
        private Style CreateAgendaItemStrikeThroughStyle()
        {
            var agendaItemStyle = CreateBaseAgendaItemStyle(AgendaDocumentStyleInformation.AgendaItemStrikedThroughStyleId, "Agenda Item Striked-Through Style");
            agendaItemStyle.StyleRunProperties.AppendChild(new Strike());
            agendaItemStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.AgendaItemStyleId };
            return agendaItemStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for reference title.
        /// </summary>
        /// <returns>The <see cref="Style"/> for reference title.</returns>
        private Style CreateReferenceTitleStyle()
        {
            // Create the base style.
            var referenceTitleStyle = CreateStyleHelper(
                AgendaDocumentStyleInformation.ReferenceTitleStyleId,
                "Reference Title Style",
                "Arial",
                "24");

            // Set the line spacing.
            referenceTitleStyle.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCemtimetre(6.0)),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCemtimetre(0.0))
            });

            return referenceTitleStyle;
        }

        /// <summary>
        /// Generates a base <see cref="Style"/> for references.
        /// </summary>
        /// <param name="styleIdentifier">The <see cref="Style"/> identifier.</param>
        /// <param name="styleName">The <see cref="Style"/> name.</param>
        /// <returns>The base <see cref="Style"/> for references.</returns>
        private Style CreateBaseReferenceStyle(string styleIdentifier, string styleName)
        {
            var referenceStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.DocumentNumberInstanceID,
                AgendaDocumentStyleInformation.ReferenceLevelIndex,
                styleIdentifier,
                styleName,
                "Arial",
                "24",
                1.25,
                WordprocessingMLHelper.PointToCemtimetre(2.8),
                WordprocessingMLHelper.PointToCemtimetre(2.8));
            referenceStyle.StyleRunProperties.Color = new Color { Val = "365F91" };
            referenceStyle.StyleRunProperties.AppendChild(new Italic());
            return referenceStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for references.
        /// </summary>
        /// <returns>The <see cref="Style"/> for references.</returns>
        private Style CreateReferenceStyle()
        {
            return CreateBaseReferenceStyle(AgendaDocumentStyleInformation.ReferenceStyleId, "Reference Style");
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for bold references.
        /// </summary>
        /// <returns>The <see cref="Style"/> for bold references.</returns>
        private Style CreateReferenceBoldStyle()
        {
            var referenceBoldStyle = CreateBaseReferenceStyle(AgendaDocumentStyleInformation.ReferenceBoldStyleId, "Reference Bold Style");
            referenceBoldStyle.StyleRunProperties.AppendChild(new Bold());
            referenceBoldStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.ReferenceStyleId };
            return referenceBoldStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for bold striked-through references.
        /// </summary>
        /// <returns>The <see cref="Style"/> for bold striked-through references.</returns>
        private Style CreateReferenceBoldStrikeThroughStyle()
        {
            var referenceBoldStyle = CreateBaseReferenceStyle(AgendaDocumentStyleInformation.ReferenceBoldStrikedThroughStyleId, "Reference Bold Striked-Through Style");
            referenceBoldStyle.StyleRunProperties.AppendChild(new Bold());
            referenceBoldStyle.StyleRunProperties.AppendChild(new Strike());
            referenceBoldStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.ReferenceStyleId };
            return referenceBoldStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for striked-through references.
        /// </summary>
        /// <returns>The <see cref="Style"/> for striked-through references.</returns>
        private Style CreateReferenceStrikeThroughStyle()
        {
            var referenceBoldStyle = CreateBaseReferenceStyle(AgendaDocumentStyleInformation.ReferenceStrikedThroughStyleId, "Reference Striked-Through Style");
            referenceBoldStyle.StyleRunProperties.AppendChild(new Strike());
            referenceBoldStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.ReferenceStyleId };
            return referenceBoldStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for action title.
        /// </summary>
        /// <returns>The <see cref="Style"/> for action title.</returns>
        private Style CreateActionTitleStyle()
        {
            // Create the base style.
            var actionTitleStyle = CreateStyleHelper(
                AgendaDocumentStyleInformation.ActionTitleStyleId,
                "Action Title Style",
                "Arial",
                "24");

            // Set the line spacing.
            actionTitleStyle.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCemtimetre(6.0)),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCemtimetre(0.0))
            });

            return actionTitleStyle;
        }

        /// <summary>
        /// Generates a base <see cref="Style"/> for actions.
        /// </summary>
        /// <param name="styleIdentifier">The <see cref="Style"/> identifier.</param>
        /// <param name="styleName">The <see cref="Style"/> name.</param>
        /// <returns>The base <see cref="Style"/> for actions.</returns>
        private Style CreateBaseActionStyle(string styleIdentifier, string styleName)
        {
            var actionStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.DocumentNumberInstanceID,
                AgendaDocumentStyleInformation.ActionLevelIndex,
                styleIdentifier,
                styleName,
                "Arial",
                "24",
                1.25,
                WordprocessingMLHelper.PointToCemtimetre(6.0),
                WordprocessingMLHelper.PointToCemtimetre(6.0));
            return actionStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for actions.
        /// </summary>
        /// <returns>The <see cref="Style"/> for actions.</returns>
        private Style CreateActionStyle()
        {
            return CreateBaseActionStyle(AgendaDocumentStyleInformation.ActionStyleId, "Action Style");
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for bold actions.
        /// </summary>
        /// <returns>The <see cref="Style"/> for bold actions.</returns>
        private Style CreateActionBoldStyle()
        {
            var actionBoldStyle = CreateBaseActionStyle(AgendaDocumentStyleInformation.ActionBoldStyleId, "Action Bold Style");
            actionBoldStyle.StyleRunProperties.AppendChild(new Bold());
            actionBoldStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.ActionStyleId };
            return actionBoldStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for bold striked-through actions.
        /// </summary>
        /// <returns>The <see cref="Style"/> for bold striked-through actions.</returns>
        private Style CreateActionBoldStrikeThroughStyle()
        {
            var actionBoldStyle = CreateBaseActionStyle(AgendaDocumentStyleInformation.ActionBoldStrikedThroughStyleId, "Action Bold Striked-Through Style");
            actionBoldStyle.StyleRunProperties.AppendChild(new Bold());
            actionBoldStyle.StyleRunProperties.AppendChild(new Strike());
            actionBoldStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.ActionStyleId };
            return actionBoldStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for striked-through actions.
        /// </summary>
        /// <returns>The <see cref="Style"/> for striked-through actions.</returns>
        private Style CreateActionStrikeThroughStyle()
        {
            var actionBoldStyle = CreateBaseActionStyle(AgendaDocumentStyleInformation.ActionStrikedThroughStyleId, "Action Striked-Through Style");
            actionBoldStyle.StyleRunProperties.AppendChild(new Strike());
            actionBoldStyle.BasedOn = new BasedOn { Val = AgendaDocumentStyleInformation.ActionStyleId };
            return actionBoldStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for comments.
        /// </summary>
        /// <returns>The <see cref="Style"/> for comments.</returns>
        private Style CreateCommentStyle()
        {
            var commentStyle = CreateNumberedStyleHelper(
                AgendaDocumentStyleInformation.CommentNumberInstanceID,
                AgendaDocumentStyleInformation.CommentLevelIndex,
                AgendaDocumentStyleInformation.CommentStyleId,
                "Comment Style",
                "Arial",
                "24",
                1.25,
                WordprocessingMLHelper.PointToCemtimetre(6.0),
                WordprocessingMLHelper.PointToCemtimetre(0.0));
            return commentStyle;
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
            referenceBaseStyle.StyleRunProperties.AppendChild(new Italic());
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
            style.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(lineSpacingBefore),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(lineSpaceingAfter)
            });

            // Set the line indent.
            var lineIndentInTwips = WordprocessingMLHelper.CentimetreToTwipAsString(indent);
            style.StyleParagraphProperties.AppendChild(new Indentation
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
