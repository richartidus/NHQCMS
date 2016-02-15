using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using System.Xml.Xsl;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration
{
    /// <summary>
    /// Class responsible for producing a Word document through applying an Xlst to an xml file and injecting it into a blank word document
    /// </summary>
    public class WordTransformer : ITransformer
    {
        /// <summary>Produces a Word 2007/10 (.docx) document from an XML input, and saves it to the supplied destination</summary>
        /// <param name="source_path">The full path of the source XML input.</param>
        /// <param name="destination_path">The full output path of the Word document.</param>
        /// <param name="template_path">The full path of the Word document template.</param>
        /// <param name="xslt_path">The full path of the XSLT to transform with.</param>
        public void Transform(string source_path, string destination_path, string template_path, string xslt_path)
        {
            // create a file stream and write to it
            using (FileStream fileStream = new FileStream(destination_path, FileMode.Create))
            {
                writeTransformationToStream(fileStream, source_path, xslt_path, template_path);
            }
        }

        /// <summary>
        /// Will write the results of the transformation as a word doucment on to the stream
        /// </summary>
        /// <remarks>This stream will never close it's up to the caller to do so</remarks>
        /// <param name="stream">The stream to write to</param>
        /// <param name="source_path">Path of the source document</param>
        /// <param name="xslt_path">Path of the xlst that will carry out the transformation</param>
        /// <param name="template_path">Path of the template to use</param>
        public void writeTransformationToStream(
            Stream stream, 
            string source_path, 
            string xslt_path, 
            string template_path)
        {
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(source_path);
            writeTransformationToStream(stream, xmlDocument, xslt_path, template_path);
        }

        public void writeTransformationToStream(
            Stream stream, 
            XDocument document, 
            string xslt_path, 
            string template_path)
        {
            // convert from Xdoc to xmldocument and pass to another overloaded version
            writeTransformationToStream(stream, document.ToXmlDocument(), xslt_path, template_path);
        }

        public void writeTransformationToStream(
            Stream stream, 
            XmlDocument document, 
            string xslt_path, 
            string template_path)
        {
            // load the style sheet and continue
            XPathDocument xmlPathDoc = new XPathDocument(xslt_path);
            XPathNavigator styleSheet = xmlPathDoc.CreateNavigator();

            writeTransformationToStream(stream, document, styleSheet, template_path);
        }

        /// <summary>
        /// The implementation that all overloaded method of this name will arrive at, writes the results of the transformation to the supplied stream
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="document"></param>
        /// <param name="styleSheet"></param>
        /// <param name="template_path"></param>
        public void writeTransformationToStream(
            Stream stream, 
            XmlDocument document, 
            IXPathNavigable styleSheet, 
            string template_path)
        {
            Body wordDocumentBody = GenerateWordProcessingDocumentBody(document, styleSheet);
            byte[] sourceBytes = File.ReadAllBytes(template_path);

            // use memory stream to work transformation in memomry
            using (MemoryStream workingMemoryStream = new MemoryStream())
            {
                workingMemoryStream.Write(sourceBytes, 0, sourceBytes.Length);

                // Load the blank template from the supplied path 
                using (WordprocessingDocument template = WordprocessingDocument.Open(workingMemoryStream, true))
                {
                    // set template body to be the same
                    template.MainDocumentPart.Document.Body = wordDocumentBody;
                    template.MainDocumentPart.Document.Save();

                    // write to stream
                    if (stream != null)
                    {
                        workingMemoryStream.WriteTo(stream);
                    }
                }
            }
        }

        /// <summary>
        /// Generares a wordprocessing document body using the supplied parameters
        /// </summary>
        /// <param name="xmlDocumentsource">Source of the document to be </param>
        /// <param name="template_path">Path where the word doucment to use as a templated can be found</param>
        /// <param name="xslt_path">Path where the xslt is stored that will transform the XML into a Word document xml</param>
        /// <returns>WordprocessingDocument with new content </returns>
        public Body GenerateWordProcessingDocumentBody(string xmlDocumentsource, string xslt_path)
        {
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(xmlDocumentsource);
            return GenerateWordProcessingDocumentBody(xmlDocument, xslt_path);
        }

        /// <summary>
        /// Produces a WordprocessingDocument object from an XML input as a word processing document.
        /// </summary>
        /// <param name="source">The XDocument to be transformed</param>
        /// <param name="template_path">Path where the word doucment to use as a templated can be found</param>
        /// <param name="xslt_path">Path where the xslt is stored that will transform the XML into a Word document xml</param>
        /// <returns>Byte stream containing the results of the transformation</returns>
        public Body GenerateWordProcessingDocumentBody(XDocument source, string xslt_path)
        {
            return GenerateWordProcessingDocumentBody(source.ToXmlDocument(), xslt_path);
        }

        /// <summary>
        /// Produces a WordprocessingDocument object from an XML input as a word processing document.
        /// </summary>
        /// <param name="source">The XmlDocument to be transformed</param>
        /// <param name="wordTemplateDocument">Template Document to inject transformation to</param>
        /// <param name="xslt_path">Path where the xslt is stored that will transform the XML into a Word document xml</param>
        /// <returns>WordprocessingDocument with new content </returns>
        public Body GenerateWordProcessingDocumentBody(XmlDocument source, string xslt_path)
        {
            // Get the stylesheet
            XPathDocument xmlPathDoc = new XPathDocument(xslt_path);
            XPathNavigator styleSheet = xmlPathDoc.CreateNavigator();
            return GenerateWordProcessingDocumentBody(source, styleSheet);
        }

        /// <summary>
        /// Produces a WordprocessingDocument body using an XML doucment and style sheet.
        /// </summary>
        /// <param name="xmlDocumentSource">The XML Document that will be transformed</param>
        /// <param name="styleSheet">The style sheet that will produce Word XML </param>
        /// <returns>Word processing document body object that produced from the process</returns>
        public Body GenerateWordProcessingDocumentBody(XmlDocument xmlDocumentSource, IXPathNavigable styleSheet)
        {
            // word document object to be returned
            Body returnWordDocumentBody = default(Body);

            // The writer that will do the writing of the files
            StringWriter newXML = new StringWriter();
            XmlWriter writer = XmlWriter.Create(newXML);

            // Transformation of the document
            XslCompiledTransform transform = new XslCompiledTransform();
            transform.Load(styleSheet, new XsltSettings(true, true), null);

            // Use the writer to transform the documents
            if (writer != null)
            {
                transform.Transform(xmlDocumentSource, writer);
            }

            // Get new XML
            XmlDocument doc = new XmlDocument();
            doc.LoadXml(newXML.ToString());

            // Update document with new Body
            if (doc.DocumentElement != null)
            {
                returnWordDocumentBody = new Body(doc.DocumentElement.InnerXml);
            }

            return returnWordDocumentBody;
        }
    }
}
