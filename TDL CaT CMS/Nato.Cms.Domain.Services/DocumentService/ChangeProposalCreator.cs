using System.IO;
using System.Linq;
using System.Xml.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.Domain.Services.DocumentService
{
    public class ChangeProposalCreator : BaseDocumentCreator
    {
        private readonly ChangeProposalModel m_changeProposalModel;

        public ChangeProposalCreator(ClientContext sharePointContext, ChangeProposalModel model)
            : base(sharePointContext, SharePointContentTypes.CHANGE_PROPOSAL, model)
        {
            m_changeProposalModel = model;
        }

        /// <summary>
        /// Gets a stream containing a generated document as a Word document file.
        /// </summary>
        /// <returns>Stream containing generated Word document file.</returns>
        public override Stream GenerateDocumentStream()
        {
            var templateStream = GetTemplate();

            using (var document = WordprocessingDocument.Open(templateStream, true))
            {
                var propertiesPart = GetCustomXmlPartByNamespace(document.MainDocumentPart.CustomXmlParts,
                    WORD_SERVER_PROPERTIES_XML_NAMESPACE);
                var propertiesXDocument = XDocument.Load(propertiesPart.GetStream());

                propertiesXDocument.SetElementValue("Classification", m_model.Classification.Name);
                propertiesXDocument.SetElementValue("Releasability", m_model.Releasability.Name);
                propertiesXDocument.SetElementValue("DocumentDate", string.Format("{0:s}Z", m_model.DocumentDate));
                propertiesXDocument.SetElementValue("DocumentNumber", m_model.DocumentNumber);
                propertiesXDocument.SetElementValue("Meeting", m_model.Meeting.Number.ToString());
                propertiesXDocument.SetElementValue("Revision", m_model.Revision.ToString());
                propertiesXDocument.SetElementValue("Originator", m_model.Originator.Abbreviation);

                propertiesXDocument.SetElementValue("CiSiVersion", m_changeProposalModel.ConfigurationItemVersion);
                propertiesXDocument.SetElementValue("DocumentGroup", m_changeProposalModel.GroupAbbreviation);
                propertiesXDocument.SetElementValue("CoordinatedImplementation", m_changeProposalModel.CoordinatedImplementation.ToString().ToLower());
                
                propertiesXDocument.Save(propertiesPart.GetStream(FileMode.OpenOrCreate, FileAccess.ReadWrite));

                document.PackageProperties.Title = m_model.Title;

                document.ChangeDocumentType(WordprocessingDocumentType.Document);
                document.MainDocumentPart.Document.Save();
                document.Close();
            }

            templateStream.Position = 0;
            return templateStream;
        }
    }
}
