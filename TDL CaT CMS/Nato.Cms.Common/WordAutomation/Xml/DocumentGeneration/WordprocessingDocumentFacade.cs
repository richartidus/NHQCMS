using System;
using System.IO;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration
{
    /// <summary>
    /// Facade class that helps make interacting with the OpenFormat SDKs WordProcessing Document easier.
    /// </summary>
    public class WordprocessingDocumentFacade : IDisposable
    {
        private const string m_wordProcessingExtension = @"docx";

        /// <summary>
        /// Bool indicating if this object has been disposed of
        /// </summary>
        private bool m_disposed = false;

        /// <summary>
        /// Until the user of the user of this class is ready to write the document to a location all work will be carried out in a memory stream
        /// </summary>
        private MemoryStream m_documentMemoryStream = default(MemoryStream);

        /// <summary>
        /// Reference to the word document that this facade will be operating on
        /// </summary>
        private WordprocessingDocument m_wordMldocument = default(WordprocessingDocument);

        /// <summary>
        /// Default Constructor.
        /// </summary>
        public WordprocessingDocumentFacade()
        {
            // Create a memory stream and prepare document
            m_documentMemoryStream = new MemoryStream();
            PrepareWordDocument();
        }

        /// <summary>Prepates the word document for use</summary>
        private void PrepareWordDocument()
        {
            m_wordMldocument = WordprocessingDocument.Create(
                m_documentMemoryStream, 
                WordprocessingDocumentType.Document);

            // Add a main document part to the word document and get reference to the object created 
            MainDocumentPart mainDocumentPart = m_wordMldocument.AddMainDocumentPart();
            mainDocumentPart.Document = new Document();
            mainDocumentPart.Document.AppendChild<SectionProperties>(new SectionProperties());
            Body documentBody = m_wordMldocument.MainDocumentPart.Document.AppendChild(new Body());

            // style part set up
            var styleDefinitions = m_wordMldocument.MainDocumentPart.AddNewPart<StyleDefinitionsPart>(
                "StyleDefinitions");
            styleDefinitions.Styles = new Styles();

            // set up numbering for 
            var numberingDefinitions =
                m_wordMldocument.MainDocumentPart.AddNewPart<NumberingDefinitionsPart>("NumberingDefinitions");
            numberingDefinitions.Numbering = new Numbering();
        }

        /// <summary>
        /// Appends a paragraph to the document
        /// </summary>
        /// <param name="paragraph"></param>
        public void AppendParagraph(Paragraph paragraph)
        {
            m_wordMldocument.MainDocumentPart.Document.Body.AppendChild<Paragraph>(paragraph);
        }

        /// <summary>
        /// Appends the documents defaults to the word document
        /// </summary>
        /// <param name="documentDefaults"></param>
        public void AppendDocumentDefaultStyle(DocDefaults documentDefaults)
        {
            m_wordMldocument.MainDocumentPart.StyleDefinitionsPart.Styles.DocDefaults = documentDefaults;
        }

        /// <summary>Appends the new style to the document</summary>
        /// <param name="style"></param>
        public void AppendStyle(Style style)
        {
            m_wordMldocument.MainDocumentPart.StyleDefinitionsPart.Styles.AppendChild<Style>(style);
        }

        /// <summary>Appends an abstract numbering instance to the word document</summary>
        /// <param name="abstractNum"></param>
        public void AppendAbstractNumbering(AbstractNum abstractNum)
        {
            m_wordMldocument.MainDocumentPart.NumberingDefinitionsPart.Numbering.AppendChild<AbstractNum>(abstractNum);
        }

        /// <summary>Appends a numbering instance to the document numbering definitions</summary>
        /// <param name="instance">Numbering instance to append</param>
        public void AppendNumberListIntance(NumberingInstance instance)
        {
            m_wordMldocument.MainDocumentPart.NumberingDefinitionsPart.Numbering.AppendChild<NumberingInstance>(
                instance);
        }

        /// <summary>Appends a footer to the document</summary>
        /// <remarks>Currently restricted to replacing all footers and adding to bottom of page</remarks>
        /// <param name="footer">The footer to add</param>
        /// <param name="footerID">Id of the new footer</param>
        public void AppendFooter(Footer footer)
        {
            MainDocumentPart mainDocumentPart = m_wordMldocument.MainDocumentPart;
            mainDocumentPart.DeleteParts(mainDocumentPart.FooterParts);

            // Create a new header part and get its relationship id.
            FooterPart newFooterPart = mainDocumentPart.AddNewPart<FooterPart>();
            string relationshipId = mainDocumentPart.GetIdOfPart(newFooterPart);
            newFooterPart.Footer = footer;

            // Loop through all section properties in the document
            // which is where header references are defined.
            foreach (SectionProperties sectProperties in
                mainDocumentPart.Document.Descendants<SectionProperties>())
            {
                // Delete any existing references to headers.
                foreach (FooterReference footerReference in
                    sectProperties.Descendants<FooterReference>())
                {
                    sectProperties.RemoveChild(footerReference);
                }

                // Create a new header reference that points to the new
                // header part and add it to the section properties.
                FooterReference newFooterReference =
                    new FooterReference() { Id = relationshipId, Type = HeaderFooterValues.Default };
                sectProperties.Append(newFooterReference);
            }
        }

        /// <summary>
        /// Append a table to the document
        /// </summary>
        /// <param name="table">Table to append</param>
        public void AppendTable(Table table)
        {
            m_wordMldocument.MainDocumentPart.Document.Body.AppendChild<Table>(table);
        }

        /// <summary>Appendsa footer to the document</summary>
        /// <remarks>Removes all existing </remarks>
        /// <param name="header">Header to append</param>
        /// <param name="headerID">Id to give the header in the document</param>
        public void AppendHeader(Header header)
        {
            MainDocumentPart mainDocumentPart = m_wordMldocument.MainDocumentPart;
            mainDocumentPart.DeleteParts(mainDocumentPart.HeaderParts);

            // Create a new header part and get its relationship id.
            HeaderPart newHeaderPart = mainDocumentPart.AddNewPart<HeaderPart>();
            string relationshipId = mainDocumentPart.GetIdOfPart(newHeaderPart);

            newHeaderPart.Header = header;

            // Loop through all section properties in the document
            // which is where header references are defined.
            foreach (SectionProperties sectProperties in
                mainDocumentPart.Document.Descendants<SectionProperties>())
            {
                // Delete any existing references to headers.
                foreach (HeaderReference headerReference in
                    sectProperties.Descendants<HeaderReference>())
                {
                    sectProperties.RemoveChild(headerReference);
                }

                // Create a new header reference that points to the new
                // header part and add it to the section properties.
                HeaderReference newHeaderReference =
                    new HeaderReference() { Id = relationshipId, Type = HeaderFooterValues.Default };
                sectProperties.Append(newHeaderReference);
            }
        }

        /// <summary>
        /// Adds a hyperlink relationship to the main document part
        /// </summary>
        /// <param name="targetLocation">Target of hyperlink</param>
        /// <param name="isExternal">Is the target external to the word document</param>
        /// <param name="hyperLinkID">Hyper Link ID</param>
        /// <returns>The hyperlink relationship made</returns>
        public HyperlinkRelationship AddHyperLinkRelationshipToDocument(
            Uri targetLocation, 
            bool isExternal, 
            string hyperLinkID)
        {
            return m_wordMldocument.MainDocumentPart.AddHyperlinkRelationship(targetLocation, isExternal, hyperLinkID);
        }

        /// <summary> Writes the document to disk to the supplied location</summary>
        /// <remarks>Overwrites documents of the same name that already exist</remarks>
        /// <param name="writeLocation">File Location excluding document name</param>
        /// <param name="documentName">Name of the document, exluding the extension</param>
        public void WriteDocument(string writeLocation, string documentName)
        {
            string saveLocation = createDocumentSavePath(writeLocation, documentName);
            using (FileStream fileStream = new FileStream(saveLocation, FileMode.Create))
            {
                WriteDocument(fileStream);
            }
        }

        /// <summary>Combines the target directory and file name to produce the full destination path</summary>
        /// <param name="targetDirectory">Target directory</param>
        /// <param name="documentName">Filename excluding the extenstion</param>
        /// <returns>Full destination path</returns>
        private string createDocumentSavePath(string targetDirectory, string documentName)
        {
            // check that the target directory ends with and if it doesn't adds it
            char targetDirectoryEndCharacter = targetDirectory[targetDirectory.Length - 1];

            if ((targetDirectoryEndCharacter != '/') || (targetDirectoryEndCharacter != '\\'))
            {
                targetDirectory = targetDirectory + @"/";
            }

            string fullSaveLocation = string.Format(
                @"{0}{1}.{2}", 
                targetDirectory, 
                documentName, 
                m_wordProcessingExtension);
            return fullSaveLocation;
        }

        /// <summary>
        /// Sets the whole document to landscape
        /// </summary>
        public void SetDocumentPageProperties(
            uint width = 16838, 
            uint height = 11906, 
            PageOrientationValues orientation = PageOrientationValues.Portrait)
        {
            MainDocumentPart mainDocumentPart = m_wordMldocument.MainDocumentPart;
            var sectProperties = new SectionProperties();
            if (orientation == PageOrientationValues.Landscape)
            {
                sectProperties.Append(
                    new PageSize() { Width = width, Height = height, Orient = PageOrientationValues.Landscape });
            }
            else
            {
                sectProperties.Append(
                    new PageSize() { Width = height, Height = width, Orient = PageOrientationValues.Portrait });
            }

            mainDocumentPart.Document.Body.Append(sectProperties);
        }

        /// <summary>
        /// Sets the left and right page margins
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        public void SetDocumentPageMargins(uint left, uint right)
        {
            MainDocumentPart mDocPart = m_wordMldocument.MainDocumentPart;
            PageMargin margins = new PageMargin();
            margins.Left = left;
            margins.Right = right;
            mDocPart.Document.Body.ChildElements.First<SectionProperties>().Append(margins);
        }

        /// <summary>Writes the word document to a stream</summary>
        /// <param name="stream"></param>
        public void WriteDocument(Stream stream)
        {
            PrepareWordprocessingDocumentForWrite();
            m_documentMemoryStream.Position = 0;
            m_documentMemoryStream.WriteTo(stream);
        }

        public Stream GetStream()
        {
            PrepareWordprocessingDocumentForWrite();
            m_documentMemoryStream.Position = 0;
            return m_documentMemoryStream;
        }

        /// <summary>Prepares the wordprocessing Document for writing</summary>
        private void PrepareWordprocessingDocumentForWrite()
        {
            // save the components of the word document
            m_wordMldocument.MainDocumentPart.Document.Save();
            m_wordMldocument.Close();
        }

        #region IDisposalMembers

        /// <summary>Disposes of this object</summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>Method call that carries out the object disposal</summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (!m_disposed)
            {
                if (m_wordMldocument != default(WordprocessingDocument))
                {
                    m_wordMldocument.Dispose();
                }

                if (m_documentMemoryStream != default(MemoryStream))
                {
                    m_documentMemoryStream.Dispose();
                }

                m_wordMldocument = null;
                m_documentMemoryStream = null;
                m_disposed = true;
            }
        }

        #endregion
    }
}
