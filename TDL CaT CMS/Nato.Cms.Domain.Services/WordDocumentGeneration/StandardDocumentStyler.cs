using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    /// <summary>
    /// Defines all the <see cref="Style"/>s for the standard document.
    /// </summary>
    internal class StandardDocumentStyler : IDocumentStyler
    {
        /// <summary>
        /// Default font.
        /// </summary>
        private string _defaultFont = "Arial";

        /// <summary>
        /// Default font size.
        /// </summary>
        private string _defaultFontSize = "24";

        /// <summary>
        /// Appends the <see cref="Style"/>s to the document.
        /// </summary>
        /// <param name="document">The document to append <see cref="Style"/>s to.</param>
        /// <param name="defaultFont">The default font.</param>
        /// <param name="defaultFontSize">The default font size.</param>
        public virtual void AppendStylesToDocument(WordprocessingDocumentFacade document, string defaultFont = "Arial", string defaultFontSize = "24")
        {
            _defaultFont = defaultFont;
            _defaultFontSize = defaultFontSize;

            document.AppendDocumentDefaultStyle(CreateDocumentDefaultStyle());
            document.AppendStyle(CreateTitleStyle());
            document.AppendStyle(CreateTitleHeaderStyle());

            // Agenda/Record styles.
            document.AppendStyle(CreateSectionHeaderStyle());
            document.AppendStyle(CreateAgendaItemStyle());
            document.AppendStyle(CreateReferenceTitleStyle());
            document.AppendStyle(CreateReferenceStyle());
            document.AppendStyle(CreateReferenceBoldStyle());
            document.AppendStyle(CreateReferenceBoldStrikeThroughStyle());
            document.AppendStyle(CreateReferenceStrikeThroughStyle());
            document.AppendStyle(CreateActionTitleStyle());
            document.AppendStyle(CreateActionStyle());
            document.AppendStyle(CreateActionBoldStyle());
            document.AppendStyle(CreateActionItemDetailStyle());
            document.AppendStyle(CreateActionItemDetailBoldStyle());
            document.AppendStyle(CreateCommentStyle());

            // Table styles.
            document.AppendStyle(CreateTableHeaderStyle());
            document.AppendStyle(CreateTableHeaderCenteredStyle());
            document.AppendStyle(CreateTableHeaderCenteredRedStyle());
            document.AppendStyle(CreateTableSubHeaderStyle());
            document.AppendStyle(CreateTableSubHeaderCollectionStyle());
            document.AppendStyle(CreateTableSubHeaderCollectionItemStyle());
            document.AppendStyle(CreateTableCellCenteredStyle());
            document.AppendStyle(CreateTableCellBoldStyle());
            document.AppendStyle(CreateTableCellCenteredBoldStyle());
            document.AppendStyle(CreateTableCellCenteredBoldRedStyle());
            document.AppendStyle(CreateTableCellCenteredBoldGreenStyle());
            document.AppendStyle(CreateTableCellCenteredStatusStyle());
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
            baseRunStyle.FontSize = new FontSize() { Val = _defaultFontSize };
            baseRunStyle.RunFonts = new RunFonts() { Ascii = _defaultFont };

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
                StandardDocumentStyleInformation.TitleStyleId,
                "Title Style",
                _defaultFont,
                _defaultFontSize);

            // Set bold.
            titleStyle.StyleRunProperties.AppendChild(new Bold());

            // Set center aligned.
            titleStyle.StyleParagraphProperties.Justification = new Justification { Val = JustificationValues.Center };

            return titleStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for header title.
        /// </summary>
        /// <returns>The <see cref="Style"/> for header title.</returns>
        private Style CreateTitleHeaderStyle()
        {
            // Create the base style.
            var titleStyle = CreateTitleStyle();

            // Set the style identifier/name.
            titleStyle.StyleId = StandardDocumentStyleInformation.TitleHeaderStyleId;
            titleStyle.StyleName = new StyleName() { Val = "Title Large Style" };
            titleStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.TitleStyleId };

            // Set the font size and line spacing.
            titleStyle.StyleRunProperties.FontSize = new FontSize() { Val = "36" };
            titleStyle.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(0.0)),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(12.0))
            });

            return titleStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for section headers.
        /// </summary>
        /// <returns>The <see cref="Style"/> for section headers.</returns>
        private Style CreateSectionHeaderStyle()
        {
            var sectionHeaderStyle = CreateNumberedStyleHelper(
                StandardDocumentStyleInformation.DocumentNumberInstanceID,
                StandardDocumentStyleInformation.SectionHeaderLevelIndex,
                StandardDocumentStyleInformation.SectionHeaderStyleId,
                "Section Header Style",
                _defaultFont,
                _defaultFontSize,
                1.25,
                WordprocessingMLHelper.PointToCentimetre(18.0),
                WordprocessingMLHelper.PointToCentimetre(6.0));
            sectionHeaderStyle.StyleRunProperties.AppendChild(new Bold());
            return sectionHeaderStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for agenda items.
        /// </summary>
        /// <returns>The <see cref="Style"/> for agenda items.</returns>
        private Style CreateAgendaItemStyle()
        {
            var agendaItemStyle = CreateNumberedStyleHelper(
                StandardDocumentStyleInformation.DocumentNumberInstanceID,
                StandardDocumentStyleInformation.AgendaItemLevelIndex,
                StandardDocumentStyleInformation.AgendaItemStyleId,
                "Agenda Item Style",
                _defaultFont,
                _defaultFontSize,
                1.25,
                WordprocessingMLHelper.PointToCentimetre(14.15),
                WordprocessingMLHelper.PointToCentimetre(2.8));
            agendaItemStyle.StyleRunProperties.AppendChild(new Bold());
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
                StandardDocumentStyleInformation.ReferenceTitleStyleId,
                "Reference Title Style",
                _defaultFont,
                _defaultFontSize);

            // Set the line spacing.
            referenceTitleStyle.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(6.0)),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(0.0))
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
                StandardDocumentStyleInformation.DocumentNumberInstanceID,
                StandardDocumentStyleInformation.ReferenceLevelIndex,
                styleIdentifier,
                styleName,
                _defaultFont,
                _defaultFontSize,
                1.25,
                WordprocessingMLHelper.PointToCentimetre(2.8),
                WordprocessingMLHelper.PointToCentimetre(2.8));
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
            return CreateBaseReferenceStyle(StandardDocumentStyleInformation.ReferenceStyleId, "Reference Style");
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for bold references.
        /// </summary>
        /// <returns>The <see cref="Style"/> for bold references.</returns>
        private Style CreateReferenceBoldStyle()
        {
            var referenceBoldStyle = CreateBaseReferenceStyle(StandardDocumentStyleInformation.ReferenceBoldStyleId, "Reference Bold Style");
            referenceBoldStyle.StyleRunProperties.AppendChild(new Bold());
            referenceBoldStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.ReferenceStyleId };
            return referenceBoldStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for bold striked-through references.
        /// </summary>
        /// <returns>The <see cref="Style"/> for bold striked-through references.</returns>
        private Style CreateReferenceBoldStrikeThroughStyle()
        {
            var referenceBoldStyle = CreateBaseReferenceStyle(StandardDocumentStyleInformation.ReferenceBoldStrikedThroughStyleId, "Reference Bold Striked-Through Style");
            referenceBoldStyle.StyleRunProperties.AppendChild(new Bold());
            referenceBoldStyle.StyleRunProperties.AppendChild(new Strike());
            referenceBoldStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.ReferenceStyleId };
            return referenceBoldStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for striked-through references.
        /// </summary>
        /// <returns>The <see cref="Style"/> for striked-through references.</returns>
        private Style CreateReferenceStrikeThroughStyle()
        {
            var referenceBoldStyle = CreateBaseReferenceStyle(StandardDocumentStyleInformation.ReferenceStrikedThroughStyleId, "Reference Striked-Through Style");
            referenceBoldStyle.StyleRunProperties.AppendChild(new Strike());
            referenceBoldStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.ReferenceStyleId };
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
                StandardDocumentStyleInformation.ActionTitleStyleId,
                "Action Title Style",
                _defaultFont,
                _defaultFontSize);

            // Set the line spacing.
            actionTitleStyle.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(6.0)),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(0.0))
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
                StandardDocumentStyleInformation.DocumentNumberInstanceID,
                StandardDocumentStyleInformation.ActionLevelIndex,
                styleIdentifier,
                styleName,
                _defaultFont,
                _defaultFontSize,
                1.25,
                WordprocessingMLHelper.PointToCentimetre(6.0),
                WordprocessingMLHelper.PointToCentimetre(6.0));
            return actionStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for actions.
        /// </summary>
        /// <returns>The <see cref="Style"/> for actions.</returns>
        private Style CreateActionStyle()
        {
            return CreateBaseActionStyle(StandardDocumentStyleInformation.ActionStyleId, "Action Style");
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for bold actions.
        /// </summary>
        /// <returns>The <see cref="Style"/> for bold actions.</returns>
        private Style CreateActionBoldStyle()
        {
            var actionBoldStyle = CreateBaseActionStyle(StandardDocumentStyleInformation.ActionBoldStyleId, "Action Bold Style");
            actionBoldStyle.StyleRunProperties.AppendChild(new Bold());
            actionBoldStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.ActionStyleId };
            return actionBoldStyle;
        }

        /// <summary>
        /// Generates a base <see cref="Style"/> for action item details.
        /// </summary>
        /// <param name="styleIdentifier">The <see cref="Style"/> identifier.</param>
        /// <param name="styleName">The <see cref="Style"/> name.</param>
        /// <returns>The base <see cref="Style"/> for action item details.</returns>
        private Style CreateBaseActionItemDetailStyle(string styleIdentifier, string styleName)
        {
            // Create the base style.
            var actionItemDetailStyle = CreateStyleHelper(
                styleIdentifier,
                styleName,
                _defaultFont,
                _defaultFontSize);

            // Set the line indent.
            actionItemDetailStyle.StyleParagraphProperties.AppendChild(new Indentation
            {
                Left = WordprocessingMLHelper.CentimetreToTwipAsString(1.25)
            });

            // Set the line spacing.
            actionItemDetailStyle.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(6.0)),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(0.0))
            });

            return actionItemDetailStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for action item details.
        /// </summary>
        /// <returns>The <see cref="Style"/> for action item details.</returns>
        private Style CreateActionItemDetailStyle()
        {
            return CreateBaseActionItemDetailStyle(StandardDocumentStyleInformation.ActionItemDetailStyleId, "Action Item Detail Style");
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for bold action item details.
        /// </summary>
        /// <returns>The <see cref="Style"/> for bold action item details.</returns>
        private Style CreateActionItemDetailBoldStyle()
        {
            var actionItemDetailStyle = CreateBaseActionItemDetailStyle(StandardDocumentStyleInformation.ActionItemDetailBoldStyleId, "Action Item Detail Bold Style");
            actionItemDetailStyle.StyleRunProperties.AppendChild(new Bold());
            actionItemDetailStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.ActionItemDetailStyleId };
            return actionItemDetailStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for comments.
        /// </summary>
        /// <returns>The <see cref="Style"/> for comments.</returns>
        private Style CreateCommentStyle()
        {
            var commentStyle = CreateNumberedStyleHelper(
                StandardDocumentStyleInformation.CommentNumberInstanceID,
                StandardDocumentStyleInformation.CommentLevelIndex,
                StandardDocumentStyleInformation.CommentStyleId,
                "Comment Style",
                _defaultFont,
                _defaultFontSize,
                1.25,
                WordprocessingMLHelper.PointToCentimetre(6.0),
                WordprocessingMLHelper.PointToCentimetre(0.0));
            return commentStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table header.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table header.</returns>
        private Style CreateTableHeaderStyle()
        {
            // Create the base style.
            var tableHeaderStyle = CreateStyleHelper(
                StandardDocumentStyleInformation.TableHeaderStyleId,
                "Table Header Style",
                _defaultFont,
                _defaultFontSize);

            // Set bold.
            tableHeaderStyle.StyleRunProperties.AppendChild(new Bold());

            return tableHeaderStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table header centered.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table header centered.</returns>
        private Style CreateTableHeaderCenteredStyle()
        {
            // Create the base style.
            var tableHeaderStyle = CreateTableHeaderStyle();

            // Set the style identifier/name.
            tableHeaderStyle.StyleId = StandardDocumentStyleInformation.TableHeaderCenteredStyleId;
            tableHeaderStyle.StyleName = new StyleName() { Val = "Table Header Centered Style" };
            tableHeaderStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.TableHeaderStyleId };

            // Set center aligned.
            tableHeaderStyle.StyleRunProperties.AppendChild(new Bold());
            tableHeaderStyle.StyleParagraphProperties.AppendChild(new Justification() { Val = JustificationValues.Center });

            return tableHeaderStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table header.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table header.</returns>
        private Style CreateTableHeaderCenteredRedStyle()
        {
            // Create the base style.
            var tableHeaderStyle = CreateTableHeaderCenteredStyle();

            // Set the style identifier/name.
            tableHeaderStyle.StyleId = StandardDocumentStyleInformation.TableHeaderCenteredRedStyleId;
            tableHeaderStyle.StyleName = new StyleName() { Val = "Table Header Centered Red Style" };
            tableHeaderStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.TableHeaderCenteredStyleId };

            // Set colour.
            tableHeaderStyle.StyleRunProperties.AppendChild(new Color() { Val = "FF0000" });

            return tableHeaderStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table sub-header.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table sub-header.</returns>
        private Style CreateTableSubHeaderStyle()
        {
            // Create the base style.
            var tableHeaderStyle = CreateStyleHelper(
                StandardDocumentStyleInformation.TableSubHeaderStyleId,
                "Table Sub-Header Style",
                _defaultFont,
                _defaultFontSize);

            // Set bold, colour and center aligned.
            tableHeaderStyle.StyleRunProperties.AppendChild(new Bold());
            tableHeaderStyle.StyleRunProperties.AppendChild(new Color() { Val = "CCCCCC" });
            tableHeaderStyle.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(10.0)),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(8.0))
            });

            return tableHeaderStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table collection sub-header.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table collection sub-header.</returns>
        private Style CreateTableSubHeaderCollectionStyle()
        {
            // Create the base style.
            var tableHeaderStyle = CreateStyleHelper(
                StandardDocumentStyleInformation.TableSubHeaderCollectionStyleId,
                "Table Sub-Header Collection Style",
                _defaultFont,
                _defaultFontSize);

            // Set bold, colour and center aligned.
            tableHeaderStyle.StyleRunProperties.AppendChild(new Bold());
            tableHeaderStyle.StyleRunProperties.AppendChild(new Color() { Val = "FFFFFF" });
            tableHeaderStyle.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(10.0)),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(0.0))
            });

            return tableHeaderStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table collection item sub-header.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table collection item sub-header.</returns>
        private Style CreateTableSubHeaderCollectionItemStyle()
        {
            // Create the base style.
            var tableHeaderStyle = CreateStyleHelper(
                StandardDocumentStyleInformation.TableSubHeaderCollectionItemStyleId,
                "Table Sub-Header Collection Item Style",
                _defaultFont,
                _defaultFontSize);

            // Set bold, colour and center aligned.
            tableHeaderStyle.StyleRunProperties.AppendChild(new Bold());
            tableHeaderStyle.StyleParagraphProperties.AppendChild(new SpacingBetweenLines
            {
                Before = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(10.0)),
                After = WordprocessingMLHelper.CentimetreToTwipAsString(WordprocessingMLHelper.PointToCentimetre(0.0))
            });

            return tableHeaderStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table cell bold.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table cell bold.</returns>
        private Style CreateTableCellCenteredStyle()
        {
            // Create the base style.
            var tableCellStyle = CreateStyleHelper(
                StandardDocumentStyleInformation.TableCellCenteredStyleId,
                "Table Cell Centered Style",
                _defaultFont,
                _defaultFontSize);

            // Set center aligned.
            tableCellStyle.StyleParagraphProperties.AppendChild(new Justification() { Val = JustificationValues.Center });

            return tableCellStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table cell bold.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table cell bold.</returns>
        private Style CreateTableCellBoldStyle()
        {
            // Create the base style.
            var tableCellStyle = CreateStyleHelper(
                StandardDocumentStyleInformation.TableCellBoldStyleId,
                "Table Cell Bold Style",
                _defaultFont,
                _defaultFontSize);

            // Set bold.
            tableCellStyle.StyleRunProperties.AppendChild(new Bold());

            return tableCellStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table cell centered bold.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table cell centered bold.</returns>
        private Style CreateTableCellCenteredBoldStyle()
        {
            // Create the base style.
            var tableCellStyle = CreateTableCellBoldStyle();

            // Set the style identifier/name.
            tableCellStyle.StyleId = StandardDocumentStyleInformation.TableCellCenteredBoldStyleId;
            tableCellStyle.StyleName = new StyleName() { Val = "Table Cell Centered Bold Style" };
            tableCellStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.TableCellBoldStyleId };

            // Set center aligned.
            tableCellStyle.StyleParagraphProperties.AppendChild(new Justification() { Val = JustificationValues.Center });

            return tableCellStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table cell centered bold red.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table cell centered bold red.</returns>
        private Style CreateTableCellCenteredBoldRedStyle()
        {
            // Create the base style.
            var tableCellStatusStyle = CreateTableCellCenteredBoldStyle();

            // Set the style identifier/name.
            tableCellStatusStyle.StyleId = StandardDocumentStyleInformation.TableCellCenteredBoldRedStyleId;
            tableCellStatusStyle.StyleName = new StyleName() { Val = "Table Cell Centered Bold Red Style" };
            tableCellStatusStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.TableCellCenteredBoldStyleId };

            // Set colour.
            tableCellStatusStyle.StyleRunProperties.AppendChild(new Color() { Val = "FF0000" });

            return tableCellStatusStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table cell centered bold green.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table cell centered bold green.</returns>
        private Style CreateTableCellCenteredBoldGreenStyle()
        {
            // Create the base style.
            var tableCellStatusStyle = CreateTableCellCenteredBoldStyle();

            // Set the style identifier/name.
            tableCellStatusStyle.StyleId = StandardDocumentStyleInformation.TableCellCenteredBoldGreenStyleId;
            tableCellStatusStyle.StyleName = new StyleName() { Val = "Table Cell Centered Bold Green Style" };
            tableCellStatusStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.TableCellCenteredBoldStyleId };

            // Set colour.
            tableCellStatusStyle.StyleRunProperties.AppendChild(new Color() { Val = "A3B86C" });

            return tableCellStatusStyle;
        }

        /// <summary>
        /// Generates a <see cref="Style"/> for table cell centered status.
        /// </summary>
        /// <returns>The <see cref="Style"/> for table cell centered status.</returns>
        private Style CreateTableCellCenteredStatusStyle()
        {
            // Create the base style.
            var tableCellStatusStyle = CreateTableCellCenteredBoldStyle();

            // Set the style identifier/name.
            tableCellStatusStyle.StyleId = StandardDocumentStyleInformation.TableCellCenteredStatusStyleId;
            tableCellStatusStyle.StyleName = new StyleName() { Val = "Table Cell Centered Status Style" };
            tableCellStatusStyle.BasedOn = new BasedOn { Val = StandardDocumentStyleInformation.TableCellCenteredBoldStyleId };

            // Set caps and colour.
            tableCellStatusStyle.StyleRunProperties.AppendChild(new Caps());
            tableCellStatusStyle.StyleRunProperties.AppendChild(new Color() { Val = "FF0000" });

            return tableCellStatusStyle;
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
