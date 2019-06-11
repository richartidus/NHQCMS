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
    public class EndOfCommentOrSilenceAttribute : ValidationAttribute,  IClientValidatable
    {
        /// <summary>
        /// The Date that input is validated against
        /// </summary>
        private DateTimeOffset _earliestAllowedDate;

        /// <summary>
        /// Gets the validation rules used by the JQuery validator.
        /// </summary>
        /// <param name="metadata">The <see cref="ModelMetadata"/>.</param>
        /// <param name="context">The <see cref="ControllerContext"/>.</param>
        /// <returns>A <see cref="List{ModelClientValidationRule}"/> list of valdation rules.</returns>
        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        {
            _earliestAllowedDate = new DateTimeOffset(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0, 0, TimeSpan.Zero);

            var required = (((NewImsDocumentViewModel)metadata.Container).ActionType != ImsDocumentActionType.None) ? true : false;
            if (metadata.Model != null)
            {
                if (((DateTimeOffset)metadata.Model).Date != null && metadata.Container.GetType() == typeof(NewAc322ExtensionViewModel))
                {
                    _earliestAllowedDate = ((DateTimeOffset)metadata.Model).Date;
                }
            }

            ModelClientValidationRule rule = new ModelClientValidationRule();
            rule.ValidationType = "endofcommentorsilence";
            rule.ErrorMessage = $"End Of Comment Or Silence must not be before {_earliestAllowedDate.ToString("dd/MM/yyyy")}";
            rule.ValidationParameters.Add("required", required);
            rule.ValidationParameters.Add("date", _earliestAllowedDate.ToString("dd/MM/yyyy"));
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