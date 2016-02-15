namespace Nato.Cms.Domain.Services.DocumentService.Enums
{
    /// <summary>
    /// Type of template to use when generating documents.
    /// </summary>
    public enum TemplateType
    {
        /// <summary>
        /// A word document.
        /// </summary>
        [ShowOnNewPartial]
        Document, 

        /// <summary>
        /// A spreadsheet document.
        /// </summary>
        [ShowOnNewPartial]
        Spreadsheet, 

        /// <summary>
        /// A presentation document.
        /// </summary>
        Presentation
    }
}
