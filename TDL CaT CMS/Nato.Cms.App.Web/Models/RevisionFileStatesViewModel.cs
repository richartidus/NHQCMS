using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class RevisionFileStatesViewModel
    {
        public IEnumerable<string> RemainingPublishedFiles { get; set; }

        public IEnumerable<string> RemainingDraftFiles { get; set; }

        public IEnumerable<RevisionFileState> FileStates { get; set; }
    }
}