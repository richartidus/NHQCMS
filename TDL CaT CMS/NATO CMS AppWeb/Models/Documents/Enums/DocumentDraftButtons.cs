using System;

namespace Nato.Cms.App.Web.Models.Documents.Enums
{
    /// <summary>
    /// Enum of possible buttons to show to manage draft documents.
    /// </summary>
    [Flags]
    public enum DocumentDraftButtons
    {
        None = 0, 

        CheckIn = 1, 

        View = 2, 

        CheckOut = 4, 

        Publish = 8, 

        RequestPublish = 16, 

        StartCollaboration = 32, 

        Reject = 64, 

        DiscardCheckOut = 128, 

        Edit = 256
    }
}
