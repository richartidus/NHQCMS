using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor
{
    /// <summary>
    /// Builder for <see cref="ReleasabilityEditorModel"/>.
    /// </summary>
    public class ReleasabilityEditorModelBuilder
    {
        /// <summary>
        /// Service to interact with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly ReleasabilityService _releasabilityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityEditorModelBuilder"/> class.
        /// </summary>
        /// <param name="releasabilityService">Service to interact with <see cref="Releasability"/> entities.</param>
        public ReleasabilityEditorModelBuilder(ReleasabilityService releasabilityService)
        {
            _releasabilityService = releasabilityService ?? throw new ArgumentNullException(nameof(releasabilityService));
        }

        /// <summary>
        /// Builds a <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        /// <returns>Built <see cref="ReleasabilityEditorModel"/>.</returns>
        public ReleasabilityEditorModel Build()
        {
            return new ReleasabilityEditorModel
            {
                Releasabilities = new SelectList(
                    _releasabilityService.GetAll().OrderBy(releasability => releasability.Name),
                    nameof(Releasability.Id),
                    nameof(Releasability.Name))
            };
        }
    }
}
