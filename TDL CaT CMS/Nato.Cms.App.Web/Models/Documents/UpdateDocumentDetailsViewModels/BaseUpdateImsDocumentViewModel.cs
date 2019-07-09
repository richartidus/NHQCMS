using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Validation;
using Nato.Cms.App.Web.Models.Editors;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels
{
    /// <summary>
    /// View model for updating <see cref="ImsDocument"/> metadata.
    /// </summary>
    public abstract class BaseUpdateImsDocumentViewModel : BaseUpdateDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseUpdateImsDocumentViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public BaseUpdateImsDocumentViewModel(ImsDocument document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document), "Cannot be null.");
            }

            DocumentId = document.Id;
            Title = document.Title;
            if (PaperType != PaperType.MCM)
            {
                ActionSheetRequired = document.ActionSheetRequired;
                ActionType = document.ActionType;
                EndOfCommentOrSilence = document.EndOfCommentOrSilence;
            }

            FrenchTranslationRequired = document.FrenchTranslationRequired;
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
        /// Initializes a new instance of the <see cref="BaseUpdateImsDocumentViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.</remarks>
        protected BaseUpdateImsDocumentViewModel()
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
        public DateTimeOffset? EndOfCommentOrSilence { get; set; }

        /// <summary>
        /// Gets or sets the Time when the comment or silence is due
        /// </summary>
        [RequiredIf("ActionType", ImsDocumentActionType.None, IsInverted = true, ErrorMessage = "You must specify an end time for the Comment Period / Silence Procedure.")]
        [DisplayName("Time (HH:mm)")]
        [RegularExpression("^([0-9]|0[0-9]|1[0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Time not in the format HH:mm")]
        public string Time { get; set; }

        /// <summary>
        /// Gets or sets the selectable action officers.
        /// </summary>
        [DisplayName("Action Officers")]
        public MultipleChoiceSelectListModel ActionOfficers { get; set; } = new MultipleChoiceSelectListModel();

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

        /// <summary>
        /// Gets or sets the paper type of the document.
        /// </summary>
        public PaperType PaperType { get; set; }

        /// <summary>
        /// Builds the select list options.
        /// </summary>
        public void BuildSelectListOptions()
        {
            SelectListOptions = new[]
            {
                new SelectListItem { Text = "Not Required", Value = false.ToString() },
                new SelectListItem { Text = "Required", Value = true.ToString() }
            };
        }
    }
}