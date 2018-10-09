using System;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Ac322
{
    /// <summary>
    /// View model for updating the metadata of AC322 documents.
    /// </summary>
    public class UpdateAc322DetailsViewModel : BaseUpdateImsDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322DetailsViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public UpdateAc322DetailsViewModel(Ac322Document document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document), "Cannot be null.");
            }

            DocumentId = document.Id;
            Title = document.Title;
            ActionSheetRequired = document.ActionSheetRequired;
            FrenchTranslationRequired = document.FrenchTranslationRequired;
            ActionType = document.ActionType;
            EndOfCommentOrSilence = document.EndOfCommentOrSilence;
            Remarks = document.Remarks;
            PaperType = document.PaperType;
            BuildSelectListOptions();

            if (document.EndOfCommentOrSilence != null)
            {
                Time = document.EndOfCommentOrSilence.Value.TimeOfDay.ToString().Substring(0, 5);
            }

            Addressee = document.Addressee;
            ActionOfficers.SelectedItems = document.ActionOfficers.Select(officer => officer.Id).ToList();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322DetailsViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.
        /// </remarks>
        public UpdateAc322DetailsViewModel()
        {
        }
    }
}