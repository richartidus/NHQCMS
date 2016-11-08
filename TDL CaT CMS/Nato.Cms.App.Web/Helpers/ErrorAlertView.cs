using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Represents a view which shows error messages using Bootstraps Alert component.
    /// </summary>
    public class ErrorAlertView
    {
        /// <summary>
        /// The name of the view to use for error alerts.
        /// </summary>
        private const string ErrorAlertViewName = @"~\Views\Shared\ErrorAlert.cshtml";

        /// <summary>
        /// Sets the text to show for the title of the error alert page.
        /// </summary>
        public string Title { private get; set; }

        /// <summary>
        /// Sets the summary of the error that has occured. Shown in bold text on the error alert page.
        /// </summary>
        public string Message { private get; set; }

        /// <summary>
        /// Sets the description of the error to show on the error alert page.
        /// </summary>
        public string Description { private get; set; }

        /// <summary>
        /// Sets the error reference provided by logging.
        /// </summary>
        public Guid? ErrorReference { private get; set; }

        /// <summary>
        /// Sets a value indicating whether the user is a Super User.
        /// </summary>
        public bool IsSuperUser { private get; set; }

        /// <summary>
        /// Gets the ViewResult for the error alert view.
        /// </summary>
        public ViewResult ErrorViewResult
        {
            get
            {
                var viewResult = new ViewResult { ViewName = ErrorAlertViewName };

                viewResult.ViewBag.ErrorTitle = Title;
                viewResult.ViewBag.ErrorMessage = Message;
                viewResult.ViewBag.ErrorDescription = Description;
                viewResult.ViewBag.ErrorReference = ErrorReference;
                viewResult.ViewBag.IsSuperUser = IsSuperUser;

                return viewResult;
            }
        }

        /// <summary>
        /// Gets the ViewResult for the error alert view.
        /// </summary>
        public PartialViewResult ErrorPartialViewResult
        {
            get
            {
                var partialResult = new PartialViewResult { ViewName = ErrorAlertViewName };

                partialResult.ViewBag.ErrorTitle = Title;
                partialResult.ViewBag.ErrorMessage = Message;
                partialResult.ViewBag.ErrorDescription = Description;
                partialResult.ViewBag.ErrorReference = ErrorReference;
                partialResult.ViewBag.IsSuperUser = IsSuperUser;
                return partialResult;
            }
        }

        /// <summary>
        /// Gets the error alert as a JSON result.
        /// </summary>
        public JsonResult ErrorJsonResult
        {
            get
            {
                var jsonContainer = new JsonContainer
                {
                    Success = false,
                    ErrorMessage = $"{Title}\n{Message}\n{Description}"
                };

                return new JsonResult { Data = jsonContainer, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
        }
    }
}
