namespace Nato.Cms.App.Web.Models.NewDocument
{
    /// <summary>
    /// View model to be used when generating a new AC322 document
    /// </summary>
    public class NewAc322ExtensionViewModel : NewAc322DocumentBaseViewModel
    {
        public NewAc322ExtensionViewModel()
        {
        }

        /// <summary>
        /// The Id of the Ac322 Document that the extension originates from
        /// </summary>
        public int Ac322DocumentId { get; set; }
    }
}
