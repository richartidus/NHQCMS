using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Validators
{
    /// <summary>
    /// Attribute for validating End Of Comment Or Silence Procedure fields .
    /// </summary>
    public class EndOfCommentOrSilenceAttribute : ValidationAttribute, IClientValidatable
    {
        /// <summary>
        /// Gets the validation rules used by the JQuery validator.
        /// </summary>
        /// <param name="metadata">The <see cref="ModelMetadata"/>.</param>
        /// <param name="context">The <see cref="ControllerContext"/>.</param>
        /// <returns>A <see cref="List{ModelClientValidationRule}"/> list of valdation rules.</returns>
        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        {
            if (metadata == null)
            {
                throw new ArgumentNullException(nameof(metadata), "metadata cannot be null.");
            }

            var earliestAllowedDate = new DateTimeOffset(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0, 0, TimeSpan.Zero);

            var required = (((NewImsDocumentViewModel)metadata.Container).ActionType != ImsDocumentActionType.None);

            if (metadata.Model != null && metadata.Container.GetType() == typeof(NewAc322ExtensionViewModel))
            {
                    earliestAllowedDate = ((DateTimeOffset)metadata.Model).Date;
            }

            ModelClientValidationRule rule = new ModelClientValidationRule();
            rule.ValidationType = "endofcommentorsilence";
            rule.ErrorMessage = $"End Of Comment Or Silence must not be before {earliestAllowedDate.ToString("dd/MM/yyyy")}";
            rule.ValidationParameters.Add("required", required);
            rule.ValidationParameters.Add("date", earliestAllowedDate.ToString("dd/MM/yyyy"));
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