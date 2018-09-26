using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Mcm
{
    /// <summary>
    /// View model for updating the metadata of an <see cref="McmDocument"/>
    /// </summary>
    public class UpdateMcmDetailsViewModel : BaseUpdateImsDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMcmDetailsViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public UpdateMcmDetailsViewModel(McmDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document), "Cannot be null.");
            }

            DocumentId = document.Id;
            Title = document.Title;
            FrenchTranslationRequired = document.FrenchTranslationRequired;
            EndOfCommentOrSilence = document.EndOfCommentOrSilence;
            Remarks = document.Remarks;

            SelectListOptions = new[]
            {
                new SelectListItem { Text = "Not Required", Value = false.ToString() },
                new SelectListItem { Text = "Required", Value = true.ToString() }
            };

            ActionOfficers.SelectedItems = document.ActionOfficers.Select(officer => officer.Id).ToList();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMcmDetailsViewModel"/> class.
        /// </summary>
        /// <param name="viewModel">The view model to get the property values from.</param>
        public UpdateMcmDetailsViewModel(UpdateMcmDetailsViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel), "Cannot be null.");
            }

            DocumentId = viewModel.DocumentId;
            Title = viewModel.Title;
            FrenchTranslationRequired = viewModel.FrenchTranslationRequired;
            ActionOfficers.SelectedValuesString = viewModel.ActionOfficers.SelectedValuesString;
            Remarks = viewModel.Remarks;

            SelectListOptions = new[]
            {
                new SelectListItem { Text = "Not Required", Value = false.ToString() },
                new SelectListItem { Text = "Required", Value = true.ToString() }
            };
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMcmDetailsViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.
        /// </remarks>
        public UpdateMcmDetailsViewModel()
        {
        }
    }
}