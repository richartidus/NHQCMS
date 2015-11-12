using System;
using Microsoft.SharePoint.Client;

namespace Nato.Cms.SharePoint.ContentTypes.CapabilityTeamTypes
{
    /// <summary>
    /// Represents a file that is a revision of a Change Proposal within SharePoint.
    /// </summary>
    public class ChangeProposalContentType : DocumentRevisionContentType
    {
        /// <summary>
        /// The ID of the content type within SharePoint.
        /// </summary>
        public const string CONTENT_TYPE_ID =
            "0x010100A4227B11226946D3AE103A1282F39DF300471F83D7744A4CEAAB493A23C4F6C944";

        /// <summary>
        /// The Configuration / Sponsored Item Version the proposal is for.
        /// </summary>
        public string ConfigurationItemVersion
        {
            get { return (string)ListItemAllFields["ConfigurationItemVersion"]; }
            set { ListItemAllFields["ConfigurationItemVersion"] = value; }
        }

        /// <summary>
        /// Whether or not the proposal requires Co-ordinated Implementation.
        /// </summary>
        public bool CoordinatedImplementation
        {
            get { return (bool)ListItemAllFields["CoordinatedImplementation"]; }
            set { ListItemAllFields["CoordinatedImplementation"] = value; }
        }

        /// <summary>
        /// The NATO Effective Date of the proposal.
        /// </summary>
        public DateTime NatoEffectiveDate
        {
            get { return DateTime.Parse((string)ListItemAllFields["NatoEffectiveDate"]); }
            set { ListItemAllFields["NatoEffectiveDate"] = value.ToString("u"); }
        }

        /// <summary>
        /// The national code for the change proposal.
        /// </summary>
        public string NationalCode
        {
            get { return (string)ListItemAllFields["NationalCode"]; }
            set { ListItemAllFields["NationalCode"] = value; }
        }

        /// <summary>
        /// Content type for a file that is a revision of a Change Proposal within SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The File within SharePoint that uses the content type.</param>
        public ChangeProposalContentType(File sharePointFile) : base(sharePointFile, CONTENT_TYPE_ID) { }
    }
}
