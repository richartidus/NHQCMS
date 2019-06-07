using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Validators
{
    /// <summary>
    /// Attribute for validating End Of Comment Or Silence Procedure fields .
    /// </summary>
    public class EndOfCommentOrSilenceAttribute : ValidationAttribute,  IClientValidatable
    {
        /// <summary>
        /// The Date that input is validated against
        /// </summary>
        private DateTimeOffset _mustBeOnOrAfter;

        /// <summary>
        /// Gets the validation rules used by the JQuery validator.
        /// </summary>
        /// <param name="metadata">The <see cref="ModelMetadata"/>.</param>
        /// <param name="context">The <see cref="ControllerContext"/>.</param>
        /// <returns>A <see cref="List{ModelClientValidationRule}"/> list of valdation rules.</returns>
        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        {
            _mustBeOnOrAfter = DateTime.Now;

            var required = (((NewImsDocumentViewModel)metadata.Container).ActionType != ImsDocumentActionType.None) ? true : false;
            if (metadata.Model != null)
            {
                if (((DateTimeOffset)metadata.Model).Date != null && metadata.Container.GetType() == typeof(NewAc322ExtensionViewModel))
                {
                    _mustBeOnOrAfter = ((DateTimeOffset)metadata.Model).Date;
                }
            }

            ModelClientValidationRule rule = new ModelClientValidationRule();
            rule.ValidationType = "endofcommentorsilence";
            rule.ErrorMessage = $"End Of Comment Or Silence must be on or after {_mustBeOnOrAfter.ToString("dd/MM/yyyy")}";
            rule.ValidationParameters.Add("required", required);
            rule.ValidationParameters.Add("date", _mustBeOnOrAfter.ToString("dd/MM/yyyy"));
            return new List<ModelClientValidationRule> { rule };
        }

        /// <summary>
        /// Ensures the provided value is valid.
        /// </summary>
        /// <param name="value">Value to validate.</param>
        /// <param name="validationContext">The Validation Context.</param>
        /// <returns>
        /// <see cref="ValidationResult.Success"/> by default as validation is executed on the client
        /// </returns>
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            return ValidationResult.Success;
        }
    }
}