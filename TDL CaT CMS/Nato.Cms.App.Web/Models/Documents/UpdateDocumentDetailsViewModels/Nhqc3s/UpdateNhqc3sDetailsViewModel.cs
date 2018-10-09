using System;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Nhqc3s
{
    /// <summary>
    /// View model for updating the metadata of an NHQC3S document.
    /// </summary>
    public class UpdateNhqc3sDetailsViewModel : BaseUpdateImsDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateNhqc3sDetailsViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public UpdateNhqc3sDetailsViewModel(ImsDocument document)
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
        /// Initializes a new instance of the <see cref="UpdateNhqc3sDetailsViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.
        /// </remarks>
        public UpdateNhqc3sDetailsViewModel()
        {
        }
    }
}