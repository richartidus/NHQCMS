using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Responsible for adding the numbering styles to the word document
    /// </summary>
    internal class AgendaDocumentNumberingStyler
    {
        /// <summary>
        /// Defines what numbering the section header will use
        /// </summary>
        private const NumberFormatValues SectionHeaderAndAgendaItemNumberingType = NumberFormatValues.Decimal;

        /// <summary>
        /// Defines how the numbering for the top level of the list should be formatted
        /// </summary>
        private const string SectionHeaderLevelText = "%1";

        /// <summary>
        /// The starting number for section header in the agenda document
        /// </summary>
        private const int SectionHeaderStartingNumber = 1;

        /// <summary>
        /// The starting number for the first item in the list
        /// </summary>
        private const int AgendaItemStartingNumber = 1;

        /// <summary>
        /// The formatting for the text for the agenda item
        /// </summary>
        private const string AgendaItemLevelText = "%1.%2";

        /// <summary>
        /// The format text for sub items found under the agenda items
        /// </summary>
        private const string ReferenceLevelText = "(%3)";

        /// <summary>
        /// The start number for the sub items under agenda items
        /// </summary>
        private const int ReferenceLevelStartingNumber = 1;

        /// <summary>
        /// The numbering format for sub item lists of agenda item
        /// </summary>
        private const NumberFormatValues ReferenceAndAgendaActionsFormatType = NumberFormatValues.LowerLetter;

        private const int ActionItemLevelStartingNumber = 1;

        private const string ActionItemLevelText = "(%4)";

        /// <summary>
        /// Creates the numbering defintions for the agenda word document
        /// </summary>
        public void SetUpNumberingDefinitionsPart(WordprocessingDocumentFacade wordDocument)
        {
            AbstractNum documentAbstractNumbering = createAgendaWordDocumentAbstractNumbering();

            // numbering object that will contain the numbering definitions for the document and then append 
            Numbering wordDocumentNumbering = new Numbering();
            wordDocument.AppendAbstractNumbering(documentAbstractNumbering);
            NumberingInstance numberInstance = CreateAgendaWordDocumentNumberingInstance();
            wordDocument.AppendNumberListIntance(numberInstance);
        }

        /// <summary>
        /// Creates the numbering instance for the section header
        /// </summary>
        /// <returns></returns>
        private NumberingInstance CreateAgendaWordDocumentNumberingInstance()
        {
            // these few lines creates a numbering instances object that inherits it's styling from the abstract number list defined for the document           
            NumberingInstance sectionHeaderNumberInstance = new NumberingInstance();
            sectionHeaderNumberInstance.NumberID = AgendaDocumentStyleInformation.AgendaWordDocumentNumberInstanceID;
            sectionHeaderNumberInstance.AbstractNumId = new AbstractNumId()
            {
                Val = AgendaDocumentStyleInformation.AgendaWordDocumentAbstractNumberingID
            };
            return sectionHeaderNumberInstance;
        }

        /// <summary>
        /// Creates the abstract number definition for the section headers
        /// </summary>
        /// <returns></returns>
        private AbstractNum createAgendaWordDocumentAbstractNumbering()
        {
            AbstractNum AgendaWordDocumentAbstractNumbering = new AbstractNum();
            AgendaWordDocumentAbstractNumbering.AbstractNumberId =
                AgendaDocumentStyleInformation.AgendaWordDocumentAbstractNumberingID;

            // define the styling for object at first level (0) of this list.
            Level sectionHeaderLevelStyling = CreateSectionHeaderLevel();
            AgendaWordDocumentAbstractNumbering.AppendChild<Level>(sectionHeaderLevelStyling);
            AgendaWordDocumentAbstractNumbering.AppendChild<Level>(CreateAgendaItemLevel());
            AgendaWordDocumentAbstractNumbering.AppendChild<Level>(CreateReferenceLevel());
            AgendaWordDocumentAbstractNumbering.AppendChild<Level>(CreateActionItemLevel());

            return AgendaWordDocumentAbstractNumbering;
        }

        /// <summary>
        /// Creates a new level object definining the style for the top level of the agenda word list(Section headers)
        /// </summary>
        /// <returns></returns>
        private Level CreateSectionHeaderLevel()
        {
            Level numberingTopLevelStyling =
                CreateNumberingLevelHelper(
                    AgendaDocumentStyleInformation.SectionHeaderLevelIndex, 
                    SectionHeaderLevelText, 
                    SectionHeaderStartingNumber, 
                    SectionHeaderAndAgendaItemNumberingType);
            return numberingTopLevelStyling;
        }

        /// <summary>
        /// Defines the styling information for level two of the number list of the agenda document.  This is for the agenda items
        /// </summary>
        /// <returns></returns>
        private Level CreateAgendaItemLevel()
        {
            Level numberingAgendaItemLevelStyling =
                CreateNumberingLevelHelper(
                    AgendaDocumentStyleInformation.AgendaItemLevelIndex, 
                    AgendaItemLevelText, 
                    AgendaItemStartingNumber, 
                    SectionHeaderAndAgendaItemNumberingType);
            return numberingAgendaItemLevelStyling;
        }

        private Level CreateReferenceLevel()
        {
            Level agendaItemSubLevel = CreateNumberingLevelHelper(
                AgendaDocumentStyleInformation.ReferenceLevelIndex, 
                ReferenceLevelText, 
                ReferenceLevelStartingNumber, 
                ReferenceAndAgendaActionsFormatType);
            return agendaItemSubLevel;
        }

        private Level CreateActionItemLevel()
        {
            Level numberingActionItemLevelStyling =
                CreateNumberingLevelHelper(
                    AgendaDocumentStyleInformation.ActionItemLevelIndex, 
                    ActionItemLevelText, 
                    ActionItemLevelStartingNumber, 
                    ReferenceAndAgendaActionsFormatType);
            return numberingActionItemLevelStyling;
        }

        /// <summary>
        /// Helper function that creates a level using the styling information supplied in the arguments
        /// </summary>
        /// <param name="levelIndex">The level in the numbering list that this level is for</param>
        /// <param name="levelTextFormat">The format in which the text will appear</param>
        /// <param name="startingNumber">The start number for items in the list</param>
        /// <param name="levelFormatType">The format type of the numbering that is displayed</param>
        /// <returns></returns>
        private Level CreateNumberingLevelHelper(
            int levelIndex, 
            string levelTextFormat, 
            int startingNumber, 
            NumberFormatValues levelFormatType)
        {
            Level newLevelStyle = new Level();
            newLevelStyle.LevelIndex = levelIndex;

            // Although the level index starts at zero using it when defining the text starts at one
            newLevelStyle.LevelText = new LevelText() { Val = levelTextFormat };
            newLevelStyle.StartNumberingValue = new StartNumberingValue() { Val = startingNumber };
            newLevelStyle.NumberingFormat = new NumberingFormat() { Val = levelFormatType };
            return newLevelStyle;
        }
    }
}
