using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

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
        public string Title { get; set; }

        /// <summary>
        /// Summary of the error that has occured. Shown in bold text on the error alert page.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Description of the error to show on the error alert page.
        /// </summary>
        public string Description { get; set; }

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
    }
}