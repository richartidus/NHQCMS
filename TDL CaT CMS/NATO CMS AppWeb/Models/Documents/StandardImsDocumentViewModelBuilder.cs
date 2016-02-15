using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Model builder for displaying standard IMS documents
    /// </summary>
    public class StandardImsDocumentViewModelBuilder:ImsDocumentViewModelBuilderBase
    {
        /// <summary>
        /// Adds additional properties specific to this view model type
        /// </summary>
        protected override void AddAdditionalConcretePropertiesToViewModel()
        {
            //TODO: Add reference information to the view model
        }

        /// <summary>
        /// The name of the view to be used
        /// </summary>
        public override string ViewName
        {
            get { return "StandardImsDocument"; }
        }

        /// <summary>
        /// Constructs the view model
        /// </summary>
        /// <returns></returns>
        public override DocumentViewModel ConstructViewModel()
        {
            return new StandardImsDocumentViewModel();
        }
    }
}