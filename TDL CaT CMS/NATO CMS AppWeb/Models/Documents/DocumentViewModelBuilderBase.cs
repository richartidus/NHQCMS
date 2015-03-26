using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Base class from which implementors of the <see cref="IDocumentViewModelBuilder"/>
    /// </summary>
    public abstract class DocumentViewModelBuilderBase:IDocumentViewModelBuilder
    {
       
        /// <summary>
        /// Name of the view that is to be used with document view model 
        /// </summary>
        public abstract string ViewName
        {
            get; 
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        public DocumentViewModel Build(Document document)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Constructs the view model
        /// </summary>
        public abstract DocumentViewModel ConstructViewModel();
    }
}