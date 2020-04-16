using Nato.Cms.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imswm
{
    /// <summary>
    /// View model for updating the metadata of Imswm documents.
    /// </summary>
    public class UpdateImswmDetailsViewModel : BaseUpdateImsDocumentViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateImswmDetailsViewModel"/> class.
        /// </summary>
        /// <param name="document">The document to build the view model with.</param>
        public UpdateImswmDetailsViewModel(ImswmDocument document)
            : base(document)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateImswmDetailsViewModel"/> class.
        /// </summary>
        /// <remarks>
        /// Required by EF for model binding.
        /// </remarks>
        public UpdateImswmDetailsViewModel()
        {
        }
    }
}