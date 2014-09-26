using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{   
    /// <summary>
    /// Document Types supported by CMS
    /// </summary>
    public enum DocumentType:byte
    {
      
        Agenda =0,
        Document = 1,
        DecisionSheet =2,
        Note=3,
        Record = 4,
        WorkingPaper = 5,
        ChangeProposal =6,
        Information = 8,
        Paper = 9,
        Presentation =10,

    }
}
