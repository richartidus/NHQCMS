namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>Static class Constaining important style information</summary>
    public static class AgendaDocumentStyleInformation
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
        /// Identifier for the section header style.
        /// </summary>
        public const string SectionHeaderStyleId = "SectionHeaderStyle";

        /// <summary>
        /// Identifier for the striked-through section header style.
        /// </summary>
        public const string SectionHeaderStrikedThroughStyleId = "SectionHeaderStrikedThroughStyle";

        /// <summary>
        /// Level in the numbered list that section headers appear at
        /// </summary>
        public const int SectionHeaderLevelIndex = 0;

        /// <summary>
        /// Identifier for the agenda item style.
        /// </summary>
        public const string AgendaItemStyleId = "AgendaItemStyle";

        /// <summary>
        /// Identifier for the striked-through agenda item header style.
        /// </summary>
        public const string AgendaItemStrikedThroughStyleId = "AgendaItemStrikedThroughStyle";

        /// <summary>
        /// The level at which the agenda items appear in the numbered list
        /// </summary>
        public const int AgendaItemLevelIndex = 1;

        /// <summary>
        /// Identifier for the comment style.
        /// </summary>
        public const string CommentStyleId = "CommentStyle";

        /// <summary>
        /// The level at which the comment appear in the numbered list
        /// </summary>
        public const int CommentLevelIndex = 0;


        public const string ExistingAgendaItemStyleId = "MeetingActionStyle";

        public const string ListItemStyleId = "ListItemStyle";

        public const string FreeTextId = "FreeText";

        public const string AgendaStrikeThroughReferenceStyleId = "StrikeThroughReference";

        public const string NewAgendaStrikeThroughReferenceStyleId = "StrikeThroughBoldReference";

        public const string NewActionStrikeThroughItemStyleId = "StrikeThroughBoldActionItemStyle";

        public const string ActionStrikeThroughItemStyleId = "StrikeThroughActionItemStyle";

        public const string IndentedNationStyleId = "IndentedNationStyle";

        /// <summary>
        /// The level index for sub lists of the agenda item
        /// </summary>
        public const int ReferenceLevelIndex = 2;

        public const int ActionLevelIndex = 3;

        public const string NewAgendaReferenceStyleId = "NewAgendaReferenceStyle";

        public const string NewAgendaReferenceStyleLinkId = "NewAgendaReferenceStyleLink";

        public const string AgendaReferenceStyleId = "AgendaReferenceStyle";

        public const string AgendaReferenceStyleLinkId = "AgendaReferenceStyleLink";

        public const string AgendaReferenceHyperLinkStyleID = "AgendaReferenceHyperLinkStyle";

        public const string NewAgendaReferenceHyperLinkStyleID = "NewAgendaReferenceHyperLinkStyle";

        public const string NewAgendaItemStyleId = "NewAgendaItemStyle";
    }
}
