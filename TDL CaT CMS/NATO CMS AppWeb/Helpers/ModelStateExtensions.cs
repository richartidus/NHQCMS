using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Extensions for the ModelState class.
    /// </summary>
    public static class ModelStateExtensions
    {
        /// <summary>
        /// Adds a model error for the passed field.
        /// Taken from: http://stackoverflow.com/questions/12688082/validationmessagefor-together-with-addmodelerrorkey-message-whats-the-key/12689563#12689563
        /// </summary>
        /// <typeparam name="TModel">The type of model being used.</typeparam>
        /// <typeparam name="TProperty">The type of the property the error is for.</typeparam>
        /// <param name="modelState">The model state the error is being added to.</param>
        /// <param name="ex">Expression to the property the error is for.</param>
        /// <param name="message">The error message.</param>
        public static void AddModelError<TModel, TProperty>(
            this ModelStateDictionary modelState,
            Expression<Func<TModel, TProperty>> ex,
            string message
        )
        {
            var key = ExpressionHelper.GetExpressionText(ex);
            modelState.AddModelError(key, message);
        }
    }
}