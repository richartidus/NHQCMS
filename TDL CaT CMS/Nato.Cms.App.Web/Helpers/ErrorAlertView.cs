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
        private const string ERROR_ALERT_VIEW_NAME = @"~\Views\Shared\ErrorAlert.cshtml";

        /// <summary>
        /// The text to show for the title of the error alert page.
        /// </summary>
        public string Title { private get; set; }

        /// <summary>
        /// Summary of the error that has occured. Shown in bold text on the error alert page.
        /// </summary>
        public string Message { private get; set; }

        /// <summary>
        /// Description of the error to show on the error alert page.
        /// </summary>
        public string Description { private get; set; }

        /// <summary>
        /// Sets the error reference provided by logging.
        /// </summary>
        public Guid ErrorReference { private get; set; }

        /// <summary>
        /// Gets the ViewResult for the error alert view.
        /// </summary>
        public ViewResult ErrorViewResult
        {
            get
            {
                var viewResult = new ViewResult { ViewName = ERROR_ALERT_VIEW_NAME };

                viewResult.ViewBag.ErrorTitle = Title;
                viewResult.ViewBag.ErrorMessage = Message;
                viewResult.ViewBag.ErrorDescription = Description;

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
                var partialResult = new PartialViewResult { ViewName = ERROR_ALERT_VIEW_NAME };

                partialResult.ViewBag.ErrorTitle = Title;
                partialResult.ViewBag.ErrorMessage = Message;
                partialResult.ViewBag.ErrorDescription = Description;

                return partialResult;
            }
        }

        public JsonResult ErrorJsonResult
        {
            get
            {
                var jsonContainer = new JsonContainer
                {
                    Success = false,
                    ErrorMessage = string.Format("{0}\n{1}\n{2}", Title, Message, Description)
                };

                return new JsonResult { Data = jsonContainer, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
            }
        }
    }
}
