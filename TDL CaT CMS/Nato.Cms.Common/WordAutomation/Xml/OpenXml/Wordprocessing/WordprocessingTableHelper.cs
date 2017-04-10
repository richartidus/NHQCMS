using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Common.WordAutomation.Xml.OpenXml.Wordprocessing
{
    /// <summary>
    /// Responsible for adding the table styles to a document.
    /// </summary>
    public static class WordprocessingTableHelper
    {
        /// <summary>
        /// Generates the <see cref="TableCellBorders"/>.
        /// </summary>
        /// <returns>The populated <see cref="TableCellBorders"/>.</returns>
        public static TableCellBorders GenerateTableCellAllBorders()
        {
            return new TableCellBorders
            {
                TopBorder = new TopBorder() { Val = BorderValues.Single, Color = "000000" },
                BottomBorder = new BottomBorder() { Val = BorderValues.Single, Color = "000000" },
                LeftBorder = new LeftBorder() { Val = BorderValues.Single, Color = "000000" },
                RightBorder = new RightBorder() { Val = BorderValues.Single, Color = "000000" }
            };
        }

        /// <summary>
        /// Generates the <see cref="TableCellBorders"/>.
        /// </summary>
        /// <returns>The populated <see cref="TableCellBorders"/>.</returns>
        public static TableCellBorders GenerateTableCellTopBottomBorders()
        {
            return new TableCellBorders
            {
                TopBorder = new TopBorder() { Val = BorderValues.Single, Color = "000000" },
                BottomBorder = new BottomBorder() { Val = BorderValues.Single, Color = "000000" }
            };
        }

        /// <summary>
        /// Generates the <see cref="TableCellProperties"/> for table headers.
        /// </summary>
        /// <param name="borders">The <see cref="TableCellBorders"/> to use.</param>
        /// <param name="verticalAlignment">The <see cref="TableVerticalAlignmentValues"/> to use.</param>
        /// <returns>The populated <see cref="TableCellProperties"/> for table headers.</returns>
        public static TableCellProperties GenerateTableHeaderCell(TableCellBorders borders, TableVerticalAlignmentValues verticalAlignment)
        {
            return new TableCellProperties
            {
                Shading = new Shading() { Fill = "CCCCCC" },
                TableCellBorders = borders,
                TableCellVerticalAlignment = new TableCellVerticalAlignment() { Val = verticalAlignment }
            };
        }

        /// <summary>
        /// Generates the <see cref="TableCellProperties"/> for table headers.
        /// </summary>
        /// <param name="borders">The <see cref="TableCellBorders"/> to use.</param>
        /// <param name="verticalAlignment">The <see cref="TableVerticalAlignmentValues"/> to use.</param>
        /// <param name="width">The cell width to use.</param>
        /// <returns>The populated <see cref="TableCellProperties"/> for table headers.</returns>
        public static TableCellProperties GenerateTableHeaderCell(TableCellBorders borders, TableVerticalAlignmentValues verticalAlignment, double width)
        {
            return new TableCellProperties
            {
                Shading = new Shading() { Fill = "CCCCCC" },
                TableCellBorders = borders,
                TableCellVerticalAlignment = new TableCellVerticalAlignment() { Val = verticalAlignment },
                TableCellWidth = new TableCellWidth() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(width) }
            };
        }

        /// <summary>
        /// Generates the base <see cref="TableCellProperties"/>.
        /// </summary>
        /// <param name="borders">The <see cref="TableCellBorders"/> to use.</param>
        /// <param name="verticalAlignment">The <see cref="TableVerticalAlignmentValues"/> to use.</param>
        /// <returns>The populated base <see cref="TableCellProperties"/>.</returns>
        public static TableCellProperties GenerateTableCellProperties(TableCellBorders borders, TableVerticalAlignmentValues verticalAlignment)
        {
            return new TableCellProperties
            {
                TableCellBorders = borders,
                TableCellVerticalAlignment = new TableCellVerticalAlignment() { Val = verticalAlignment }
            };
        }

        /// <summary>
        /// Generates the base <see cref="TableCellProperties"/>.
        /// </summary>
        /// <param name="borders">The <see cref="TableCellBorders"/> to use.</param>
        /// <param name="verticalAlignment">The <see cref="TableVerticalAlignmentValues"/> to use.</param>
        /// <param name="width">The cell width to use.</param>
        /// <returns>The populated base <see cref="TableCellProperties"/>.</returns>
        public static TableCellProperties GenerateTableCellProperties(TableCellBorders borders, TableVerticalAlignmentValues verticalAlignment, double width)
        {
            return new TableCellProperties
            {
                TableCellBorders = borders,
                TableCellVerticalAlignment = new TableCellVerticalAlignment() { Val = verticalAlignment },
                TableCellWidth = new TableCellWidth() { Width = WordprocessingMLHelper.CentimetreToTwipAsString(width) },
            };
        }
    }
}
