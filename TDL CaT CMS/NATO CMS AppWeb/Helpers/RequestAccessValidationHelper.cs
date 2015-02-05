using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Methods for validating data in the Request Access View Model.
    /// </summary>
    static class RequestAccessValidationHelper
    {
        /// <summary>
        /// Checks to see if at least one of address line 1, 2 or 3 is filled in.
        /// </summary>
        /// <param name="model">Model containing data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled, false otherwise.</returns>
        public static bool ValidateAddressLineFields(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var requiredFieldsFilled = true;

            if (string.IsNullOrWhiteSpace(model.AddressLine1)
                && string.IsNullOrWhiteSpace(model.AddressLine2)
                && string.IsNullOrWhiteSpace(model.AddressLine3))
            {
                modelState.AddModelError(string.Empty, "At least one address line is required.");
                requiredFieldsFilled = false;
            }

            return requiredFieldsFilled;
        }

        /// <summary>
        /// Ensures that fields that become required when the Military status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        public static bool ValidateMilitaryFields(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = true;

            if (model.RankId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.RankId, "Rank is required.");
                fieldsValid = false;
            }
            if (string.IsNullOrWhiteSpace(model.Organisation))
            {
                modelState.AddModelError<RequestAccessViewModel, string>(fields => fields.Organisation, "Organisation is required.");
                fieldsValid = false;
            }
            if (model.GroupId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.GroupId, "Group is required.");
                fieldsValid = false;
            }
            if (model.UserType == null)
            {
                modelState.AddModelError<RequestAccessViewModel, Account.Roles?>(fields => fields.UserType, "User Type is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the Government status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        public static bool ValidateGovernmentFields(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = true;

            if (model.SubStatus == null)
            {
                modelState.AddModelError<RequestAccessViewModel, User.SubStatuses?>(fields => fields.SubStatus, "Sub Status is required.");
                fieldsValid = false;
            }

            if (string.IsNullOrWhiteSpace(model.Organisation))
            {
                modelState.AddModelError<RequestAccessViewModel, string>(fields => fields.Organisation, "Organisation is required.");
                fieldsValid = false;
            }
            if (model.GroupId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.GroupId, "Group is required.");
                fieldsValid = false;
            }
            if (model.UserType == null)
            {
                modelState.AddModelError<RequestAccessViewModel, Account.Roles?>(fields => fields.UserType, "User Type is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the NATO status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        public static bool ValidateNatoFields(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = true;

            if (model.SubStatus == null)
            {
                modelState.AddModelError<RequestAccessViewModel, User.SubStatuses?>(fields => fields.SubStatus, "Sub Status is required.");
                fieldsValid = false;
            }
            if (model.OrganisationId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.OrganisationId, "NATO Organisation is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the Industry status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        public static bool ValidateIndustryFields(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = true;

            if (model.TitleId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.TitleId, "Title is required.");
                fieldsValid = false;
            }
            if (string.IsNullOrWhiteSpace(model.Organisation))
            {
                modelState.AddModelError<RequestAccessViewModel, string>(fields => fields.Organisation, "Organisation is required.");
                fieldsValid = false;
            }
            if (model.GroupId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.GroupId, "Group is required.");
                fieldsValid = false;
            }
            if (model.UserType == null)
            {
                modelState.AddModelError<RequestAccessViewModel, Account.Roles?>(fields => fields.UserType, "User Type is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Validates fields related to the SubStatus field.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        public static bool ValidateSubStatus(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = false;

            if (model.SubStatus == User.SubStatuses.Military)
            {
                fieldsValid = ValidateSubStatusMilitaryFields(model, modelState);
            }
            else if (model.SubStatus == User.SubStatuses.Civilian)
            {
                fieldsValid = ValidateSubStatusCivilianFields(model, modelState);
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the Military sub status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        private static bool ValidateSubStatusMilitaryFields(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = true;

            if (model.RankId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.RankId, "Rank is required.");
                fieldsValid = false;
            }
            
            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the Civilian sub status is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        private static bool ValidateSubStatusCivilianFields(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = true;

            if (model.TitleId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.TitleId, "Title is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Validates fields related to the NATO Organisation field.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        public static bool ValidateNatoOrganisation(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = false;

            if (model.OrganisationId == (int)User.NatoOrganisations.NHQC3S)
            {
                fieldsValid = ValidateNatoOrgNhqc3s(model, modelState);
            }
            else
            {
                fieldsValid = ValidateNatoOrgOther(model, modelState);
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the NHQC3S NATO Organisation is chosen are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        private static bool ValidateNatoOrgNhqc3s(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = true;

            if (model.AssociatedBodyId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.AssociatedBodyId, "Support Staff is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }

        /// <summary>
        /// Ensures that fields that become required when the NATO Organisation is not set to NHQC3S are filled in.
        /// </summary>
        /// <param name="model">Data to validate.</param>
        /// <param name="modelState">The model state to add error messages to.</param>
        /// <returns>True if required fields are filled in, false otherwise.</returns>
        private static bool ValidateNatoOrgOther(RequestAccessViewModel model, ModelStateDictionary modelState)
        {
            var fieldsValid = true;

            if (model.GroupId == null)
            {
                modelState.AddModelError<RequestAccessViewModel, int?>(fields => fields.GroupId, "Group is required.");
                fieldsValid = false;
            }
            if (model.UserType == null)
            {
                modelState.AddModelError<RequestAccessViewModel, Account.Roles?>(fields => fields.UserType, "User Type is required.");
                fieldsValid = false;
            }

            return fieldsValid;
        }
    }
}