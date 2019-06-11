using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Validators
{
    /// <summary>
    /// Attribute for validating the time element of End Of Comment Or Silence Procedure.
    /// </summary>
    public class EndOfCommentOrSilenceTimeAttribute : ValidationAttribute,  IClientValidatable
    {
        /// <summary>
        /// The Date that input is validated against
        /// </summary>
        private DateTimeOffset _earliestAllowedDate;

        /// <summary>
        /// The time that input is validated against
        /// </summary>
        private int _minimumAllowedMinutes;

        /// <summary>
        /// Gets the validation rules used by the JQuery validator.
        /// </summary>
        /// <param name="metadata">The <see cref="ModelMetadata"/>.</param>
        /// <param name="context">The <see cref="ControllerContext"/>.</param>
        /// <returns>A <see cref="List{ModelClientValidationRule}"/> list of valdation rules.</returns>
        public IEnumerable<ModelClientValidationRule> GetClientValidationRules(ModelMetadata metadata, ControllerContext context)
        {
            _earliestAllowedDate = new DateTimeOffset(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0, 0, TimeSpan.Zero);
            _minimumAllowedMinutes = (int)Math.Ceiling(DateTime.Now.TimeOfDay.TotalMinutes);

            var required = (((NewImsDocumentViewModel)metadata.Container).ActionType != ImsDocumentActionType.None) ? true : false;
            if (metadata.Model != null)
            {
                if ((string)metadata.Model != string.Empty && metadata.Container.GetType() == typeof(NewAc322ExtensionViewModel))
                {
                    _earliestAllowedDate = ((DateTimeOffset)((NewAc322ExtensionViewModel)metadata.Container).EndOfCommentOrSilence).Date;
                    _minimumAllowedMinutes = (int.Parse(((string)metadata.Model).Split(':')[0]) * 60) + int.Parse(((string)metadata.Model).Split(':')[1]);
                }
            }

            int intHours = _minimumAllowedMinutes / 60;
            int intMinutes = _minimumAllowedMinutes % 60;

            string hours = (intHours > 9) ? intHours.ToString() : "0" + intHours.ToString();
            string minutes = (intMinutes > 9) ? intMinutes.ToString() : "0" + intMinutes.ToString();

            ModelClientValidationRule rule = new ModelClientValidationRule();
            rule.ValidationType = "endofcommentorsilencetime";
            rule.ErrorMessage = $"Time must not be before {hours + ":" + minutes}";
            rule.ValidationParameters.Add("required", required);
            rule.ValidationParameters.Add("date", _earliestAllowedDate.ToString("dd/MM/yyyy"));
            rule.ValidationParameters.Add("time", hours + ":" + minutes);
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