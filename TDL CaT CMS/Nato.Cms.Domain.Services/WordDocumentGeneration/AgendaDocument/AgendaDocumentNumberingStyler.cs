using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument
{
    /// <summary>
    /// Responsible for adding the numbering styles to a document.
    /// </summary>
    internal class AgendaDocumentNumberingStyler
    {
        /// <summary>
        /// The starting number for lists.
        /// </summary>
        private const int StartingNumber = 1;

        /// <summary>
        /// The section header numbering type.
        /// </summary>
        private const NumberFormatValues SectionHeadersNumberingType = NumberFormatValues.Decimal;

        /// <summary>
        /// The section header numbering format.
        /// </summary>
        private const string SectionHeadersNumberingFormat = "%1";

        /// <summary>
        /// The agenda item numbering type.
        /// </summary>
        private const NumberFormatValues AgendaItemsNumberingType = NumberFormatValues.Decimal;

        /// <summary>
        /// The agenda item numbering format.
        /// </summary>
        private const string AgendaItemsNumberingFormat = "%1.%2";

        /// <summary>
        /// The reference numbering type.
        /// </summary>
        private const NumberFormatValues ReferencesNumberingType = NumberFormatValues.LowerLetter;

        /// <summary>
        /// The reference numbering format.
        /// </summary>
        private const string ReferencesNumberingFormat = "(%3)";

        /// <summary>
        /// The action numbering type.
        /// </summary>
        private const NumberFormatValues ActionsNumberingType = NumberFormatValues.LowerLetter;

        /// <summary>
        /// The action numbering format.
        /// </summary>
        private const string ActionsNumberingFormat = "(%4)";

        /// <summary>
        /// The comment numbering type.
        /// </summary>
        private const NumberFormatValues CommentsNumberingType = NumberFormatValues.Decimal;

        /// <summary>
        /// The comment numbering format.
        /// </summary>
        private const string CommentsNumberingFormat = "(%1)";

        /// <summary>
        /// Sets up the numbering definitions for the document.
        /// </summary>
        /// <param name="wordDocument">The word document to apply the numbering definitions to.</param>
        public void SetUpNumberingDefinitionsPart(WordprocessingDocumentFacade wordDocument)
        {
            wordDocument.AppendAbstractNumbering(CreateDocumentAbstractNumbering());
            wordDocument.AppendAbstractNumbering(CreateDocumentCommentsAbstractNumbering());

            wordDocument.AppendNumberListIntance(CreateDocumentNumberingInstance());
            wordDocument.AppendNumberListIntance(CreateDocumentCommentsNumberingInstance());
        }

        /// <summary>
        /// Creates the abstract number definition for a document.
        /// </summary>
        /// <returns>The abstract number definition for a document.</returns>
        private AbstractNum CreateDocumentAbstractNumbering()
        {
            var documentAbstractNumbering = new AbstractNum();

            // Set the abstract numbering instance for the document numbering.
            documentAbstractNumbering.AbstractNumberId = AgendaDocumentStyleInformation.DocumentNumberInstanceID;

            // Define the numbering levels.
            documentAbstractNumbering.AppendChild<Level>(CreateSectionHeaderLevel());
            documentAbstractNumbering.AppendChild<Level>(CreateAgendaItemLevel());
            documentAbstractNumbering.AppendChild<Level>(CreateReferenceLevel());
            documentAbstractNumbering.AppendChild<Level>(CreateActionLevel());

            return documentAbstractNumbering;
        }

        /// <summary>
        /// Creates the numbering instance for the document.
        /// </summary>
        /// <returns>The numbering instance for the document.</returns>
        private NumberingInstance CreateDocumentNumberingInstance()
        {
            var documentNumberInstance = new NumberingInstance();

            documentNumberInstance.NumberID = AgendaDocumentStyleInformation.DocumentNumberInstanceID;
            documentNumberInstance.AbstractNumId = new AbstractNumId
            {
                Val = AgendaDocumentStyleInformation.DocumentNumberInstanceID
            };

            return documentNumberInstance;
        }

        /// <summary>
        /// Creates the abstract number definition for a document comments.
        /// </summary>
        /// <returns>The abstract number definition for a document comments.</returns>
        private AbstractNum CreateDocumentCommentsAbstractNumbering()
        {
            var documentCommentsAbstractNumbering = new AbstractNum();

            // Set the abstract numbering instance for the document comments numbering.
            documentCommentsAbstractNumbering.AbstractNumberId = AgendaDocumentStyleInformation.CommentNumberInstanceID;

            // Define the numbering levels.
            documentCommentsAbstractNumbering.AppendChild<Level>(CreateCommentLevel());

            return documentCommentsAbstractNumbering;
        }

        /// <summary>
        /// Creates the numbering instance for the document comments.
        /// </summary>
        /// <returns>The numbering instance for the document comments.</returns>
        private NumberingInstance CreateDocumentCommentsNumberingInstance()
        {
            var documentCommentsNumberInstance = new NumberingInstance();

            documentCommentsNumberInstance.NumberID = AgendaDocumentStyleInformation.CommentNumberInstanceID;
            documentCommentsNumberInstance.AbstractNumId = new AbstractNumId
            {
                Val = AgendaDocumentStyleInformation.CommentNumberInstanceID
            };

            return documentCommentsNumberInstance;
        }

        /// <summary>
        /// Creates the section header <see cref="Level"/>.
        /// </summary>
        /// <returns>The section header <see cref="Level"/>.</returns>
        private Level CreateSectionHeaderLevel()
        {
            return CreateNumberingLevelHelper(
                AgendaDocumentStyleInformation.SectionHeaderLevelIndex,
                SectionHeadersNumberingFormat,
                SectionHeadersNumberingType);
        }

        /// <summary>
        /// Creates the agenda item <see cref="Level"/>.
        /// </summary>
        /// <returns>The agenda item <see cref="Level"/>.</returns>
        private Level CreateAgendaItemLevel()
        {
            return CreateNumberingLevelHelper(
                AgendaDocumentStyleInformation.AgendaItemLevelIndex,
                AgendaItemsNumberingFormat,
                SectionHeadersNumberingType);
        }

        /// <summary>
        /// Creates the reference <see cref="Level"/>.
        /// </summary>
        /// <returns>The reference <see cref="Level"/>.</returns>
        private Level CreateReferenceLevel()
        {
            return CreateNumberingLevelHelper(
                AgendaDocumentStyleInformation.ReferenceLevelIndex,
                ReferencesNumberingFormat,
                ReferencesNumberingType);
        }

        /// <summary>
        /// Creates the action <see cref="Level"/>.
        /// </summary>
        /// <returns>The action <see cref="Level"/>.</returns>
        private Level CreateActionLevel()
        {
            return CreateNumberingLevelHelper(
                AgendaDocumentStyleInformation.ActionLevelIndex,
                ActionsNumberingFormat,
                ActionsNumberingType);
        }

        /// <summary>
        /// Creates the comment <see cref="Level"/>.
        /// </summary>
        /// <returns>The comment <see cref="Level"/>.</returns>
        private Level CreateCommentLevel()
        {
            return CreateNumberingLevelHelper(
                AgendaDocumentStyleInformation.CommentLevelIndex,
                CommentsNumberingFormat,
                CommentsNumberingType);
        }

        /// <summary>
        /// Creates a base <see cref="Level"/>.
        /// </summary>
        /// <param name="levelIndex">The <see cref="Level"/> index.</param>
        /// <param name="levelNumberingFormat">The <see cref="Level"/> numbering format.</param>
        /// <param name="levelNumberingFormatType">The <see cref="Level"/> numbering format type.d</param>
        /// <returns>The base <see cref="Level"/>.</returns>
        private Level CreateNumberingLevelHelper(int levelIndex, string levelNumberingFormat, NumberFormatValues levelNumberingFormatType)
        {
            var level = new Level();

            // Set the level index.
            level.LevelIndex = levelIndex;

            // Set the level formatting.
            level.LevelText = new LevelText() { Val = levelNumberingFormat };
            level.NumberingFormat = new NumberingFormat() { Val = levelNumberingFormatType };
            level.StartNumberingValue = new StartNumberingValue() { Val = StartingNumber };

            return level;
        }
    }
}
