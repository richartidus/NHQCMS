using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Validation;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Ac322
{
    /// <summary>
    /// View model for updating the metadata of AC322 documents.
    /// </summary>
    public class UpdateAc322MetadataViewModel : BaseUpdateDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322MetadataViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public UpdateAc322MetadataViewModel(Ac322Document document)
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

            SelectListOptions = new[]
            {
                new SelectListItem { Text = "Not Required", Value = false.ToString() },
                new SelectListItem { Text = "Required", Value = true.ToString() }
            };

            if (document.EndOfCommentOrSilence != null)
            {
                Time = document.EndOfCommentOrSilence.Value.TimeOfDay.ToString().Substring(0, 5);
            }

            Addressee = document.Addressee;
            ActionOfficers.SelectedUsers = document.ActionOfficers.ToList();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322MetadataViewModel"/> class.
        /// </summary>
        /// <param name="viewModel">The view model to get the property values from.</param>
        public UpdateAc322MetadataViewModel(UpdateAc322MetadataViewModel viewModel)
        {
            if (viewModel == null)
            {
                throw new ArgumentNullException(nameof(viewModel), "Cannot be null.");
            }

            DocumentId = viewModel.DocumentId;
            Title = viewModel.Title;
            ActionSheetRequired = viewModel.ActionSheetRequired;
            FrenchTranslationRequired = viewModel.FrenchTranslationRequired;
            ActionType = viewModel.ActionType;
            EndOfCommentOrSilence = viewModel.EndOfCommentOrSilence;
            Time = viewModel.Time;
            Addressee = viewModel.Addressee;
            ActionOfficers.SelectedValuesString = viewModel.ActionOfficers.SelectedValuesString;
            Remarks = viewModel.Remarks;

            SelectListOptions = new[]
            {
                new SelectListItem { Text = "Not Required", Value = false.ToString() },
                new SelectListItem { Text = "Required", Value = true.ToString() }
            };
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAc322MetadataViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.
        /// </remarks>
        public UpdateAc322MetadataViewModel()
        {
        }

        /// <summary>
        /// Gets or sets a value indicating whether the ActionSheet is required for the document.
        /// </summary>
        [Required]
        [DisplayName("Action Sheet")]
        public bool ActionSheetRequired { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the French for the document.
        /// </summary>
        [Required]
        [DisplayName("French")]
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Gets or sets the Action type of the document.
        /// </summary>
        [Required]
        [DisplayName("Action")]
        public ImsDocumentActionType ActionType { get; set; }

        /// <summary>
        /// Gets or sets the Date when comment or silence is due
        /// </summary>
        [RequiredIf("ActionType", ImsDocumentActionType.None, IsInverted = true, ErrorMessage = "You must specify an end date for the Comment Period / Silence Procedure.")]
        [DisplayName("End of Comment/Silence")]
        [DataType(DataType.Date)]
        public DateTime? EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Gets or sets the Time when the comment or silence is due
        /// </summary>
        [RequiredIf("ActionType", ImsDocumentActionType.None, IsInverted = true, ErrorMessage = "You must specify an end time for the Comment Period / Silence Procedure.")]
        [DisplayName("Time (hh:mm)")]
        [RegularExpression("^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Time not in the format hh:mm")]
        public string Time { get; set; }

        /// <summary>
        /// Gets or sets the selectable action officers.
        /// </summary>
        [DisplayName("Action Officers")]
        public MultipleChoiceSelectListModelWithSelectedValues ActionOfficers { get; set; } = new MultipleChoiceSelectListModelWithSelectedValues();

        /// <summary>
        /// Gets or sets the Addressee of the document
        /// </summary>
        [DisplayName("SSDL or Addressee")]
        public string Addressee { get; set; }

        /// <summary>
        /// Gets or sets the remarks of the document.
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets the options for the Action Sheet Required and French Translation Required properties.
        /// </summary>
        public IEnumerable<SelectListItem> SelectListOptions { get; set; }
    }
}