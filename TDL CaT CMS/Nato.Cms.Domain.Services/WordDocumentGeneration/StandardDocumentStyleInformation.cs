namespace Nato.Cms.Domain.Services.WordDocumentGeneration
{
    /// <summary>
    /// Static class containing important style information.
    /// </summary>
    public static class StandardDocumentStyleInformation
    {
        /// <summary>
        /// The document numbering instance (for section headers, agenda items, references, actions).
        /// </summary>
        public const int DocumentNumberInstanceID = 1;

        /// <summary>
        /// The comment numbering instance (seperate from rest of document).
        /// </summary>
        public const int CommentNumberInstanceID = 2;

        /// <summary>
        /// Identifier for the title style.
        /// </summary>
        public const string TitleStyleId = "TitleStyle";

        /// <summary>
        /// Identifier for the title header style.
        /// </summary>
        public const string TitleHeaderStyleId = "TitleHeaderStyle";

        /// <summary>
        /// Identifier for the section header style.
        /// </summary>
        public const string SectionHeaderStyleId = "SectionHeaderStyle";

        /// <summary>
        /// The level at which the section headers appear in the numbered list.
        /// </summary>
        public const int SectionHeaderLevelIndex = 0;

        /// <summary>
        /// Identifier for the agenda item style.
        /// </summary>
        public const string AgendaItemStyleId = "AgendaItemStyle";

        /// <summary>
        /// The level at which the agenda items appear in the numbered list.
        /// </summary>
        public const int AgendaItemLevelIndex = 1;

        /// <summary>
        /// Identifier for the reference title style.
        /// </summary>
        public const string ReferenceTitleStyleId = "ReferenceTitleStyle";

        /// <summary>
        /// Identifier for the reference style.
        /// </summary>
        public const string ReferenceStyleId = "ReferenceStyle";

        /// <summary>
        /// Identifier for the bold reference style.
        /// </summary>
        public const string ReferenceBoldStyleId = "ReferenceBoldStyle";

        /// <summary>
        /// Identifier for the bold striked-through reference style.
        /// </summary>
        public const string ReferenceBoldStrikedThroughStyleId = "ReferenceBoldStrikedThroughStyle";

        /// <summary>
        /// Identifier for the striked-through reference style.
        /// </summary>
        public const string ReferenceStrikedThroughStyleId = "ReferenceStrikedThroughStyle";

        /// <summary>
        /// The level at which the references appear in the numbered list.
        /// </summary>
        public const int ReferenceLevelIndex = 2;

        /// <summary>
        /// Identifier for the action title style.
        /// </summary>
        public const string ActionTitleStyleId = "ActionTitleStyle";

        /// <summary>
        /// Identifier for the action style.
        /// </summary>
        public const string ActionStyleId = "ActionStyle";

        /// <summary>
        /// Identifier for the bold action style.
        /// </summary>
        public const string ActionBoldStyleId = "ActionBoldStyle";

        /// <summary>
        /// The level at which the actions appear in the numbered list.
        /// </summary>
        public const int ActionLevelIndex = 3;

        /// <summary>
        /// Identifier for the action item detail style.
        /// </summary>
        public const string ActionItemDetailStyleId = "ActionItemDetailStyle";

        /// <summary>
        /// Identifier for the action item detail bold style.
        /// </summary>
        public const string ActionItemDetailBoldStyleId = "ActionItemDetailBoldStyle";

        /// <summary>
        /// Identifier for the comment style.
        /// </summary>
        public const string CommentStyleId = "CommentStyle";

        /// <summary>
        /// The level at which the comments appear in the numbered list.
        /// </summary>
        public const int CommentLevelIndex = 0;

        /// <summary>
        /// Identifier for the table header style.
        /// </summary>
        public const string TableHeaderStyleId = "TableHeaderStyle";

        /// <summary>
        /// Identifier for the table header centered style.
        /// </summary>
        public const string TableHeaderCenteredStyleId = "TableHeaderCenteredStyle";

        /// <summary>
        /// Identifier for the table header centered (red font) style.
        /// </summary>
        public const string TableHeaderCenteredRedStyleId = "TableHeaderCenteredRedStyle";

        /// <summary>
        /// Identifier for the table sub-header style.
        /// </summary>
        public const string TableSubHeaderStyleId = "TableSubHeaderStyle";

        /// <summary>
        /// Identifier for the table sub-header collection style.
        /// </summary>
        public const string TableSubHeaderCollectionStyleId = "TableSubHeaderCollectionStyle";

        /// <summary>
        /// Identifier for the table sub-header collection item style.
        /// </summary>
        public const string TableSubHeaderCollectionItemStyleId = "TableSubHeaderCollectionItemStyle";

        /// <summary>
        /// Identifier for the table cell centered style.
        /// </summary>
        public const string TableCellCenteredStyleId = "TableCellCenteredStyle";

        /// <summary>
        /// Identifier for the table cell bold style.
        /// </summary>
        public const string TableCellBoldStyleId = "TableCellBoldStyle";

        /// <summary>
        /// Identifier for the table cell centered bold style.
        /// </summary>
        public const string TableCellCenteredBoldStyleId = "TableCellCenteredBoldStyle";

        /// <summary>
        /// Identifier for the table cell centered bold red style.
        /// </summary>
        public const string TableCellCenteredBoldRedStyleId = "TableCellCenteredBoldRedStyle";

        /// <summary>
        /// Identifier for the table cell centered bold green style.
        /// </summary>
        public const string TableCellCenteredBoldGreenStyleId = "TableCellCenteredBoldGreenStyle";

        /// <summary>
        /// Identifier for the table cell centered status style.
        /// </summary>
        public const string TableCellCenteredStatusStyleId = "TableCellCenteredStatusStyleId";
    }
}
