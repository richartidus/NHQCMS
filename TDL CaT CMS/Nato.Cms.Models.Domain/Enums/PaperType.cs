using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Documents.Enums
{
    /// <summary>
    /// Types of <see cref="Paper"/> documents.
    /// These relate to the Id's of the <see cref="DocumentType"/>
    /// </summary>
    public enum PaperType
    {
        Undefined = 0,
        WorkingPaper = 1,
        InformationPaper = 2,
        Document = 3,
        Note = 4,
        Presentation = 5,
        ChangeProposal = 6,
        CommentSheet = 7,
        AC322 = 8,
        IMSTAM = 9,
        NHQC3S = 10,
        IMSWM = 11,
        IMSM = 12,
        MCM = 13
    }
}