using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Editors.ClassificationEditor
{
    /// <summary>
    /// Builder for building a <see cref="ClassificationEditorModel"/>.
    /// </summary>
    public class ClassificationEditorModelBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// The list of <see cref="Classification"/>s.
        /// </summary>
        private SelectList _classifications;

        /// <summary>
        /// For when the <see cref="SelectList"/> is used to update a <see cref="Classification"/>.
        /// </summary>
        private int? _selectedClassification;

        /// <summary>
        /// Initializes a new instance of the <see cref="ClassificationEditorModelBuilder"/> class.
        /// </summary>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        public ClassificationEditorModelBuilder(IClassificationService classificationService)
        {
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService));
        }

        /// <summary>
        /// Method for setting the selected <see cref="Classification"/>.
        /// </summary>
        /// <param name="id">The Id of the selected <see cref="Classification"/> to set.</param>
        /// <returns>This builder.</returns>
        public ClassificationEditorModelBuilder SetSelectedClassification(int id)
        {
            _selectedClassification = id;
            return this;
        }

        /// <summary>
        /// Method for building the <see cref="SelectList"/>.
        /// </summary>
        /// <returns>A <see cref="Classification"/> <see cref="SelectList"/>.</returns>
        public ClassificationEditorModel Build()
        {
            GetClassifications();
            var returnModel = new ClassificationEditorModel();

            returnModel.Classifications = _classifications;

            return returnModel;
        }

        /// <summary>
        /// Method for getting all of the <see cref="Classification"/>s.
        /// </summary>
        /// <returns>This builder.</returns>
        private ClassificationEditorModelBuilder GetClassifications()
        {
            var classifications = _classificationService.GetAll()
                .ToList()
                .OrderBy(x => x.Position);
            if (_selectedClassification == null)
            {
                _classifications = new SelectList(classifications, nameof(Classification.Id), nameof(Classification.Name));
            }
            else
            {
                _classifications = new SelectList(classifications, nameof(Classification.Id), nameof(Classification.Name), _selectedClassification);
            }

            return this;
        }
    }
}