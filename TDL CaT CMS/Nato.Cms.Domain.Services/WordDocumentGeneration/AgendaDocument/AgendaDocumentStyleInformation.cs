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
        /// Identifier for the title style.
        /// </summary>
        public const string TitleStyleId = "TitleStyle";

        /// <summary>
        /// Identifier for the section header style.
        /// </summary>
        public const string SectionHeaderStyleId = "SectionHeaderStyle";

        /// <summary>
        /// Identifier for the striked-through section header style.
        /// </summary>
        public const string SectionHeaderStrikedThroughStyleId = "SectionHeaderStrikedThroughStyle";

        /// <summary>
        /// The level at which the section headers appear in the numbered list.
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
        /// Identifier for the bold striked-through action style.
        /// </summary>
        public const string ActionBoldStrikedThroughStyleId = "ActionBoldStrikedThroughStyle";

        /// <summary>
        /// Identifier for the striked-through action style.
        /// </summary>
        public const string ActionStrikedThroughStyleId = "ActionStrikedThroughStyle";

        /// <summary>
        /// The level at which the actions appear in the numbered list.
        /// </summary>
        public const int ActionLevelIndex = 3;

        /// <summary>
        /// Identifier for the comment style.
        /// </summary>
        public const string CommentStyleId = "CommentStyle";

        /// <summary>
        /// The level at which the comments appear in the numbered list.
        /// </summary>
        public const int CommentLevelIndex = 0;


        public const string ExistingAgendaItemStyleId = "MeetingActionStyle";

        public const string AgendaStrikeThroughReferenceStyleId = "StrikeThroughReference";

        public const string NewAgendaStrikeThroughReferenceStyleId = "StrikeThroughBoldReference";

        public const string NewActionStrikeThroughItemStyleId = "StrikeThroughBoldActionItemStyle";

        public const string ActionStrikeThroughItemStyleId = "StrikeThroughActionItemStyle";

        public const string IndentedNationStyleId = "IndentedNationStyle";

        public const string AgendaReferenceStyleId = "AgendaReferenceStyle";

        public const string NewAgendaReferenceStyleId = "NewAgendaReferenceStyle";

        public const string NewAgendaReferenceStyleLinkId = "NewAgendaReferenceStyleLink";

        public const string AgendaReferenceStyleLinkId = "AgendaReferenceStyleLink";

        public const string NewAgendaItemStyleId = "NewAgendaItemStyle";
    }
}
