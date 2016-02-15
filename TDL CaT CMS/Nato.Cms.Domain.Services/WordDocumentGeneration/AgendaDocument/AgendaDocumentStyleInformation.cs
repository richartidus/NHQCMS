namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>Static class Constaining important style information</summary>
    public static class AgendaDocumentStyleInformation
    {
        public const string SectionHeaderStyleId = "SectionHeaderStyle";

        public const string SectionStrikeThroughHeaderStyleId = "StrikedThroughHeaderStyle";

        public const string AgendaItemStyleId = "AgendaItemStyle";

        public const string ExistingAgendaItemStyleId = "MeetingActionStyle";



        public const string AgendaStrikeThroughItemStyleId = "AgendaStrikeThroughItemStyle";

        public const string ListItemStyleId = "ListItemStyle";

        public const string FreeTextId = "FreeText";

        public const string AgendaStrikeThroughReferenceStyleId = "StrikeThroughReference";

        public const string NewAgendaStrikeThroughReferenceStyleId = "StrikeThroughBoldReference";

        public const string NewActionStrikeThroughItemStyleId = "StrikeThroughBoldActionItemStyle";

        public const string ActionStrikeThroughItemStyleId = "StrikeThroughActionItemStyle";

        public const string IndentedNationStyleId = "IndentedNationStyle";
        
        /// <summary>
        /// The ID for the abstract numbering object for the word document
        /// </summary>
        public const int AgendaWordDocumentAbstractNumberingID = 1;

        /// <summary>
        /// ID number for the section header number instance
        /// </summary>
        public const int AgendaWordDocumentNumberInstanceID = 1;

        /// <summary>
        /// Level in the numbered list that section headers appear at
        /// </summary>
        public const int SectionHeaderLevelIndex = 0;

        /// <summary>
        /// The level at which the agenda items appear in the numbered list 
        /// </summary>
        public const int AgendaItemLevelIndex = 1;

        /// <summary>
        /// The level index for sub lists of the agenda item
        /// </summary>
        public const int ReferenceLevelIndex = 2;

        public const int ActionItemLevelIndex = 3;
        
        public const string NewAgendaReferenceStyleId = "NewAgendaReferenceStyle";

        public const string NewAgendaReferenceStyleLinkId = "NewAgendaReferenceStyleLink";

        public const string AgendaReferenceStyleId = "AgendaReferenceStyle";

        public const string AgendaReferenceStyleLinkId = "AgendaReferenceStyleLink";


        public const string AgendaReferenceHyperLinkStyleID = "AgendaReferenceHyperLinkStyle";

        public const string NewAgendaReferenceHyperLinkStyleID = "NewAgendaReferenceHyperLinkStyle";

        public const string NewAgendaItemStyleId = "NewAgendaItemStyle";

    }
}
