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
        public static TableCellBorders GenerateTableCellBorders()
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
        /// Generates the <see cref="TableCellProperties"/> for table headers.
        /// </summary>
        /// <returns>The populated <see cref="TableCellProperties"/> for table headers.</returns>
        public static TableCellProperties GenerateTableHeaderCell()
        {
            return new TableCellProperties
            {
                Shading = new Shading() { Fill = "CCCCCC" },
                TableCellBorders = GenerateTableCellBorders(),
                TableCellVerticalAlignment = new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }
            };
        }

        /// <summary>
        /// Generates the base <see cref="TableCellProperties"/>.
        /// </summary>
        /// <returns>The populated base <see cref="TableCellProperties"/>.</returns>
        public static TableCellProperties GenerateBaseTableCellProperties()
        {
            return new TableCellProperties
            {
                TableCellBorders = GenerateTableCellBorders(),
                TableCellVerticalAlignment = new TableCellVerticalAlignment() { Val = TableVerticalAlignmentValues.Center }
            };
        }
    }
}
